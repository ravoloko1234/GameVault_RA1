namespace Modelo.Entidades;

/// <summary>Videojuego y ventas regionales del dataset de Kaggle (millones de unidades).</summary>
public class Game
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Platform { get; set; } = "";
    public string Genre { get; set; } = "";
    public string Publisher { get; set; } = "";
    public int? Year { get; set; }
    public double NorthAmericaSales { get; set; }
    public double EuropeSales { get; set; }
    public double JapanSales { get; set; }
    public double OtherSales { get; set; }
    public double GlobalSales { get; set; }
}
