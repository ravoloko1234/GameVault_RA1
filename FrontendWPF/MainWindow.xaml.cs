using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using Microsoft.Win32;
using Modelo.Entidades;

namespace FrontendWPF;

public partial class MainWindow : Window
{
    private int selectedId;
    private int nextZIndex = 20;
    private readonly Dictionary<Border, Rect> restoreBounds = new();
    private readonly HashSet<Border> maximizedChildren = new();

    private string SelectedTarget =>
        (SourceCombo.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "active";

    public MainWindow()
    {
        InitializeComponent();
        Loaded += async (_, _) => await Refresh();
    }

    // ------------------------- MDI workspace -------------------------

    private Border? ChildFromTag(object sender)
    {
        if (sender is not FrameworkElement element || element.Tag is not string name)
            return null;
        return FindName(name) as Border;
    }

    private void MdiChild_PreviewMouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (sender is Border child)
            Canvas.SetZIndex(child, ++nextZIndex);
    }

    private void MdiDrag_DragDelta(object sender, DragDeltaEventArgs e)
    {
        var child = ChildFromTag(sender);
        if (child is null || maximizedChildren.Contains(child)) return;

        var left = double.IsNaN(Canvas.GetLeft(child)) ? 0 : Canvas.GetLeft(child);
        var top = double.IsNaN(Canvas.GetTop(child)) ? 0 : Canvas.GetTop(child);
        Canvas.SetLeft(child, Math.Max(0, left + e.HorizontalChange));
        Canvas.SetTop(child, Math.Max(0, top + e.VerticalChange));
        Canvas.SetZIndex(child, ++nextZIndex);
    }

    private void MdiResize_DragDelta(object sender, DragDeltaEventArgs e)
    {
        var child = ChildFromTag(sender);
        if (child is null || maximizedChildren.Contains(child)) return;
        child.Width = Math.Max(420, child.Width + e.HorizontalChange);
        child.Height = Math.Max(260, child.Height + e.VerticalChange);
        Canvas.SetZIndex(child, ++nextZIndex);
    }

    private void MdiMaximize_Click(object sender, RoutedEventArgs e)
    {
        var child = ChildFromTag(sender);
        if (child is null) return;

        if (maximizedChildren.Remove(child))
        {
            if (restoreBounds.Remove(child, out var bounds))
            {
                Canvas.SetLeft(child, bounds.Left);
                Canvas.SetTop(child, bounds.Top);
                child.Width = bounds.Width;
                child.Height = bounds.Height;
            }
        }
        else
        {
            restoreBounds[child] = new Rect(
                Canvas.GetLeft(child), Canvas.GetTop(child), child.Width, child.Height);
            maximizedChildren.Add(child);
            Canvas.SetLeft(child, 0);
            Canvas.SetTop(child, 0);
            child.Width = MdiDesktop.ActualWidth;
            child.Height = MdiDesktop.ActualHeight;
        }
        child.Visibility = Visibility.Visible;
        Canvas.SetZIndex(child, ++nextZIndex);
    }

