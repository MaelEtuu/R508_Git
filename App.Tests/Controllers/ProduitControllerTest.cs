using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using App.Context;
using App.Controllers;
using App.DTO;
using App.Mappers;
using App.Models;
using App.Models.Repository;

namespace App.Tests.Controllers;

[TestClass]
[TestCategory("integration")]
public class ProduitControllerTests
{
    private ProduitController _controller;
    private AppDbContext _context;
    private ProduitManager _manager;
    private IMapper _mapper;
    private Produit _produitCommun;
    private Marque _marqueCommun;
    private TypeProduit _typeProduitCommun;

    [TestInitialize]
    public async Task Initialize()
    {
        // Given : DbContext InMemory, Manager et Controller
        DbContextOptions<AppDbContext> options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: $"TestDb_{System.Guid.NewGuid()}")
            .Options;

        _context = new AppDbContext(options);
        _manager = new ProduitManager(_context);
        var marqueRepo = new MarqueManager(_context);
        var typeProduitRepo = new TypeProduitManager(_context);

        MapperConfiguration config = new MapperConfiguration(cfg => cfg.AddProfile<MapperProfile>());
        _mapper = config.CreateMapper();

        _controller = new ProduitController(_manager, marqueRepo, typeProduitRepo, _mapper);

        // Nettoyage + insertion des données communes
        _context.Produits.RemoveRange(_context.Produits);
        _context.Marques.RemoveRange(_context.Marques);
        _context.TypeProduits.RemoveRange(_context.TypeProduits);
        await _context.SaveChangesAsync();

        _marqueCommun = new Marque { NomMarque = "MarqueCommun" };
        _typeProduitCommun = new TypeProduit { NomTypeProduit = "TypeCommun" };
        await _context.Marques.AddAsync(_marqueCommun);
        await _context.TypeProduits.AddAsync(_typeProduitCommun);
        await _context.SaveChangesAsync();

