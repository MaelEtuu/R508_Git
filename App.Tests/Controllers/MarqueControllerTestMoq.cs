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
public class MarqueControllerTestMoq
{
    private Mock<IDataRepository<Marque>> _mockRepo;
    private MarqueController _controller;
    private Marque _MarqueCommun;
    private IMapper _mapper;

    [TestInitialize]
    public void Initialize()
    {
        // Given : Initialisation du mock, AutoMapper et MarqueController
        _mockRepo = new Mock<IDataRepository<Marque>>();

        _MarqueCommun = new Marque
        {
            IdMarque = 1,
            NomMarque = "MarqueDefault",
        };

        MapperConfiguration config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<MapperProfile>();
        });
        _mapper = config.CreateMapper();

        _controller = new MarqueController(_mockRepo.Object, _mapper);
    }

    [TestMethod]
    public async Task GetMarqueTest()
    {
        // Given : un repository qui retourne la marque
        _mockRepo.Setup(repo => repo.GetByIdAsync(1))
                 .ReturnsAsync(_MarqueCommun);

        // When : on appelle l'API GET avec l'ID de la marque
        ActionResult<MarqueDTO> result = await _controller.Get(1);

        // Then : on reçoit la marque correspondante
        Assert.IsNotNull(result.Value);
        Assert.IsInstanceOfType(result.Value, typeof(MarqueDTO));
        Assert.AreEqual(_MarqueCommun.NomMarque, result.Value.NomMarque);
        Assert.AreEqual(_MarqueCommun.IdMarque, result.Value.IdMarque);
    }

    [TestMethod]
    public void NotFoundGetMarqueTestMoq()
    {
        // Given : un repository qui ne retourne rien pour l'ID 0
        _mockRepo.Setup(repo => repo.GetByIdAsync(0))
                 .ReturnsAsync((Marque?)null);

        // When : on appelle l'API GET avec un ID inexistant
        ActionResult<MarqueDTO> result = _controller.Get(0).GetAwaiter().GetResult();

        // Then : on reçoit un NotFound
        Assert.IsInstanceOfType(result.Result, typeof(NotFoundResult));
    }

    [TestMethod]
    public async Task GetAllMarquesTest_AutoMapper()
    {
        // Given : une liste de marques dans le repository
        List<Marque> MarquesList = new List<Marque>
        {
            _MarqueCommun,
            new Marque { IdMarque = 2, NomMarque = "MarqueSecondaire" }
        };

        _mockRepo.Setup(repo => repo.GetAllAsync())
                 .ReturnsAsync(MarquesList);

        // When : on appelle l'API GET pour toutes les marques
        ActionResult<IEnumerable<MarqueDTO>> result = await _controller.GetAll();

        // Then : la liste retournée contient toutes les marques
        Assert.IsNotNull(result.Value);
        List<MarqueDTO> resultList = result.Value.ToList();
        Assert.AreEqual(2, resultList.Count);
        Assert.AreEqual("MarqueDefault", resultList[0].NomMarque);
        Assert.AreEqual("MarqueSecondaire", resultList[1].NomMarque);
    }

    [TestMethod]
    public void GetMarqueByStringTestMoq()
    {
        // Given : un repository qui retourne la marque pour son nom
        _mockRepo.Setup(repo => repo.GetByStringAsync("MarqueDefault"))
                 .ReturnsAsync(_MarqueCommun);

        // When : on appelle l'API GET par nom
        ActionResult<MarqueDTO> result = _controller.GetByString("MarqueDefault").GetAwaiter().GetResult();

        // Then : on obtient la marque correspondante
        Assert.IsNotNull(result);
        Assert.IsInstanceOfType(result.Value, typeof(MarqueDTO));
        Assert.AreEqual(_MarqueCommun.NomMarque, result.Value.NomMarque);
    }

    [TestMethod]
    public void NotFoundGetMarqueByStringTestMoq()
    {
        // Given : un repository qui ne trouve rien
        _mockRepo.Setup(repo => repo.GetByStringAsync("NonExistentProduct"))
                 .ReturnsAsync((Marque?)null);

        // When : on appelle l'API GET par nom inexistant
        ActionResult<MarqueDTO> result = _controller.GetByString("NonExistentProduct").GetAwaiter().GetResult();

        // Then : on reçoit NotFound
        Assert.IsInstanceOfType(result.Result, typeof(NotFoundResult));
    }

    [TestMethod]
    public void PostMarqueTestMoq()
    {
        // Given : une nouvelle marque à créer
        Marque newMarque = new Marque
        {
            IdMarque = 3,
            NomMarque = "NouveauMarque"
        };

        _mockRepo.Setup(repo => repo.AddAsync(newMarque))
                 .Returns(Task.CompletedTask)
                 .Verifiable();

        // When : on appelle l'API POST
        ActionResult<MarqueDTO> result = _controller.Post(_mapper.Map<MarqueDTO>(newMarque)).GetAwaiter().GetResult();

        // Then : on obtient CreatedAtAction et la marque est ajoutée
        CreatedAtActionResult createdAtActionResult = result.Result as CreatedAtActionResult;
        Assert.IsNotNull(createdAtActionResult);
        Assert.AreEqual("Get", createdAtActionResult.ActionName);
        Assert.AreEqual(newMarque.IdMarque, ((Marque)createdAtActionResult.Value).IdMarque);
        _mockRepo.Verify(repo => repo.AddAsync(It.IsAny<Marque>()), Times.Once);
    }

    [TestMethod]
    public void PutMarqueTestMoq()
    {
        // Given : une marque existante et les nouvelles données
        Marque existingMarque = new Marque { IdMarque = 1, NomMarque = "MarqueDefault" };
        Marque updatedMarque = new Marque { IdMarque = 1, NomMarque = "MarqueMisAJour" };

        _mockRepo.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(existingMarque);
        _mockRepo.Setup(repo => repo.UpdateAsync(existingMarque, updatedMarque)).Returns(Task.CompletedTask).Verifiable();

        // When : on appelle l'API PUT
        ActionResult result = _controller.Put(1, _mapper.Map<MarqueDTO>(updatedMarque)).GetAwaiter().GetResult();

        // Then : on obtient NoContent et la mise à jour est effectuée
        Assert.IsInstanceOfType(result, typeof(NoContentResult));
        _mockRepo.Verify(repo => repo.UpdateAsync(It.IsAny<Marque>(), It.IsAny<Marque>()), Times.Once);
    }

    [TestMethod]
    public void DeleteMarqueTestMoq()
    {
        // Given : une marque existante à supprimer
        Marque MarqueToDelete = new Marque { IdMarque = 1, NomMarque = "MarqueDefault" };

        _mockRepo.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(MarqueToDelete);
        _mockRepo.Setup(repo => repo.DeleteAsync(MarqueToDelete)).Returns(Task.CompletedTask).Verifiable();

        // When : on appelle l'API DELETE
        IActionResult result = _controller.Delete(1).GetAwaiter().GetResult();

        // Then : suppression OK
        Assert.IsInstanceOfType(result, typeof(NoContentResult));
        _mockRepo.Verify(repo => repo.DeleteAsync(MarqueToDelete), Times.Once);
    }

    [TestMethod]
    public void NotFoundDeleteMarqueTestMoq()
    {
        // Given : ID inexistant pour suppression
        _mockRepo.Setup(repo => repo.GetByIdAsync(999)).ReturnsAsync((Marque?)null);

        // When : on appelle DELETE
        IActionResult result = _controller.Delete(999).GetAwaiter().GetResult();

        // Then : NotFound
        Assert.IsInstanceOfType(result, typeof(NotFoundResult));
    }

    [TestMethod]
    public void BadRequestPutMarqueTestMoq()
    {
        // Given : Marque avec ID différent de celui passé en paramètre
        Marque updatedMarque = new Marque { IdMarque = 2, NomMarque = "MarqueMisAJour" };

        // When : on appelle PUT
        ActionResult result = _controller.Put(1, _mapper.Map<MarqueDTO>(updatedMarque)).GetAwaiter().GetResult();

        // Then : BadRequest
        Assert.IsInstanceOfType(result, typeof(BadRequestResult));
    }

    [TestMethod]
    public void BadRequestPostMarqueTestMoq()
    {
        // Given : une marque invalide (ModelState)
        Marque newMarque = new Marque { IdMarque = 3, NomMarque = "NouveauMarque" };
        _controller.ModelState.AddModelError("Nom", "Le nom est requis");

        // When : on appelle POST
        ActionResult<MarqueDTO> result = _controller.Post(_mapper.Map<MarqueDTO>(newMarque)).GetAwaiter().GetResult();

        // Then : on obtient BadRequestObjectResult
        Assert.IsInstanceOfType(result.Result, typeof(BadRequestObjectResult));
    }

    [TestMethod]
    public void NotFoundPutMarqueTestMoq()
    {
        // Given : Marque inexistante
        Marque updatedMarque = new Marque { IdMarque = 1, NomMarque = "MarqueMisAJour" };
        _mockRepo.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync((Marque?)null);

        // When : on appelle PUT
        ActionResult result = _controller.Put(1, _mapper.Map<MarqueDTO>(updatedMarque)).GetAwaiter().GetResult();

        // Then : NotFound
        Assert.IsInstanceOfType(result, typeof(NotFoundResult));
    }
}