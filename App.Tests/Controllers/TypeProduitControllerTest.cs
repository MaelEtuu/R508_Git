using System.Collections.Generic;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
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
public class TypeProduitControllerTests
{
    private TypeProduitController _controller;
    private AppDbContext _context;
    private TypeProduitManager _manager;
    private IMapper _mapper;
    private TypeProduit _typeProduitCommun;

    [TestInitialize]
    public async Task Initialize()
    {
        DbContextOptions<AppDbContext> options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: $"TestDb_{System.Guid.NewGuid()}")
            .Options;

        _context = new AppDbContext(options);
        _manager = new TypeProduitManager(_context);

        MapperConfiguration config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<MapperProfile>();
        });
        _mapper = config.CreateMapper();

        _controller = new TypeProduitController(_manager, _mapper);

        _context.TypeProduits.RemoveRange(_context.TypeProduits);
        await _context.SaveChangesAsync();

        _typeProduitCommun = new TypeProduit()
        {
            NomTypeProduit = "TypeCommun"
        };
        await _manager.AddAsync(_typeProduitCommun);
    }

    [TestMethod]
    public async Task GetTypeProduitTest()
    {
        // Given : un type produit existant
        // When : on récupère ce type produit par ID
        ActionResult<TypeProduitDTO> result = await _controller.Get(_typeProduitCommun.IdTypeProduit);

        // Then : le type produit retourné correspond au type attendu
        Assert.IsNotNull(result);
        Assert.IsNotNull(result.Value);
        Assert.AreEqual(_typeProduitCommun.NomTypeProduit, result.Value.NomTypeProduit);
    }

    [TestMethod]
    public async Task NotFoundGetTypeProduitTest()
    {
        // Given : aucun type produit existant avec l'ID 0
        // When : on tente de récupérer ce type produit
        ActionResult<TypeProduitDTO> result = await _controller.Get(0);

        // Then : on obtient NotFound
        Assert.IsInstanceOfType(result.Result, typeof(NotFoundResult));
    }

    [TestMethod]
    public async Task GetTypeProduitsTest()
    {
        // Given : des types de produits existants
        // When : on récupère tous les types de produits
        ActionResult<IEnumerable<TypeProduitDTO>> result = await _controller.GetAll();

        // Then : la liste contient le type produit commun
        Assert.IsNotNull(result);
        Assert.IsTrue(result.Value.Any(tp => tp.NomTypeProduit == _typeProduitCommun.NomTypeProduit));
    }

    [TestMethod]
    public async Task PostTypeProduitTest()
    {
        // Given : un nouveau type produit
        TypeProduit typeProduit = new TypeProduit { NomTypeProduit = "TypePost" };

        // When : on poste ce type produit
        ActionResult<TypeProduitDTO> actionResult = await _controller.Post(_mapper.Map<TypeProduitDTO>(typeProduit));
        CreatedAtActionResult? created = actionResult.Result as CreatedAtActionResult;

        // Then : le type produit est créé
        Assert.IsNotNull(created);
        TypeProduitDTO createdTypeProduit = (TypeProduitDTO)created.Value;
        Assert.AreEqual(typeProduit.NomTypeProduit, createdTypeProduit.NomTypeProduit);
    }

    [TestMethod]
    public async Task DeleteTypeProduitTest()
    {
        // Given : un type produit existant
        // When : on supprime ce type produit
        IActionResult result = await _controller.Delete(_typeProduitCommun.IdTypeProduit);

        // Then : le type produit est supprimé
        Assert.IsInstanceOfType(result, typeof(NoContentResult));
        ActionResult<TypeProduit> deleted = await _manager.GetByIdAsync(_typeProduitCommun.IdTypeProduit);
        Assert.IsNull(deleted.Value);
    }

    [TestMethod]
    public async Task PutTypeProduitTest()
    {
        // Given : un type produit existant et un type produit mis à jour
        TypeProduit updated = new TypeProduit()
        {
            IdTypeProduit = _typeProduitCommun.IdTypeProduit,
            NomTypeProduit = "TypeUpdated"
        };

        // When : on appelle PUT pour mettre à jour le type produit
        ActionResult result = await _controller.Put(_typeProduitCommun.IdTypeProduit, _mapper.Map<TypeProduitDTO>(updated));

        // Then : le type produit a été mis à jour
        Assert.IsInstanceOfType(result, typeof(NoContentResult));
        ActionResult<TypeProduit> fetched = await _manager.GetByIdAsync(_typeProduitCommun.IdTypeProduit);
        Assert.AreEqual("TypeUpdated", fetched.Value.NomTypeProduit);
    }

    [TestCleanup]
    public async Task Cleanup()
    {
        _context.TypeProduits.RemoveRange(_context.TypeProduits);
        await _context.SaveChangesAsync();
    }
}