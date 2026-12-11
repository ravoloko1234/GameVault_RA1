using System.Globalization;
using Modelo.Entidades;
namespace BackendController.Services;

/// <summary>Importa el dataset Kaggle Video Game Sales (vgsales.csv) y CSV equivalentes.</summary>
public class CsvGameImporter
{
    public async Task<List<Game>> ParseAsync(Stream stream, CancellationToken ct)
    {
        using var reader = new StreamReader(stream, detectEncodingFromByteOrderMarks: true);
        var headerLine = await reader.ReadLineAsync(ct);
        if (headerLine is null) return [];
        var delimiter = DetectDelimiter(headerLine);
        var headers = Split(headerLine.TrimStart('﻿'), delimiter)
            .Select(x => Unquote(x).ToLowerInvariant()).ToList();
        int Index(params string[] names) => headers.FindIndex(h => names.Contains(h, StringComparer.OrdinalIgnoreCase));

        var nameIndex = Index("name", "title", "game", "titulo", "nombre");
        var platformIndex = Index("platform", "console", "plataforma");
        var yearIndex = Index("year", "year_of_release", "release_year", "anio", "año");
        var genreIndex = Index("genre", "genres", "genero", "género");
        var publisherIndex = Index("publisher", "editorial", "distributor", "distribuidor");
        var naIndex = Index("na_sales", "north_america_sales", "northamericasales");
        var euIndex = Index("eu_sales", "europe_sales", "europesales");
        var jpIndex = Index("jp_sales", "japan_sales", "japansales");
        var otherIndex = Index("other_sales", "othersales");
        var globalIndex = Index("global_sales", "globalsales", "world_sales", "worldsales");

        if (nameIndex < 0 || platformIndex < 0)
            throw new InvalidDataException("El CSV debe incluir al menos las columnas Name y Platform del dataset Video Game Sales de Kaggle.");

        var games = new List<Game>();
        string? line;
        while ((line = await reader.ReadLineAsync(ct)) is not null)
        {
            ct.ThrowIfCancellationRequested();
            if (string.IsNullOrWhiteSpace(line)) continue;
            var columns = Split(line, delimiter);
            string Get(int index) => index >= 0 && index < columns.Count ? Unquote(columns[index]) : "";
            var name = Get(nameIndex);
            if (string.IsNullOrWhiteSpace(name)) continue;
            var na = ParseSales(Get(naIndex));
            var eu = ParseSales(Get(euIndex));
            var jp = ParseSales(Get(jpIndex));
            var other = ParseSales(Get(otherIndex));
            var global = ParseSales(Get(globalIndex));
            if (global == 0 && (na + eu + jp + other) > 0) global = na + eu + jp + other;
            games.Add(new Game
            {
                Name = name,
                Platform = Get(platformIndex),
                Year = ParseYear(Get(yearIndex)),
                Genre = string.IsNullOrWhiteSpace(Get(genreIndex)) ? "Sin clasificar" : Get(genreIndex),
                Publisher = Get(publisherIndex),
                NorthAmericaSales = na, EuropeSales = eu, JapanSales = jp,
                OtherSales = other, GlobalSales = global
            });
        }
        return games;
    }

    private static double ParseSales(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Equals("N/A", StringComparison.OrdinalIgnoreCase)) return 0;
        if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result)) return result;
        return double.TryParse(value, NumberStyles.Float, CultureInfo.GetCultureInfo("es-ES"), out result) ? result : 0;
    }
    private static int? ParseYear(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Equals("N/A", StringComparison.OrdinalIgnoreCase)) return null;
        if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var year)) return year;
        if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var number))
        {
            var converted = (int)Math.Truncate(number);
            return converted is >= 1970 and <= 2100 ? converted : null;
        }
        return null;
    }
    private static char DetectDelimiter(string header) => Split(header, ';').Count > Split(header, ',').Count ? ';' : ',';
    private static string Unquote(string value) => value.Trim().Trim('"').Replace("\"\"", "\"").Trim();
    private static List<string> Split(string line, char delimiter)
    {
        var fields = new List<string>(); var current = new System.Text.StringBuilder(); var quoted = false;
        for (var i = 0; i < line.Length; i++)
        {
            var ch = line[i];
            if (ch == '"')
            {
                if (quoted && i + 1 < line.Length && line[i + 1] == '"') { current.Append('"'); i++; }
                else quoted = !quoted;
            }
            else if (ch == delimiter && !quoted) { fields.Add(current.ToString()); current.Clear(); }
            else current.Append(ch);
        }
        fields.Add(current.ToString()); return fields;
    }
}
