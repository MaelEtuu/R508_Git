using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace App.Models
{
    [Table("typeProduit")]
    public class TypeProduit: IEntity
    {
        [Key]
        [Column("idTypeProduit")]
        public int IdTypeProduit { get; set; }

        [Column("nomTypeProduit")]
        public string NomTypeProduit { get; set; }
        
        [InverseProperty(nameof(Produit.TypeProduitNavigation))]
        public virtual ICollection<Produit> Produits { get; set; }
        
        
        public int GetId() => IdTypeProduit;
        public string GetName() => NomTypeProduit;
    }
}