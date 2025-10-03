using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace App.Models;

[Table("produit")]
public class Produit: IEntity
{
    [Key]
    [Column("idProduit")]
    public int IdProduit { get; set; }

    [Column("nomProduit")]
    /*[StringLength(50)]*/
    public string NomProduit { get; set; }

    [Column("description")]
    public string Description { get; set; }

    [Column("nomPhoto")]
    public string? NomPhoto { get; set; }

    [Column("uriPhoto")]
    public string? UriPhoto { get; set; }

    [Column("idTypeProduit")]
    public int? IdTypeProduit { get; set; }

    [Column("idMarque")]
    public int? IdMarque { get; set; }

    [Column("stockReel")]
    public int? StockReel { get; set; }

    [Column("stockMin")]
    public int? StockMin { get; set; }

    [Column("stockMax")]
    public int? StockMax { get; set; }
    
    [ForeignKey(nameof(IdMarque))]
    [InverseProperty(nameof(Marque.Produits))]
    [JsonIgnore]
    public virtual Marque? MarqueNavigation { get; set; }
    
    [ForeignKey(nameof(IdTypeProduit))]
    [InverseProperty(nameof(TypeProduit.Produits))]
    [JsonIgnore]
    public virtual TypeProduit? TypeProduitNavigation { get; set; }
    
    
    public int GetId() => IdProduit;
    public string GetName() => NomProduit;

    protected bool Equals(Produit other)
    {
        return NomProduit == other.NomProduit;
    }
}