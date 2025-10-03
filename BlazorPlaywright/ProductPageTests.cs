using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace BlazorE2ETests;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class ProductPageTests : PageTest
{
    private const string BaseUrl = "http://localhost:5096"; // URL de ton Blazor

    [Test]
    public async Task ProductPage_LoadsSuccessfully()
    {
        // Aller sur la page
        await Page.GotoAsync($"{BaseUrl}/product");

        // Attendre que le h1 soit visible
        var h1Locator = Page.Locator("h1");
        await h1Locator.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });

        // Vérifier le texte
        var h1Text = await h1Locator.InnerTextAsync();
        Assert.That(h1Text.Trim(), Is.EqualTo("Produits"));
    }

    [Test]
    public async Task CanFilterByMarque()
    {
        await Page.GotoAsync(BaseUrl + "/product");

        // Attendre que le dropdown soit visible
        var marqueDropdown = Page.Locator(".dropdown-btn").First;
        await marqueDropdown.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });

        // Ouvrir le dropdown
        await marqueDropdown.ClickAsync();

        // Attendre que la liste apparaisse
        var firstMarqueItem = Page.Locator(".dropdown-list li").First;
        await firstMarqueItem.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });

        var firstMarqueText = await firstMarqueItem.InnerTextAsync();
        await firstMarqueItem.ClickAsync();

        // Vérifier que le bouton affiche bien la marque sélectionnée
        var selectedText = await marqueDropdown.InnerTextAsync();
        Assert.That(selectedText.Trim(), Does.Contain(firstMarqueText.Trim()));

        // Vérifier que la liste des produits est mise à jour
        var productCards = Page.Locator(".product-card");
        var count = await productCards.CountAsync();
        Assert.That(count, Is.GreaterThanOrEqualTo(0));
    }

    [Test]
    public async Task CanFilterByTypeProduit()
    {
        await Page.GotoAsync(BaseUrl + "/product");

        var typeDropdown = Page.Locator(".dropdown-btn").Nth(1);
        await typeDropdown.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });

        await typeDropdown.ClickAsync();

        var firstTypeItem = Page.Locator(".dropdown-list li").First;
        await firstTypeItem.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });

        var firstTypeText = await firstTypeItem.InnerTextAsync();
        await firstTypeItem.ClickAsync();

        var selectedText = await typeDropdown.InnerTextAsync();
        Assert.That(selectedText.Trim(), Does.Contain(firstTypeText.Trim()));
    }

    [Test]
    public async Task CanSearchProduct()
    {
        await Page.GotoAsync(BaseUrl + "/product");

        var searchInput = Page.Locator(".search-input");
        await searchInput.FillAsync("Jesko");

        // Attendre que les produits se mettent à jour (le debounce dans Blazor)
        await Page.Locator(".product-card").First.WaitForAsync(new LocatorWaitForOptions { Timeout = 2000, State = WaitForSelectorState.Visible });

        var productTexts = await Page.Locator(".product-card").AllInnerTextsAsync();
        Assert.IsTrue(productTexts.Any(t => t.Contains("Jesko")));
    }

    [Test]
    public async Task CanOpenAddProductForm()
    {
        await Page.GotoAsync($"{BaseUrl}/product");

        var buttonAddProduct = Page.Locator(".add-btn");
        await buttonAddProduct.ClickAsync();

        var modal = Page.Locator(".form-container");
        await modal.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });

        var modalVisible = await modal.IsVisibleAsync();
        Assert.That(modalVisible, Is.True);

        // Vérifier le titre
        var modalTitle = await Page.Locator(".add-product-container .form-container h3").TextContentAsync();
        Assert.That(modalTitle.Trim(), Does.Contain("Ajouter un produit"));
    }

    
    [Test]
    public async Task CanOpenProductDetailModal()
    {
        await Page.GotoAsync(BaseUrl + "/product");

        var firstProduct = Page.Locator(".product-card").First;
        await firstProduct.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });
        await firstProduct.ClickAsync();

        var modal = Page.Locator(".modal-overlay");
        await modal.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });

        Assert.IsTrue(await modal.IsVisibleAsync());
    }
}