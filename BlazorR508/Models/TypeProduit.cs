namespace BlazorR508.Models;

public class TypeProduit: IModels
{
    public int IdTypeProduit { get; set; }
    public string NomTypeProduit { get; set; }
    
    public int GetId() => IdTypeProduit;
}