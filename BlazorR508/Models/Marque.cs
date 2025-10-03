namespace BlazorR508.Models;

public class Marque: IModels
{
    public int IdMarque { get; set; }
    public string NomMarque { get; set; }
    
    public int GetId() => IdMarque;
}