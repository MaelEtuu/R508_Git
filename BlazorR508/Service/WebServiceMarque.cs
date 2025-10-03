using BlazorR508.Models;

namespace BlazorR508.Service;

public class WebServiceMarque: IService<Marque>
{
    private readonly HttpClient _httpClient = new()
    {
        BaseAddress = new Uri("http://localhost:5117/api/Marque/")
    };

    public async Task<IEnumerable<Marque>> GetAllAsync()
    {
        return await _httpClient.GetFromJsonAsync<IEnumerable<Marque>>("GetAll");
    }

    public async Task<Marque> GetByIdAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<Marque>($"{id}");
    }

    public Task<Marque> GetDetail(int id)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Produit>> GetFilteredAsync(string? nomMarque, string? nomType, string? search)
    {
        throw new NotImplementedException();
    }

    public async Task<Marque> CreateAsync(Marque marque)
    {
        var response = await _httpClient.PostAsJsonAsync("Post", marque);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Marque>();
    }

    public async Task UpdateAsync(int id, Marque marque)
    {
        var response = await _httpClient.PutAsJsonAsync($"Put/{id}", marque);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"Delete/{id}");
        response.EnsureSuccessStatusCode();
    }
}