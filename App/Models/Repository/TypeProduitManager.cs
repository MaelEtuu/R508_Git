using App.Context;
using App.Models;
using App.Models.Directory;
using Microsoft.AspNetCore.Mvc;

namespace App.Models.Repository;

public class TypeProduitManager(AppDbContext context) : GenericManager<TypeProduit>(context)
{
   public override async Task<ActionResult<TypeProduit>> GetByStringAsync(string str)
   {
       return new ActionResult<TypeProduit>(context.TypeProduits.FirstOrDefault(e => e.NomTypeProduit == str));
   }
}