using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace App.Models
{
    [Table("marque")]
    public class Marque: IEntity
    {
        [Key]
        [Column("idMarque")]
        public int IdMarque { get; set; }

        [Column("nomMarque")] 
        public string NomMarque { get; set; }

        [InverseProperty(nameof(Produit.MarqueNavigation))]
        public virtual ICollection<Produit> Produits { get; set; }
        
        
        public int GetId() => IdMarque;
        public string GetName() => NomMarque;
    }
}