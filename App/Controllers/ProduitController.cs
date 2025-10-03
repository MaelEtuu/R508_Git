using App.Context;
using App.DTO;
using App.Mappers;
using App.Models;
using App.Models.Directory;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace App.Controllers;

/// <summary>
/// Contrôleur REST permettant de gérer les produits.
/// Les méthodes exposent ou consomment des DTO afin
/// d’assurer la séparation entre le modèle de domaine et la couche API.
/// </summary>
[Route("api/[controller]/[action]")]
[ApiController]
public class ProduitController : ControllerBase
{
    private readonly IDataRepository<Produit> _manager;
    private readonly IDataRepository<Marque> _marqueRepository;
    private readonly IDataRepository<TypeProduit> _typeProduitRepository;
    private readonly IMapper _mapper;

    public ProduitController(
        IDataRepository<Produit> manager,
        IDataRepository<Marque> marqueRepository,
        IDataRepository<TypeProduit> typeProduitRepository,
        IMapper mapper)
    {
        _manager = manager;
        _marqueRepository = marqueRepository;
        _typeProduitRepository = typeProduitRepository;
        _mapper = mapper;
    }

    /// <summary>
    /// Récupère un produit à partir de son identifiant.
    /// </summary>
    /// <param name="id">Identifiant unique du produit recherché.</param>
    /// <returns>
    /// <list type="bullet">
    /// <item><description><see cref="ProduitDTO"/> si le produit existe (200 OK).</description></item>
    /// <item><description><see cref="NotFoundResult"/> si aucun produit ne correspond (404).</description></item>
    /// </list>
    /// </returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<ProduitDTO>> Get(int id)
    {
        var produit = await _manager.GetByIdAsync(id);
        if (produit.Value == null) return NotFound();
        return _mapper.Map<ProduitDTO>(produit.Value);
    }

    /// <summary>
    /// Récupère la liste de tous les produits.
    /// </summary>
    /// <returns>
    /// Une collection de <see cref="ProduitDTO"/> (200 OK).
    /// </returns>
    [HttpGet]
    [ActionName("GetAll")]
    public async Task<ActionResult<IEnumerable<ProduitDTO>>> GetAll()
    {
        var entities = await _manager.GetAllAsync();
        if (entities.Value == null) return NotFound();
        return Ok(_mapper.Map<IEnumerable<ProduitDTO>>(entities.Value));
    }

    /// <summary>
    /// Crée un nouveau produit.
    /// </summary>
    /// <param name="dto">Objet <see cref="ProduitDTO"/> contenant les informations du produit à créer.</param>
    /// <returns>
    /// <list type="bullet">
    /// <item><description><see cref="CreatedAtActionResult"/> avec le produit créé (201).</description></item>
    /// <item><description><see cref="BadRequestObjectResult"/> si le modèle est invalide ou si la marque/type est introuvable (400).</description></item>
    /// </list>
    /// </returns>
    [HttpPost]
    public async Task<ActionResult<ProduitDTO>> Post([FromBody] DetailProduitDTO dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var entity = _mapper.Map<Produit>(dto);

        // Résoudre la marque
        if (!string.IsNullOrWhiteSpace(dto.NomMarque))
        {
            var marque = (await _marqueRepository.GetByStringAsync(dto.NomMarque)).Value;
            if (marque == null) return BadRequest($"Marque '{dto.NomMarque}' introuvable");
            entity.MarqueNavigation = marque;
        }

        // Résoudre le type produit
        if (!string.IsNullOrWhiteSpace(dto.NomTypeProduit))
        {
            var type = (await _typeProduitRepository.GetByStringAsync(dto.NomTypeProduit)).Value;
            if (type == null) return BadRequest($"Type '{dto.NomTypeProduit}' introuvable");
            entity.TypeProduitNavigation = type;
        }

        await _manager.AddAsync(entity);
        var resultDto = _mapper.Map<ProduitDTO>(entity);
        return CreatedAtAction(nameof(Get), new { id = entity.IdProduit }, resultDto);
    }

