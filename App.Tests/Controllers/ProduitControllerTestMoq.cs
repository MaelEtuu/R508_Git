using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using App.Controllers;
using App.DTO;
using App.Mappers;
using App.Models;
using App.Models.Directory;

namespace App.Tests.Controllers;

[TestClass]
[TestCategory("unit")]
public class ProduitControllerTestMoq
{
    private Mock<IDataRepository<Produit>> _mockRepo;
    private ProduitController _controller;
    private Produit _produitCommun;
    private IMapper _mapper;

    [TestInitialize]
    public void Initialize()
    {
        _mockRepo = new Mock<IDataRepository<Produit>>();
        _produitCommun = new Produit { IdProduit = 1, NomProduit = "ProduitDefault" };

        MapperConfiguration config = new MapperConfiguration(cfg => cfg.AddProfile<MapperProfile>());
        _mapper = config.CreateMapper();

        var mockMarqueRepo = new Mock<IDataRepository<Marque>>();
        var mockTypeRepo = new Mock<IDataRepository<TypeProduit>>();

        _controller = new ProduitController(_mockRepo.Object, mockMarqueRepo.Object, mockTypeRepo.Object, _mapper);
    }

    [TestMethod]
    public async Task GetProduitTest()
    {
        // Given : un produit existant
        _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(_produitCommun);

        // When : on récupère le produit par ID
        ActionResult<ProduitDTO> result = await _controller.Get(1);

        // Then : le produit retourné correspond à celui attendu
        Assert.IsNotNull(result.Value);
        Assert.AreEqual("ProduitDefault", result.Value.NomProduit);
    }

    [TestMethod]
    public void NotFoundGetProduitTestMoq()
    {
        // Given : aucun produit existant avec l'ID 0
        _mockRepo.Setup(r => r.GetByIdAsync(0)).ReturnsAsync(new ActionResult<Produit>((Produit?)null));

        // When : on tente de récupérer le produit
        ActionResult<ProduitDTO> result = _controller.Get(0).GetAwaiter().GetResult();

        // Then : on obtient NotFound
        Assert.IsInstanceOfType(result.Result, typeof(NotFoundResult));
    }

    [TestMethod]
    public async Task GetAllProduitsTest()
    {
        // Given : une liste de produits existants
        List<Produit> produits = new List<Produit>
        {
            _produitCommun,
            new Produit { IdProduit = 2, NomProduit = "Produit2" }
        };
        _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(new ActionResult<IEnumerable<Produit>>(produits));

        // When : on récupère tous les produits
        var result = await _controller.GetAll();

        // Then : la liste contient les produits attendus
        var okResult = result.Result as OkObjectResult;
        Assert.IsNotNull(okResult);
        var list = okResult.Value as IEnumerable<ProduitDTO>;
        Assert.IsNotNull(list);
        Assert.AreEqual(2, list.Count());
    }

    [TestMethod]
    public void PostProduitTestMoq()
    {
        // Given : un nouveau produit
        Produit produit = new Produit { IdProduit = 3, NomProduit = "Produit3" };
        _mockRepo.Setup(r => r.AddAsync(produit)).Returns(Task.CompletedTask).Verifiable();

        // When : on poste le produit
        ActionResult<ProduitDTO> result = _controller.Post(_mapper.Map<DetailProduitDTO>(produit)).GetAwaiter().GetResult();

        // Then : le produit est créé
        Assert.IsInstanceOfType(result.Result, typeof(CreatedAtActionResult));
        _mockRepo.Verify(r => r.AddAsync(It.IsAny<Produit>()), Times.Once);
    }

    [TestMethod]
    public void PutProduitTestMoq()
    {
        // Given : un produit existant et un produit mis à jour
        Produit updated = new Produit { IdProduit = 1, NomProduit = "Updated" };
        _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new ActionResult<Produit>(_produitCommun));
        _mockRepo.Setup(r => r.UpdateAsync(_produitCommun, updated)).Returns(Task.CompletedTask).Verifiable();

