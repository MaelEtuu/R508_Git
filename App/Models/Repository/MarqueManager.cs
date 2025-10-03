using App.Context;
using App.Models;
using App.Models.Directory;
using Microsoft.AspNetCore.Mvc;

namespace App.Models.Repository;
   
public class MarqueManager(AppDbContext context) : GenericManager<Marque>(context)
{
    public override async Task<ActionResult<Marque>> GetByStringAsync(string str)
    {
        return new ActionResult<Marque>(context.Marques.FirstOrDefault(e => e.NomMarque == str));
    }
}