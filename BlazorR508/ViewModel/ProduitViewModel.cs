using BlazorR508.Models;
using BlazorR508.Service;
using BlazorR508.Components.Composant;
using System.Timers;
using Timer = System.Timers.Timer;

namespace BlazorR508.ViewModels
{
    public class ProduitViewModel
    {
        private readonly IService<Produit> _produitService;
        private readonly IService<Marque> _marqueService;
        private readonly IService<TypeProduit> _typeProduitService;
        private Action? _refreshUI;

        public Produit[]? FilteredProducts { get; private set; }
        public Marque[]? Marques { get; private set; }
        public TypeProduit[]? TypeProduits { get; private set; }
        public ProduitDetailComponent? ProductDetailModal { get; set; }

        public bool IsMarqueDropdownOpen { get; private set; }
        public bool IsTypeDropdownOpen { get; private set; }
        public string? SelectedMarqueName { get; private set; }
        public string? SelectedTypeName { get; private set; }
        public string SearchQuery { get; set; } = "";
        public bool ShowAddProduct { get; private set; }

        private System.Timers.Timer? debounceTimer;

        public ProduitViewModel(IService<Produit> produitService, IService<Marque> marqueService, IService<TypeProduit> typeProduitService)
        {
            _produitService = produitService;
            _marqueService = marqueService;
            _typeProduitService = typeProduitService;
        }

        public async Task InitializeAsync(Action refreshUI)
        {
            _refreshUI = refreshUI;
            Marques = (await _marqueService.GetAllAsync()).ToArray();
            TypeProduits = (await _typeProduitService.GetAllAsync()).ToArray();
            await ReloadProducts();
        }

        public async Task ReloadProducts()
        {
            FilteredProducts = null;
            await Task.Delay(100);
            FilteredProducts = (await _produitService.GetFilteredAsync(SelectedMarqueName, SelectedTypeName, SearchQuery)).ToArray();
            ShowAddProduct = false;
            _refreshUI?.Invoke();
        }

        public async Task ShowDetails(Produit p)
        {
            if (ProductDetailModal?.VM != null)
            {
                await ProductDetailModal.VM.ShowAsync(p.IdProduit);
            }
        }

        public void ToggleAddProduct() => ShowAddProduct = !ShowAddProduct;
        public void ToggleMarqueDropdown() => IsMarqueDropdownOpen = !IsMarqueDropdownOpen;
        public void ToggleTypeDropdown() => IsTypeDropdownOpen = !IsTypeDropdownOpen;

        public async Task SelectMarque(string? nomMarque)
        {
            IsMarqueDropdownOpen = false;
            SelectedMarqueName = nomMarque;
            await ReloadProducts();
        }

        public async Task SelectType(string? nomType)
        {
            IsTypeDropdownOpen = false;
            SelectedTypeName = nomType;
            await ReloadProducts();
        }

        public void UpdateSearchQuery(string value)
        {
            SearchQuery = value;
            debounceTimer?.Stop();
            debounceTimer = new Timer(300);
            debounceTimer.Elapsed += async (s, e) =>
            {
                debounceTimer?.Stop();
                debounceTimer?.Dispose();
                debounceTimer = null;
                await ReloadProducts();
            };
            debounceTimer.AutoReset = false;
            debounceTimer.Start();
        }
    }
}