        // When : on appelle PUT
        ActionResult result = _controller.Put(1, _mapper.Map<DetailProduitDTO>(updated)).GetAwaiter().GetResult();

        // Then : la mise à jour a été effectuée
        Assert.IsInstanceOfType(result, typeof(NoContentResult));
    }

    [TestMethod]
    public void DeleteProduitTestMoq()
    {
        // Given : un produit existant
        _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new ActionResult<Produit>(_produitCommun));
        _mockRepo.Setup(r => r.DeleteAsync(_produitCommun)).Returns(Task.CompletedTask).Verifiable();

        // When : on appelle DELETE
        IActionResult result = _controller.Delete(1).GetAwaiter().GetResult();

        // Then : le produit est supprimé
        Assert.IsInstanceOfType(result, typeof(NoContentResult));
    }

    [TestMethod]
    public async Task GetDetailProduit_ReturnsDetailProduit()
    {
        // Given : un produit existant
        Produit produit = new Produit { IdProduit = 1, NomProduit = "ProduitTest", Description = "Description test" };
        _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new ActionResult<Produit>(produit));

        // When : on récupère le détail du produit
        ActionResult<DetailProduitDTO> result = await _controller.GetDetailProduit(1);

        // Then : le produit retourné correspond au produit attendu
        Assert.IsNotNull(result.Value);
        Assert.IsInstanceOfType(result.Value, typeof(DetailProduitDTO));
        Assert.AreEqual("ProduitTest", result.Value.NomProduit);
    }

    [TestMethod]
    public async Task GetDetailProduit_NotFound()
    {
        // Given : aucun produit avec l'ID 999
        _mockRepo.Setup(r => r.GetByIdAsync(999)).ReturnsAsync(new ActionResult<Produit>((Produit?)null));

        // When : on tente de récupérer ce produit
        ActionResult<DetailProduitDTO> result = await _controller.GetDetailProduit(999);

        // Then : on obtient NotFound
        Assert.IsInstanceOfType(result.Result, typeof(NotFoundResult));
    }

    [TestMethod]
    public async Task GetFiltered_ReturnsFilteredList()
    {
        // Given : deux produits existants
        List<Produit> produits = new List<Produit>
        {
            new Produit { IdProduit = 1, NomProduit = "ProduitA" },
            new Produit { IdProduit = 2, NomProduit = "ProduitB" }
        };
        _mockRepo.Setup(r => r.GetFilteredAsync(null, null, "Produit"))
                 .ReturnsAsync(new ActionResult<IEnumerable<Produit>>(produits));

        // When : on filtre avec le mot "Produit"
        var result = await _controller.GetFiltered(null, null, "Produit");

        // Then : la liste retournée contient les deux produits
        var okResult = result.Result as OkObjectResult;
        Assert.IsNotNull(okResult);
        var list = okResult.Value as IEnumerable<DetailProduitDTO>;
        Assert.IsNotNull(list);
        var array = list.ToList();
        Assert.AreEqual(2, array.Count);
        Assert.AreEqual("ProduitA", array[0].NomProduit);
        Assert.AreEqual("ProduitB", array[1].NomProduit);
    }

    [TestMethod]
    public async Task GetFiltered_EmptyList()
    {
        // Given : aucun produit correspondant au filtre
        _mockRepo.Setup(r => r.GetFilteredAsync("Koenigsegg", null, null))
                 .ReturnsAsync(new ActionResult<IEnumerable<Produit>>(new List<Produit>()));

        // When : on filtre avec "Koenigsegg"
        var result = await _controller.GetFiltered("Koenigsegg", null, null);

        // Then : la liste retournée est vide
        var okResult = result.Result as OkObjectResult;
        Assert.IsNotNull(okResult);
        var list = okResult.Value as IEnumerable<DetailProduitDTO>;
        Assert.IsNotNull(list);
        Assert.AreEqual(0, list.Count());
    }
}