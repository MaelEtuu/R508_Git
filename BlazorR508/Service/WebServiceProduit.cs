using BlazorR508.Models;
namespace BlazorR508.Service;

public class WebServiceProduit: IService<Produit>
{
    private readonly HttpClient _httpClient = new()
    {
        BaseAddress = new Uri("http://localhost:5117/api/Produit/")
    };

    public async Task<IEnumerable<Produit>> GetAllAsync()
    {
        return await _httpClient.GetFromJsonAsync<IEnumerable<Produit>>("GetAll");
    }

    public async Task<Produit> GetByIdAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<Produit>($"Get/{id}");
    }
    
    public async Task<Produit> GetDetail(int id)
    {
        return await _httpClient.GetFromJsonAsync<Produit>($"GetDetailProduit/{id}");
    }

    public async Task<IEnumerable<Produit>> GetFilteredAsync(string? nomMarque, string? nomTypeProduit, string? search)
    {
        var query = new List<string>();
        if (!string.IsNullOrWhiteSpace(nomMarque)) query.Add($"nomMarque={Uri.EscapeDataString(nomMarque)}");
        if (!string.IsNullOrWhiteSpace(nomTypeProduit)) query.Add($"nomTypeProduit={Uri.EscapeDataString(nomTypeProduit)}");
        if (!string.IsNullOrWhiteSpace(search)) query.Add($"search={Uri.EscapeDataString(search)}");

        var queryString = query.Any() ? "?" + string.Join("&", query) : "";
        return await _httpClient.GetFromJsonAsync<IEnumerable<Produit>>($"GetFiltered{queryString}");
    }

    public async Task<Produit> CreateAsync(Produit produit)
    {
        var response = await _httpClient.PostAsJsonAsync("Post", produit);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Produit>();
    }

    public async Task UpdateAsync(int id, Produit produit)
    {
        var response = await _httpClient.PutAsJsonAsync($"Put/{id}", produit);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"Delete/{id}");
        response.EnsureSuccessStatusCode();
    }
}