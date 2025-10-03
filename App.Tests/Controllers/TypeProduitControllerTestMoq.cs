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
public class TypeProduitControllerTestMoq
{
    private Mock<IDataRepository<TypeProduit>> _mockRepo;
    private TypeProduitController _controller;
    private TypeProduit _typeProduitCommun;
    private IMapper _mapper;

    [TestInitialize]
    public void Initialize()
    {
        _mockRepo = new Mock<IDataRepository<TypeProduit>>();
        _typeProduitCommun = new TypeProduit { IdTypeProduit = 1, NomTypeProduit = "TypeDefault" };

        MapperConfiguration config = new MapperConfiguration(cfg => cfg.AddProfile<MapperProfile>());
        _mapper = config.CreateMapper();

        _controller = new TypeProduitController(_mockRepo.Object, _mapper);
    }

    [TestMethod]
    public async Task GetTypeProduitTest()
    {
        // Given : un type produit existant
        _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(_typeProduitCommun);

        // When : on récupère ce type produit par ID
        ActionResult<TypeProduitDTO> result = await _controller.Get(1);

        // Then : le type produit retourné correspond au type attendu
        Assert.IsNotNull(result.Value);
        Assert.AreEqual("TypeDefault", result.Value.NomTypeProduit);
    }

    [TestMethod]
    public void NotFoundGetTypeProduitTestMoq()
    {
        // Given : aucun type produit existant avec l'ID 0
        _mockRepo.Setup(r => r.GetByIdAsync(0)).ReturnsAsync(new ActionResult<TypeProduit>((TypeProduit?)null));

        // When : on tente de récupérer ce type produit
        ActionResult<TypeProduitDTO> result = _controller.Get(0).GetAwaiter().GetResult();

        // Then : on obtient NotFound
        Assert.IsInstanceOfType(result.Result, typeof(NotFoundResult));
    }

    [TestMethod]
    public async Task GetAllTypeProduitsTest()
    {
        // Given : plusieurs types produits existants
        List<TypeProduit> list = new List<TypeProduit>
        {
            _typeProduitCommun,
            new TypeProduit { IdTypeProduit = 2, NomTypeProduit = "Type2" }
        };
        _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(list);

        // When : on récupère tous les types produits
        ActionResult<IEnumerable<TypeProduitDTO>> result = await _controller.GetAll();

        // Then : la liste contient tous les types produits
        Assert.AreEqual(2, result.Value.Count());
    }

    [TestMethod]
    public void PostTypeProduitTestMoq()
    {
        // Given : un nouveau type produit
        TypeProduit typeProduit = new TypeProduit { IdTypeProduit = 3, NomTypeProduit = "Type3" };
        _mockRepo.Setup(r => r.AddAsync(typeProduit)).Returns(Task.CompletedTask).Verifiable();

        // When : on poste ce type produit
        ActionResult<TypeProduitDTO> result = _controller.Post(_mapper.Map<TypeProduitDTO>(typeProduit)).GetAwaiter().GetResult();

        // Then : le type produit est créé
        Assert.IsInstanceOfType(result.Result, typeof(CreatedAtActionResult));
        _mockRepo.Verify(r => r.AddAsync(It.IsAny<TypeProduit>()), Times.Once);
    }

    [TestMethod]
    public void PutTypeProduitTestMoq()
    {
        // Given : un type produit existant et un type produit mis à jour
        TypeProduit updated = new TypeProduit { IdTypeProduit = 1, NomTypeProduit = "Updated" };
        _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new ActionResult<TypeProduit>(_typeProduitCommun));
        _mockRepo.Setup(r => r.UpdateAsync(_typeProduitCommun, updated)).Returns(Task.CompletedTask).Verifiable();

        // When : on met à jour le type produit
        ActionResult result = _controller.Put(1, _mapper.Map<TypeProduitDTO>(updated)).GetAwaiter().GetResult();

        // Then : le type produit a été mis à jour
        Assert.IsInstanceOfType(result, typeof(NoContentResult));
    }

    [TestMethod]
    public void DeleteTypeProduitTestMoq()
    {
        // Given : un type produit existant
        _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new ActionResult<TypeProduit>(_typeProduitCommun));
        _mockRepo.Setup(r => r.DeleteAsync(_typeProduitCommun)).Returns(Task.CompletedTask).Verifiable();

        // When : on supprime le type produit
        IActionResult result = _controller.Delete(1).GetAwaiter().GetResult();

        // Then : le type produit est supprimé
        Assert.IsInstanceOfType(result, typeof(NoContentResult));
    }
}