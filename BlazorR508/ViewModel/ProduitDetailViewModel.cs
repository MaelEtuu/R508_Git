using BlazorR508.Models;
using BlazorR508.Service;
using Microsoft.AspNetCore.Components.Forms;

namespace BlazorR508.ViewModels;

public class ProduitDetailViewModel
{
    private readonly IService<Produit> _produitService;
    private readonly IService<Marque> _marqueService;
    private readonly IService<TypeProduit> _typeProduitService;

    public bool IsVisible { get; private set; }
    public bool IsEditMode { get; private set; }
    public string Message { get; private set; } = string.Empty;

    public Produit ProduitDetail { get; private set; } = new();
    public Produit EditedProduct { get; private set; } = new();
    private Produit OriginalProduct { get; set; } = new();

    public Marque[] Marques { get; private set; } = Array.Empty<Marque>();
    public TypeProduit[] TypeProduits { get; private set; } = Array.Empty<TypeProduit>();

    public Produit[] ProduitsSimilairesType { get; private set; } = Array.Empty<Produit>();
    public Produit[] ProduitsSimilairesMarque { get; private set; } = Array.Empty<Produit>();

    private int _currentProductId;

    public ProduitDetailViewModel(IService<Produit> produitService, IService<Marque> marqueService, IService<TypeProduit> typeProduitService)
    {
        _produitService = produitService;
        _marqueService = marqueService;
        _typeProduitService = typeProduitService;
    }

    public async Task InitializeAsync()
    {
        Marques = (await _marqueService.GetAllAsync()).ToArray();
        TypeProduits = (await _typeProduitService.GetAllAsync()).ToArray();
    }

    public async Task ShowAsync(int productId)
    {
        _currentProductId = productId;
        IsVisible = true;
        IsEditMode = false;
        Message = string.Empty;

        await LoadDataAsync();
        await LoadProduitsSimilairesAsync();
    }

    private async Task LoadDataAsync()
    {
        ProduitDetail = await _produitService.GetDetail(_currentProductId);

        EditedProduct = new Produit
        {
            IdProduit = ProduitDetail.IdProduit,
            NomProduit = ProduitDetail.NomProduit,
            Description = ProduitDetail.Description,
            UriPhoto = ProduitDetail.UriPhoto,
            NomPhoto = ProduitDetail.NomPhoto,
            StockReel = ProduitDetail.StockReel,
            StockMin = ProduitDetail.StockMin,
            StockMax = ProduitDetail.StockMax,
            NomMarque = ProduitDetail.NomMarque ?? "",
            NomTypeProduit = ProduitDetail.NomTypeProduit ?? ""
        };

        OriginalProduct = new Produit
        {
            IdProduit = EditedProduct.IdProduit,
            NomProduit = EditedProduct.NomProduit,
            Description = EditedProduct.Description,
            UriPhoto = EditedProduct.UriPhoto,
            NomPhoto = EditedProduct.NomPhoto,
            StockReel = EditedProduct.StockReel,
            StockMin = EditedProduct.StockMin,
            StockMax = EditedProduct.StockMax,
            NomMarque = EditedProduct.NomMarque,
            NomTypeProduit = EditedProduct.NomTypeProduit
        };
    }

    public void StartEdit() => IsEditMode = true;

    public void CancelEdit()
    {
        EditedProduct = OriginalProduct;
        IsEditMode = false;
    }

    public async Task SaveProductAsync()
    {
        await _produitService.UpdateAsync(EditedProduct.IdProduit, EditedProduct);
        Message = "Produit modifié avec succès !";
        await LoadDataAsync();
        IsEditMode = false;
    }

    public async Task DeleteProductAsync(int id)
    {
        if (!string.IsNullOrEmpty(ProduitDetail.UriPhoto))
        {
            string filePath = Path.Combine(Environment.CurrentDirectory, ProduitDetail.UriPhoto);
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
        await _produitService.DeleteAsync(id);
        await CloseAsync();
    }

    public async Task OnFileSelected(InputFileChangeEventArgs e)
    {
        var file = e.File;
        if (file != null)
        {
            var folderPath = Path.Combine(Environment.CurrentDirectory, "images");
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var uniqueFileName = $"{Guid.NewGuid()}_{file.Name}";
            var filePath = Path.Combine(folderPath, uniqueFileName);

            using var stream = File.Create(filePath);
            await file.OpenReadStream().CopyToAsync(stream);

            EditedProduct.UriPhoto = $"images/{uniqueFileName}";
            EditedProduct.NomPhoto = file.Name;
        }
    }

    private async Task LoadProduitsSimilairesAsync()
    {
        ProduitsSimilairesType = Array.Empty<Produit>();
        ProduitsSimilairesMarque = Array.Empty<Produit>();

        if (!string.IsNullOrEmpty(ProduitDetail.NomTypeProduit))
        {
            ProduitsSimilairesType = (await _produitService.GetFilteredAsync(null, ProduitDetail.NomTypeProduit, null)).ToArray();
        }

        if (!string.IsNullOrEmpty(ProduitDetail.NomMarque))
        {
            ProduitsSimilairesMarque = (await _produitService.GetFilteredAsync(ProduitDetail.NomMarque, null, null)).ToArray();
        }
    }

    public async Task ShowProduitSimilaire(Produit p)
    {
        _currentProductId = p.IdProduit;
        await LoadDataAsync();
        await LoadProduitsSimilairesAsync();
    }

    public Task CloseAsync()
    {
        IsVisible = false;
        IsEditMode = false;
        Message = string.Empty;
        return Task.CompletedTask;
    }
}