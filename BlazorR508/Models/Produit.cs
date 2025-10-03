namespace BlazorR508.Models;

public class Produit: IModels
{
    public int IdProduit { get; set; }
    public string NomProduit { get; set; }
    public string Description { get; set; }
    public string NomPhoto { get; set; }
    public string UriPhoto { get; set; }
    public string? NomMarque { get; set; }
    public string? NomTypeProduit { get; set; }
    public int? StockReel { get; set; }
    public int? StockMin { get; set; }
    public int? StockMax { get; set; }
    
    public int GetId() => IdProduit;
}