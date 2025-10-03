namespace App.DTO;

public class ProduitDTO
{
    public int? IdProduit { get; set; }
    public string NomProduit { get; set; }
    public string Description { get; set; }
    public string? NomPhoto { get; set; }
    public string? UriPhoto { get; set; }

    public string? NomMarque { get; set; }
    public string? NomTypeProduit { get; set; }
}