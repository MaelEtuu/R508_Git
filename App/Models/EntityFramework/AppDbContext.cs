using App.Models;
using Microsoft.EntityFrameworkCore;

namespace App.Context;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Marque> Marques { get; set; }
    public DbSet<Produit> Produits { get; set; }
    public DbSet<TypeProduit> TypeProduits { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseNpgsql("Host=51.83.36.122;Port=5432;Database=AppQuali;Username=tromae;Password=WxRmuU;");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Marque>(entity =>
        {
            entity.HasKey(e => e.IdMarque);
            
            entity.HasMany(e => e.Produits)
                .WithOne(m => m.MarqueNavigation)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_marque_produit");
        });

        modelBuilder.Entity<Produit>(entity =>
        {
            entity.HasKey(e => e.IdProduit);

            entity.HasOne(d => d.MarqueNavigation)
                .WithMany(p => p.Produits)
                .HasForeignKey(d => d.IdMarque)
                .HasConstraintName("fk_produit_marque");

            entity.HasOne(d => d.TypeProduitNavigation)
                .WithMany(p => p.Produits)
                .HasForeignKey(d => d.IdTypeProduit)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_produit_type");
        });

        modelBuilder.Entity<TypeProduit>(entity =>
        {
            entity.HasKey(e => e.IdTypeProduit);
            
            entity.HasMany(e => e.Produits)
                .WithOne(m => m.TypeProduitNavigation)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_produits_type_produit");
        });
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