        _produitCommun = new Produit
        {
            NomProduit = "ProduitCommun",
            Description = "Produit test",
            NomPhoto = "photo_default.jpg",
            UriPhoto = "/images/photo_default.jpg",
            IdMarque = _marqueCommun.IdMarque,
            IdTypeProduit = _typeProduitCommun.IdTypeProduit,
            StockReel = 10,
            StockMin = 1,
            StockMax = 20
        };
        await _manager.AddAsync(_produitCommun);
    }

    [TestMethod]
    public async Task GetProduitTest()
    {
        // Given : un produit existant en base
        // When : on récupère le produit par son ID
        ActionResult<ProduitDTO> result = await _controller.Get(_produitCommun.IdProduit);

        // Then : le produit retourné correspond à celui en base
        Assert.IsNotNull(result.Value);
        Assert.AreEqual(_produitCommun.NomProduit, result.Value.NomProduit);
    }

    [TestMethod]
    public async Task NotFoundGetProduitTest()
    {
        // When : on appelle Get avec un ID inexistant
        ActionResult<ProduitDTO> result = await _controller.Get(0);

        // Then : on obtient NotFound
        Assert.IsInstanceOfType(result.Result, typeof(NotFoundResult));
    }

    [TestMethod]
    public async Task GetProduitsTest()
    {
        // When : on récupère tous les produits
        var result = await _controller.GetAll();

        // Then : la liste contient au moins le produit commun
        var okResult = result.Result as OkObjectResult;
        Assert.IsNotNull(okResult);
        var produits = okResult.Value as IEnumerable<ProduitDTO>;
        Assert.IsNotNull(produits);
        Assert.IsTrue(produits.Any(p => p.NomProduit == _produitCommun.NomProduit));
    }

    [TestMethod]
    public async Task PostProduitTest()
    {
        // Given : un produit à ajouter
        Produit produit = new Produit
        {
            NomProduit = "ProduitPost",
            Description = "Description test",
            NomPhoto = "photo_post.jpg",
            UriPhoto = "/images/photo_post.jpg",
            IdMarque = _marqueCommun.IdMarque,
            IdTypeProduit = _typeProduitCommun.IdTypeProduit,
            StockReel = 5,
            StockMin = 1,
            StockMax = 10
        };

        // When : on appelle l'API POST
        ActionResult<ProduitDTO> actionResult = await _controller.Post(_mapper.Map<DetailProduitDTO>(produit));

        // Then : le produit est créé
        var created = actionResult.Result as CreatedAtActionResult;
        Assert.IsNotNull(created);
        var createdProduit = (ProduitDTO)created.Value;
        Assert.AreEqual(produit.NomProduit, createdProduit.NomProduit);
    }

    [TestMethod]
    public async Task DeleteProduitTest()
    {
        // Given : un produit existant
        // When : on appelle DELETE
        IActionResult result = await _controller.Delete(_produitCommun.IdProduit);

        // Then : suppression réussie
        Assert.IsInstanceOfType(result, typeof(NoContentResult));
        ActionResult<Produit> deletedProduit = await _manager.GetByIdAsync(_produitCommun.IdProduit);
        Assert.IsNull(deletedProduit.Value);
    }

    [TestMethod]
    public async Task PutProduitTest()
    {
        // Given : un produit existant et des modifications
        Produit produitUpdate = new Produit
        {
            IdProduit = _produitCommun.IdProduit,
            NomProduit = "ProduitUpdated",
            Description = "Description mise à jour",
            NomPhoto = "photo_updated.jpg",
            UriPhoto = "/images/photo_updated.jpg",
            IdMarque = _marqueCommun.IdMarque,
            IdTypeProduit = _typeProduitCommun.IdTypeProduit,
            StockReel = 15,
            StockMin = 5,
            StockMax = 25
        };

        // When : on appelle PUT pour mettre à jour
        ActionResult result = await _controller.Put(_produitCommun.IdProduit, _mapper.Map<DetailProduitDTO>(produitUpdate));

        // Then : la mise à jour est effective
        Assert.IsInstanceOfType(result, typeof(NoContentResult));
        ActionResult<Produit> fetched = await _manager.GetByIdAsync(_produitCommun.IdProduit);
        Assert.AreEqual("ProduitUpdated", fetched.Value.NomProduit);
        Assert.AreEqual("Description mise à jour", fetched.Value.Description);
    }

    [TestMethod]
    public async Task GetFilteredTest()
    {
        // Given : deux produits ajoutés
        Produit produit1 = new Produit
        {
            NomProduit = "Chaussures Nike",
            Description = "Sport",
            NomPhoto = "photo1.jpg",
            UriPhoto = "/images/photo1.jpg",
            IdMarque = _marqueCommun.IdMarque,
            IdTypeProduit = _typeProduitCommun.IdTypeProduit,
            StockReel = 10,
            StockMin = 1,
            StockMax = 20
        };
        Produit produit2 = new Produit
        {
            NomProduit = "Chaussures Adidas",
            Description = "Lifestyle",
            NomPhoto = "photo2.jpg",
            UriPhoto = "/images/photo2.jpg",
            IdMarque = _marqueCommun.IdMarque,
            IdTypeProduit = _typeProduitCommun.IdTypeProduit,
            StockReel = 12,
            StockMin = 2,
            StockMax = 25
        };
        await _manager.AddAsync(produit1);
        await _manager.AddAsync(produit2);

        // When : on filtre sur "Nike"
        var result = await _controller.GetFiltered(null, null, "Nike");

        // Then : on ne récupère que le produit correspondant
        var okResult = result.Result as OkObjectResult;
        Assert.IsNotNull(okResult);
        var produits = okResult.Value as IEnumerable<DetailProduitDTO>;
        Assert.IsNotNull(produits);
        var list = produits.ToList();
        Assert.AreEqual(1, list.Count);
        Assert.AreEqual("Chaussures Nike", list[0].NomProduit);
    }

    [TestMethod]
    public async Task GetFiltered_EmptyResultTest()
    {
        // Given : un produit ajouté
        Produit produit = new Produit
        {
            NomProduit = "ProduitInexistant",
            Description = "Test",
            NomPhoto = "photo_inexistant.jpg",
            UriPhoto = "/images/photo_inexistant.jpg",
            IdMarque = _marqueCommun.IdMarque,
            IdTypeProduit = _typeProduitCommun.IdTypeProduit,
            StockReel = 5,
            StockMin = 1,
            StockMax = 10
        };
        await _manager.AddAsync(produit);

        // When : on filtre sur un terme inexistant
        ActionResult<IEnumerable<DetailProduitDTO>> result = await _controller.GetFiltered(null, null, "InexistantNom");

        // Then : la liste retournée est vide
        var okResult = result.Result as OkObjectResult;
        Assert.IsNotNull(okResult);
        var list = okResult.Value as IEnumerable<DetailProduitDTO>;
        Assert.IsNotNull(list);
        Assert.AreEqual(0, list.Count());
    }

    [TestCleanup]
    public async Task Cleanup()
    {
        _context.Produits.RemoveRange(_context.Produits);
        _context.Marques.RemoveRange(_context.Marques);
        _context.TypeProduits.RemoveRange(_context.TypeProduits);
        await _context.SaveChangesAsync();
    }
}