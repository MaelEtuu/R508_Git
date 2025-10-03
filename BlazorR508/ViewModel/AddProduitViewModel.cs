using BlazorR508.Models;
using BlazorR508.Service;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace BlazorR508.ViewModels;

public class AddProduitViewModel
{
    private readonly IService<Produit> _produitService;
    private readonly IService<Marque> _marqueService;
    private readonly IService<TypeProduit> _typeProduitService;
    private readonly FormStateService _formState;

    public Produit NewProduct { get; set; } = new();
    public Marque[] Marques { get; private set; } = Array.Empty<Marque>();
    public TypeProduit[] TypeProduits { get; private set; } = Array.Empty<TypeProduit>();

    public string Message { get; private set; } = string.Empty;

    // Inline create
    public bool ShowCreateMarqueForm { get; private set; }
    public bool ShowCreateTypeProduitForm { get; private set; }
    public string NewMarqueName { get; set; } = string.Empty;
    public string NewTypeProduitName { get; set; } = string.Empty;

    // Sélections
    public string SelectedMarqueName { get; private set; } = string.Empty;
    public string SelectedTypeProduitName { get; private set; } = string.Empty;

    public EventCallback OnProductAdded { get; set; }

    public AddProduitViewModel(IService<Produit> produitService, IService<Marque> marqueService, IService<TypeProduit> typeProduitService, FormStateService formState)
    {
        _produitService = produitService;
        _marqueService = marqueService;
        _typeProduitService = typeProduitService;
        _formState = formState;
    }

    public async Task InitializeAsync()
    {
        Marques = (await _marqueService.GetAllAsync()).ToArray();
        TypeProduits = (await _typeProduitService.GetAllAsync()).ToArray();

        if (_formState.SavedProduct != null)
        {
            NewProduct = _formState.SavedProduct;
            SelectedMarqueName = NewProduct.NomMarque ?? string.Empty;
            SelectedTypeProduitName = NewProduct.NomTypeProduit ?? string.Empty;
        }
    }

    public async Task AddProductAsync()
    {
        if (string.IsNullOrWhiteSpace(NewProduct.NomProduit))
        {
            Message = "Le nom du produit est obligatoire.";
            return;
        }
        if (string.IsNullOrWhiteSpace(NewProduct.NomMarque))
        {
            Message = "La marque est obligatoire.";
            return;
        }
        if (string.IsNullOrWhiteSpace(NewProduct.NomTypeProduit))
        {
            Message = "Le type de produit est obligatoire.";
            return;
        }

        try
        {
            await _produitService.CreateAsync(NewProduct);
            Message = "Produit ajouté avec succès !";

            NewProduct = new Produit();
            SelectedMarqueName = string.Empty;
            SelectedTypeProduitName = string.Empty;
            _formState.SavedProduct = null;

            await OnProductAdded.InvokeAsync();
        }
        catch (Exception ex)
        {
            Message = $"Erreur : {ex.Message}";
        }
    }

    public void UpdateState()
    {
        _formState.SavedProduct = NewProduct;
    }

    public void OnMarqueChanged(ChangeEventArgs e)
    {
        SelectedMarqueName = e.Value?.ToString() ?? string.Empty;
        NewProduct.NomMarque = string.IsNullOrWhiteSpace(SelectedMarqueName) ? null : SelectedMarqueName;
        UpdateState();
    }

    public void OnTypeProduitChanged(ChangeEventArgs e)
    {
        SelectedTypeProduitName = e.Value?.ToString() ?? string.Empty;
        NewProduct.NomTypeProduit = string.IsNullOrWhiteSpace(SelectedTypeProduitName) ? null : SelectedTypeProduitName;
        UpdateState();
    }

    // Création Marque
    public void ShowCreateMarque() => ShowCreateMarqueForm = true;
    public void CancelCreateMarque() => ShowCreateMarqueForm = false;

    public async Task CreateMarqueAsync()
    {
        if (!string.IsNullOrWhiteSpace(NewMarqueName))
        {
            var newMarque = new Marque { NomMarque = NewMarqueName };
            await _marqueService.CreateAsync(newMarque);
            Marques = (await _marqueService.GetAllAsync()).ToArray();

            SelectedMarqueName = NewMarqueName;
            NewProduct.NomMarque = NewMarqueName;
            ShowCreateMarqueForm = false;
            Message = "Marque créée et sélectionnée avec succès !";
        }
    }

    // Création TypeProduit
    public void ShowCreateTypeProduit() => ShowCreateTypeProduitForm = true;
    public void CancelCreateTypeProduit() => ShowCreateTypeProduitForm = false;

    public async Task CreateTypeProduitAsync()
    {
        if (!string.IsNullOrWhiteSpace(NewTypeProduitName))
        {
            var newTypeProduit = new TypeProduit { NomTypeProduit = NewTypeProduitName };
            await _typeProduitService.CreateAsync(newTypeProduit);
            TypeProduits = (await _typeProduitService.GetAllAsync()).ToArray();

            SelectedTypeProduitName = NewTypeProduitName;
            NewProduct.NomTypeProduit = NewTypeProduitName;
            ShowCreateTypeProduitForm = false;
            Message = "Type produit créé et sélectionné avec succès !";
        }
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

            NewProduct.UriPhoto = $"images/{uniqueFileName}";
            NewProduct.NomPhoto = file.Name;

            UpdateState();
        }
    }
}