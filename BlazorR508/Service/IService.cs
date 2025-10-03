using BlazorR508.Models;

namespace BlazorR508.Service;

public interface IService<T> where T: class
{
    Task<IEnumerable<T>> GetAllAsync();
    Task<T> GetByIdAsync(int id);
    Task<T> GetDetail(int id);
    Task<IEnumerable<Produit>> GetFilteredAsync(string? nomMarque, string? nomType, string? search);
    Task<T> CreateAsync(T produit);
    Task UpdateAsync(int id, T produit);
    Task DeleteAsync(int id);
}