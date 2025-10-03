using App.Context;
using App.DTO;
using App.Models;
using App.Models.Directory;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace App.Models.Repository;

public class ProduitManager(AppDbContext context) : GenericManager<Produit>(context)
{
    private IQueryable<Produit> ApplyIncludes()
    {
        return context.Set<Produit>()
            .Include(p => p.MarqueNavigation)
            .Include(p => p.TypeProduitNavigation);
    }
    
    public override async Task<ActionResult<Produit>> GetByIdAsync(int id)
    {
        var list = await ApplyIncludes().ToListAsync();
        var produit = list.FirstOrDefault(p => p.IdProduit == id);

        if (produit == null)
            return new NotFoundResult();

        return new ActionResult<Produit>(produit);
    }

    public override async Task<ActionResult<Produit>> GetByStringAsync(string str)
    {
        var list = await ApplyIncludes().ToListAsync();
        var produit = list.FirstOrDefault(p => p.NomProduit.Equals(str, StringComparison.OrdinalIgnoreCase));

        if (produit == null)
            return new NotFoundResult();

        return new ActionResult<Produit>(produit);
    }
    
    public override async Task<ActionResult<IEnumerable<Produit>>> GetFilteredAsync(string? nomMarque, string? nomTypeProduit, string? search)
    {
        IQueryable<Produit> query = ApplyIncludes();

        if (!string.IsNullOrWhiteSpace(nomMarque))
        {
            var lowerMarque = nomMarque.ToLower();
            query = query.Where(p => p.MarqueNavigation != null &&
                                     p.MarqueNavigation.NomMarque.ToLower() == lowerMarque);
        }

        if (!string.IsNullOrWhiteSpace(nomTypeProduit))
        {
            var lowerType = nomTypeProduit.ToLower();
            query = query.Where(p => p.TypeProduitNavigation != null &&
                                     p.TypeProduitNavigation.NomTypeProduit.ToLower() == lowerType);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var lowerSearch = search.ToLower();
            query = query.Where(p => p.NomProduit.ToLower().Contains(lowerSearch) ||
                                     (p.Description != null && p.Description.ToLower().Contains(lowerSearch)));
        }

        var result = await query.ToListAsync();
        return new ActionResult<IEnumerable<Produit>>(result);
    }
}