    private void MdiDesktop_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        foreach (var child in maximizedChildren)
        {
            child.Width = MdiDesktop.ActualWidth;
            child.Height = MdiDesktop.ActualHeight;
        }
    }

    private void HideChild(object sender)
    {
        var child = ChildFromTag(sender);
        if (child is not null) child.Visibility = Visibility.Collapsed;
    }

    private void MdiMinimize_Click(object sender, RoutedEventArgs e) => HideChild(sender);
    private void MdiClose_Click(object sender, RoutedEventArgs e) => HideChild(sender);

    private void ShowChild(Border child)
    {
        child.Visibility = Visibility.Visible;
        Canvas.SetZIndex(child, ++nextZIndex);
    }

    private void OpenCatalog_Click(object sender, RoutedEventArgs e) => ShowChild(CatalogWindow);
    private void OpenImport_Click(object sender, RoutedEventArgs e) => ShowChild(ImportWindow);
    private void OpenChat_Click(object sender, RoutedEventArgs e) => ShowChild(ChatWindow);

    // ------------------------- Master / Detail -------------------------

    private async Task Refresh()
    {
        try
        {
            GamesGrid.ItemsSource = await ApiClient.Games(SelectedTarget) ?? [];
            StatusText.Text = $"Origen: {SelectedTarget}. Catálogo actualizado.";
        }
        catch (Exception ex) { StatusText.Text = ex.Message; }
    }

    private async void Refresh_Click(object sender, RoutedEventArgs e) => await Refresh();

    private async void Source_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (IsLoaded && GamesGrid is not null) await Refresh();
    }

    private void Selection_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (GamesGrid.SelectedItem is not Game game) return;
        selectedId = game.Id;
        NameBox.Text = game.Name;
        PlatformBox.Text = game.Platform;
        GenreBox.Text = game.Genre;
        PublisherBox.Text = game.Publisher;
        YearBox.Text = game.Year?.ToString() ?? "";
        GlobalSalesBox.Text = game.GlobalSales.ToString(CultureInfo.InvariantCulture);
        NorthAmericaBox.Text = game.NorthAmericaSales.ToString(CultureInfo.InvariantCulture);
        EuropeBox.Text = game.EuropeSales.ToString(CultureInfo.InvariantCulture);
        JapanBox.Text = game.JapanSales.ToString(CultureInfo.InvariantCulture);
        OtherBox.Text = game.OtherSales.ToString(CultureInfo.InvariantCulture);
    }

    private static double Number(string value) =>
        double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result) ? result : 0;

    private async void Save_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameBox.Text))
        {
            StatusText.Text = "El nombre del videojuego es obligatorio.";
            return;
        }
        try
        {
            var game = new Game
            {
                Id = selectedId,
                Name = NameBox.Text.Trim(),
                Platform = PlatformBox.Text.Trim(),
                Genre = GenreBox.Text.Trim(),
                Publisher = PublisherBox.Text.Trim(),
                Year = int.TryParse(YearBox.Text, out var year) ? year : null,
                GlobalSales = Number(GlobalSalesBox.Text),
                NorthAmericaSales = Number(NorthAmericaBox.Text),
                EuropeSales = Number(EuropeBox.Text),
                JapanSales = Number(JapanBox.Text),
                OtherSales = Number(OtherBox.Text)
            };
            var response = selectedId == 0
                ? await ApiClient.Http.PostAsJsonAsync($"/api/games?target={SelectedTarget}", game)
                : await ApiClient.Http.PutAsJsonAsync($"/api/games/{selectedId}?target={SelectedTarget}", game);
            StatusText.Text = response.IsSuccessStatusCode
                ? "Videojuego guardado."
                : await response.Content.ReadAsStringAsync();
            ClearEditor();
            await Refresh();
        }
        catch (Exception ex) { StatusText.Text = ex.Message; }
    }

    private async void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (selectedId == 0)
        {
            StatusText.Text = "Selecciona un videojuego.";
            return;
        }
        if (MessageBox.Show("¿Eliminar el videojuego seleccionado?", "Confirmar",
                MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            return;

        var response = await ApiClient.Http.DeleteAsync($"/api/games/{selectedId}?target={SelectedTarget}");
        StatusText.Text = response.IsSuccessStatusCode
            ? "Videojuego eliminado."
            : await response.Content.ReadAsStringAsync();
        ClearEditor();
        await Refresh();
    }

    private void New_Click(object sender, RoutedEventArgs e)
    {
        ClearEditor();
        GamesGrid.SelectedItem = null;
    }

    private void ClearEditor()
    {
        selectedId = 0;
        NameBox.Clear();
        PlatformBox.Clear();
        GenreBox.Clear();
        PublisherBox.Clear();
        YearBox.Clear();
        GlobalSalesBox.Clear();
        NorthAmericaBox.Clear();
        EuropeBox.Clear();
        JapanBox.Clear();
        OtherBox.Clear();
    }

    // ------------------------- Kaggle import -------------------------

    private async Task ImportCsv(string target)
    {
        var dialog = new OpenFileDialog { Filter = "Ficheros CSV (*.csv)|*.csv" };
        if (dialog.ShowDialog() != true) return;
        try
        {
            await using var stream = File.OpenRead(dialog.FileName);
            using var form = new MultipartFormDataContent();
            form.Add(new StreamContent(stream), "file", Path.GetFileName(dialog.FileName));
            var response = await ApiClient.Http.PostAsync($"/api/games/import?target={target}", form);
            ImportStatus.Text = await response.Content.ReadAsStringAsync();
            if (target == SelectedTarget || SelectedTarget == "active") await Refresh();
        }
        catch (Exception ex) { ImportStatus.Text = ex.Message; }
    }

    private async void ImportMemory_Click(object sender, RoutedEventArgs e) => await ImportCsv("memory");
    private async void ImportMySql_Click(object sender, RoutedEventArgs e) => await ImportCsv("mysql");

    // ------------------------- MCP chat -------------------------

    private async void Ask_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(PromptBox.Text))
        {
            AnswerBox.Text = "Escribe una pregunta.";
            return;
        }
        try
        {
            AnswerBox.Text = "Consultando...";
            var response = await ApiClient.Http.PostAsJsonAsync(
                "/api/games/ask", new Modelo.Contracts.NaturalQueryRequest(PromptBox.Text));
            var result = await response.Content.ReadFromJsonAsync<Modelo.Contracts.NaturalQueryResponse>();
            AnswerBox.Text = result is null
                ? await response.Content.ReadAsStringAsync()
                : $"{result.Answer}\n\n[Enrutamiento: {result.Route}]";
        }
        catch (Exception ex) { AnswerBox.Text = ex.Message; }
    }
}
