using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using App.Context;
using App.Controllers;
using App.DTO;
using App.Mappers;
using App.Models;
using App.Models.Repository;

namespace App.Tests.Controllers;

[TestClass]
[TestCategory("integration")]
public class MarqueControllerTests
{
    private MarqueController _controller;
    private AppDbContext _context;
    private MarqueManager _manager;
    private IMapper _mapper;
    private Marque _marqueCommun;

    [TestInitialize]
    public async Task Initialize()
    {
        DbContextOptions<AppDbContext> options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: $"TestDb_{System.Guid.NewGuid()}")
            .Options;

        _context = new AppDbContext(options);
        _manager = new MarqueManager(_context);

        MapperConfiguration config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<MapperProfile>();
        });
        _mapper = config.CreateMapper();

        _controller = new MarqueController(_manager, _mapper);

        // Given : nettoyage et insertion d'une marque commune
        _context.Marques.RemoveRange(_context.Marques);
        _context.Produits.RemoveRange(_context.Produits);
        await _context.SaveChangesAsync();

        _marqueCommun = new Marque
        {
            NomMarque = "MarqueCommun"
        };
        await _manager.AddAsync(_marqueCommun);
    }

    [TestMethod]
    public async Task GetmarqueTest()
    {
        // Given : Une marque existante en base
        Marque existingMarque = _marqueCommun;

        // When : On appelle l'API pour récupérer cette marque
        ActionResult<MarqueDTO> result = await _controller.Get(existingMarque.IdMarque);

        // Then : On obtient la marque avec le bon nom
        Assert.IsNotNull(result);
        Assert.IsNotNull(result.Value);
        Assert.AreEqual(existingMarque.NomMarque, result.Value.NomMarque);
    }

    [TestMethod]
    public async Task NotFoundGetmarqueTest()
    {
        // Given : Aucun produit avec l'ID 0
        int invalidId = 0;

        // When : On appelle l'API GET avec un ID inexistant
        ActionResult<MarqueDTO> result = await _controller.Get(invalidId);

        // Then : On obtient un NotFound
        Assert.IsInstanceOfType(result.Result, typeof(NotFoundResult));
    }

    [TestMethod]
    public async Task GetmarquesTest()
    {
        // Given : Au moins une marque en base
        IEnumerable<Marque> marquesInDb = _context.Marques;

        // When : On récupère toutes les marques via l'API
        ActionResult<IEnumerable<MarqueDTO>> result = await _controller.GetAll();

        // Then : La liste contient la marque commune
        Assert.IsNotNull(result);
        Assert.IsTrue(result.Value.Any());
        Assert.IsTrue(result.Value.Any(m => m.NomMarque == _marqueCommun.NomMarque));
    }

    [TestMethod]
    public async Task GetmarqueByStringTest()
    {
        // Given : Une marque existante en base
        string marqueName = _marqueCommun.NomMarque;

        // When : On récupère la marque par son nom
        ActionResult<MarqueDTO> result = await _controller.GetByString(marqueName);

        // Then : On obtient la marque correcte
        Assert.IsNotNull(result);
        Assert.IsNotNull(result.Value);
        Assert.AreEqual(marqueName, result.Value.NomMarque);
    }

    [TestMethod]
    public async Task NotFoundGetmarqueByStringTest()
    {
        // Given : Nom de marque inexistant
        string nonExistent = "NonExistentMarque";

        // When : On appelle l'API GetByString
        ActionResult<MarqueDTO> result = await _controller.GetByString(nonExistent);

        // Then : On obtient un NotFound
        Assert.IsInstanceOfType(result.Result, typeof(NotFoundResult));
    }

    [TestMethod]
    public async Task PostMarqueTest_Entity()
    {
        // Given : Une nouvelle marque à insérer
        Marque newMarque = new Marque
        {
            NomMarque = "MarquePost"
        };

        // When : On appelle l'API POST pour créer la marque
        ActionResult<MarqueDTO> actionResult = await _controller.Post(_mapper.Map<MarqueDTO>(newMarque));

        // Then : La marque est créée avec succès
        Assert.IsInstanceOfType(actionResult.Result, typeof(CreatedAtActionResult));
        CreatedAtActionResult created = (CreatedAtActionResult)actionResult.Result;

        Marque createdMarque = (Marque)created.Value;
        Assert.AreEqual(newMarque.NomMarque, createdMarque.NomMarque);
    }

    [TestMethod]
    public async Task DeletemarqueTest()
    {
        // Given : Une marque existante en base
        int id = _marqueCommun.IdMarque;

        // When : On supprime cette marque via l'API
        IActionResult result = await _controller.Delete(id);

        // Then : La suppression est effective
        Assert.IsInstanceOfType(result, typeof(NoContentResult));
        ActionResult<Marque> deletedMarque = await _manager.GetByIdAsync(id);
        Assert.IsNull(deletedMarque.Value);
    }

    [TestMethod]
    public async Task NotFoundDeletemarqueTest()
    {
        // Given : ID de marque inexistant
        int invalidId = 0;

        // When : On appelle l'API DELETE
        IActionResult result = await _controller.Delete(invalidId);

        // Then : On obtient un NotFound
        Assert.IsInstanceOfType(result, typeof(NotFoundResult));
    }

    [TestMethod]
    public async Task PutmarqueTest()
    {
        // Given : Une marque à mettre à jour
        Marque updatedMarque = new Marque
        {
            IdMarque = _marqueCommun.IdMarque,
            NomMarque = "MarqueUpdated"
        };

        // When : On appelle l'API PUT
        ActionResult result = await _controller.Put(_marqueCommun.IdMarque, _mapper.Map<MarqueDTO>(updatedMarque));

        // Then : La marque est mise à jour correctement
        Assert.IsInstanceOfType(result, typeof(NoContentResult));

        ActionResult<Marque> fetchedMarque = await _manager.GetByIdAsync(_marqueCommun.IdMarque);
        Assert.AreEqual(updatedMarque.NomMarque, fetchedMarque.Value.NomMarque);
    }

    [TestMethod]
    public async Task NotFoundPutmarqueTest()
    {
        // Given : Marque non existante
        Marque updatedMarque = new Marque
        {
            IdMarque = 0,
            NomMarque = "MarqueNonExistant"
        };

        // When : On appelle l'API PUT
        ActionResult result = await _controller.Put(0, _mapper.Map<MarqueDTO>(updatedMarque));

        // Then : On obtient un NotFound
        Assert.IsInstanceOfType(result, typeof(NotFoundResult));
    }

    [TestMethod]
    public async Task BadRequestPutmarqueTest()
    {
        // Given : Marque avec ID différent de celui passé en paramètre
        Marque updatedMarque = new Marque
        {
            IdMarque = _marqueCommun.IdMarque + 1,
            NomMarque = "MarqueMismatched"
        };

        // When : On appelle l'API PUT
        ActionResult result = await _controller.Put(_marqueCommun.IdMarque, _mapper.Map<MarqueDTO>(updatedMarque));

        // Then : On obtient un BadRequest
        Assert.IsInstanceOfType(result, typeof(BadRequestResult));
    }

    [TestMethod]
    public async Task BadRequestPostmarqueTest()
    {
        // Given : Une marque invalide (nom null)
        Marque invalidMarque = new Marque { NomMarque = null };
        _controller.ModelState.AddModelError("Nom", "Required");

        // When : On appelle le POST
        ActionResult<MarqueDTO> actionResult = await _controller.Post(_mapper.Map<MarqueDTO>(invalidMarque));

        // Then : On obtient un BadRequestObjectResult
        Assert.IsInstanceOfType(actionResult.Result, typeof(BadRequestObjectResult));
    }

    [TestCleanup]
    public async Task Cleanup()
    {
        // Given : Nettoyage de la base
        _context.Produits.RemoveRange(_context.Produits);
        _context.Marques.RemoveRange(_context.Marques);
        await _context.SaveChangesAsync();
    }
}