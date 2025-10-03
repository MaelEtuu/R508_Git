using BlazorR508.Components;
using BlazorR508.Models;
using BlazorR508.Service;
using BlazorR508.ViewModels;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddScoped<IService<Produit>, WebServiceProduit>();
builder.Services.AddScoped<IService<Marque>, WebServiceMarque>();
builder.Services.AddScoped<IService<TypeProduit>, WebServiceTypeProduit>();

builder.Services.AddScoped<FormStateService>();

builder.Services.AddScoped<ProduitViewModel>();
builder.Services.AddScoped<AddProduitViewModel>();
builder.Services.AddScoped<GenericPageViewModel<Marque>>();
builder.Services.AddScoped<GenericPageViewModel<TypeProduit>>();
builder.Services.AddScoped<GenericPageViewModel<Produit>>();
builder.Services.AddScoped<ProduitDetailViewModel>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode(); 

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(Directory.GetCurrentDirectory(), "images")),
    RequestPath = "/images"
});

app.Run();

//Playwright