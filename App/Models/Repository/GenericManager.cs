using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using App.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace App.Models.Directory;

public abstract class GenericManager<T>(AppDbContext context) : IDataRepository<T> where T : class, IEntity
{
    public virtual async Task<ActionResult<IEnumerable<T>>> GetAllAsync()
    {
        return await context.Set<T>().ToListAsync();
    }

    public virtual async Task<ActionResult<T>> GetByIdAsync(int id)
    {
        return await context.Set<T>().FindAsync(id);
    }

    public virtual async Task AddAsync(T entity)
    {
        await context.Set<T>().AddAsync(entity);
        await context.SaveChangesAsync();
    }

    public virtual async Task UpdateAsync(T entityToUpdate, T entity)
    {
        context.Entry(entityToUpdate).CurrentValues.SetValues(entity);
        await context.SaveChangesAsync();
    }

    public virtual async Task DeleteAsync(T entity)
    {
        context.Set<T>().Remove(entity);
        await context.SaveChangesAsync();
    }

    public virtual async Task<ActionResult<IEnumerable<T>>> GetFilteredAsync(string? nomMarque, string? nomTypeProduit, string? search)
    {
        throw new NotImplementedException();
    }

    public abstract Task<ActionResult<T>> GetByStringAsync(string str);
    
}