    /// <summary>
    /// Met à jour un produit existant.
    /// </summary>
    /// <param name="id">Identifiant unique du produit à mettre à jour.</param>
    /// <param name="dto">Objet <see cref="ProduitDTO"/> contenant les nouvelles valeurs.</param>
    /// <returns>
    /// <list type="bullet">
    /// <item><description><see cref="NoContentResult"/> si la mise à jour réussit (204).</description></item>
    /// <item><description><see cref="NotFoundResult"/> si le produit n’existe pas (404).</description></item>
    /// <item><description><see cref="BadRequestObjectResult"/> si la marque ou type fourni est introuvable (400).</description></item>
    /// </list>
    /// </returns>
    [HttpPut("{id}")]
    public async Task<ActionResult> Put(int id, [FromBody] DetailProduitDTO dto)
    {
        var entityToUpdate = await _manager.GetByIdAsync(id);
        if (entityToUpdate.Value == null) return NotFound();

        // Résoudre la marque
        if (!string.IsNullOrWhiteSpace(dto.NomMarque))
        {
            var marque = (await _marqueRepository.GetByStringAsync(dto.NomMarque)).Value;
            if (marque == null) return BadRequest($"Marque '{dto.NomMarque}' introuvable");
            entityToUpdate.Value.MarqueNavigation = marque;
        }

        // Résoudre le type produit
        if (!string.IsNullOrWhiteSpace(dto.NomTypeProduit))
        {
            var type = (await _typeProduitRepository.GetByStringAsync(dto.NomTypeProduit)).Value;
            if (type == null) return BadRequest($"Type '{dto.NomTypeProduit}' introuvable");
            entityToUpdate.Value.TypeProduitNavigation = type;
        }

        // Mapper le reste des champs
        _mapper.Map(dto, entityToUpdate.Value);
        await _manager.UpdateAsync(entityToUpdate.Value, entityToUpdate.Value);

        return NoContent();
    }

    /// <summary>
    /// Supprime un produit existant.
    /// </summary>
    /// <param name="id">Identifiant unique du produit à supprimer.</param>
    /// <returns>
    /// <list type="bullet">
    /// <item><description><see cref="NoContentResult"/> si la suppression réussit (204).</description></item>
    /// <item><description><see cref="NotFoundResult"/> si le produit n’existe pas (404).</description></item>
    /// </list>
    /// </returns>
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var entity = await _manager.GetByIdAsync(id);
        if (entity.Value == null) return NotFound();
        await _manager.DeleteAsync(entity.Value);
        return NoContent();
    }

    /// <summary>
    /// Récupère les détails complets d’un produit.
    /// </summary>
    /// <param name="id">Identifiant du produit recherché.</param>
    /// <returns>
    /// <list type="bullet">
    /// <item><description><see cref="DetailProduitDTO"/> si le produit existe (200 OK).</description></item>
    /// <item><description><see cref="NotFoundResult"/> si le produit n’existe pas (404).</description></item>
    /// </list>
    /// </returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<DetailProduitDTO>> GetDetailProduit(int id)
    {
        var entity = await _manager.GetByIdAsync(id);
        if (entity.Value == null) return NotFound();
        return _mapper.Map<DetailProduitDTO>(entity.Value);
    }

    /// <summary>
    /// Récupère la liste des produits filtrés par marque, type et/ou recherche texte.
    /// </summary>
    /// <param name="nomMarque">Nom de la marque à filtrer (optionnel).</param>
    /// <param name="nomTypeProduit">Nom du type de produit à filtrer (optionnel).</param>
    /// <param name="search">Texte à rechercher dans le nom ou la description (optionnel).</param>
    /// <returns>
    /// Une collection de <see cref="ProduitDTO"/> correspondant aux critères de filtrage (200 OK).
    /// </returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<DetailProduitDTO>>> GetFiltered(
        [FromQuery] string? nomMarque,
        [FromQuery] string? nomTypeProduit,
        [FromQuery] string? search)
    {
        var list = await _manager.GetFilteredAsync(nomMarque, nomTypeProduit, search);
        return Ok(_mapper.Map<IEnumerable<DetailProduitDTO>>(list.Value));
    }
}