using Microsoft.AspNetCore.Mvc;

namespace App.Models.Directory;

public interface IDataRepository<TEntity>
{
    Task<ActionResult<IEnumerable<TEntity>>> GetAllAsync();
    Task<ActionResult<TEntity>> GetByIdAsync(int id);
    Task<ActionResult<TEntity>> GetByStringAsync(string str);
    Task AddAsync(TEntity entity);
    Task UpdateAsync(TEntity entityToUpdate, TEntity entity);
    Task DeleteAsync(TEntity entity);
    Task<ActionResult<IEnumerable<TEntity>>> GetFilteredAsync(string? nomMarque, string? nomTypeProduit, string? search);
}