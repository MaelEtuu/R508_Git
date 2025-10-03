using BlazorR508.Models;
namespace BlazorR508.Service;

public class WebServiceTypeProduit: IService<TypeProduit>
{
    private readonly HttpClient _httpClient = new()
    {
        BaseAddress = new Uri("http://localhost:5117/api/TypeProduit/")
    };

    public async Task<IEnumerable<TypeProduit>> GetAllAsync()
    {
        return await _httpClient.GetFromJsonAsync<IEnumerable<TypeProduit>>("GetAll");
    }

    public async Task<TypeProduit> GetByIdAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<TypeProduit>($"{id}");
    }
    
    public async Task<TypeProduit> GetDetail(int id)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Produit>> GetFilteredAsync(string? nomMarque, string? nomType, string? search)
    {
        throw new NotImplementedException();
    }

    public async Task<TypeProduit> CreateAsync(TypeProduit typeProduit)
    {
        var response = await _httpClient.PostAsJsonAsync("Post", typeProduit);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<TypeProduit>();
    }

    public async Task UpdateAsync(int id, TypeProduit typeProduit)
    {
        var response = await _httpClient.PutAsJsonAsync($"{id}", typeProduit);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"Delete/{id}");
        response.EnsureSuccessStatusCode();
    }
}