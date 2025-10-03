using App.DTO;
using App.Mappers;
using App.Models;
using App.Models.Directory;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace App.Controllers;

/// <summary>
/// Contrôleur REST permettant de gérer les types de produits.
/// Les méthodes exposent ou consomment des DTO afin d’assurer
/// la séparation entre le modèle de domaine et la couche API.
/// </summary>
[Route("api/[controller]/[action]")]
[ApiController]
public class TypeProduitController(IDataRepository<TypeProduit> _manager, IMapper _typeMapper) : ControllerBase
{
    /// <summary>
    /// Récupère un type de produit à partir de son identifiant.
    /// </summary>
    /// <param name="id">Identifiant unique du type de produit recherché.</param>
    /// <returns>
    /// <list type="bullet">
    /// <item><description><see cref="TypeProduitDTO"/> si le type existe (200 OK).</description></item>
    /// <item><description><see cref="NotFoundResult"/> si aucun type ne correspond (404).</description></item>
    /// </list>
    /// </returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<TypeProduitDTO>> Get(int id)
    {
        var result = await _manager.GetByIdAsync(id);

        if (result.Value is null)
            return NotFound();

        return _typeMapper.Map<TypeProduitDTO>(result.Value);
    }

    /// <summary>
    /// Récupère un type de produit à partir de son nom exact (insensible à la casse).
    /// </summary>
    /// <param name="str">Nom du type de produit recherché.</param>
    /// <returns>
    /// <list type="bullet">
    /// <item><description><see cref="TypeProduitDTO"/> si le type existe (200 OK).</description></item>
    /// <item><description><see cref="NotFoundResult"/> si aucun type ne correspond (404).</description></item>
    /// </list>
    /// </returns>
    [HttpGet("{str}")]
    public async Task<ActionResult<TypeProduitDTO>> GetByString(string str)
    {
        var result = await _manager.GetByStringAsync(str);

        if (result.Value is null)
        {
            return NotFound();
        }

        return _typeMapper.Map<TypeProduitDTO>(result.Value);
    }

    /// <summary>
    /// Récupère la liste de tous les types de produits.
    /// </summary>
    /// <returns>
    /// Une collection de <see cref="TypeProduitDTO"/> (200 OK).
    /// </returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TypeProduitDTO>>> GetAll()
    {
        var list = await _manager.GetAllAsync();
        return new ActionResult<IEnumerable<TypeProduitDTO>>(_typeMapper.Map<IEnumerable<TypeProduitDTO>>(list.Value));
    }

    /// <summary>
    /// Crée un nouveau type de produit.
    /// </summary>
    /// <param name="dto">Objet <see cref="TypeProduitDTO"/> contenant les informations du type à créer.</param>
    /// <returns>
    /// <list type="bullet">
    /// <item><description><see cref="CreatedAtActionResult"/> avec le type créé (201).</description></item>
    /// <item><description><see cref="BadRequestObjectResult"/> si le modèle est invalide (400).</description></item>
    /// </list>
    /// </returns>
    [HttpPost]
    public async Task<ActionResult<TypeProduitDTO>> Post([FromBody] TypeProduitDTO dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var entity = _typeMapper.Map<TypeProduit>(dto);
        await _manager.AddAsync(entity);

        var createdDto = _typeMapper.Map<TypeProduitDTO>(entity);
        return CreatedAtAction(nameof(Get), new { id = entity.IdTypeProduit }, createdDto);
    }

    /// <summary>
    /// Met à jour un type de produit existant.
    /// </summary>
    /// <param name="id">Identifiant unique du type de produit à mettre à jour.</param>
    /// <param name="dto">Objet <see cref="TypeProduitDTO"/> contenant les nouvelles valeurs.</param>
    /// <returns>
    /// <list type="bullet">
    /// <item><description><see cref="NoContentResult"/> si la mise à jour réussit (204).</description></item>
    /// <item><description><see cref="BadRequestResult"/> si l’ID fourni ne correspond pas à celui du DTO (400).</description></item>
    /// <item><description><see cref="NotFoundResult"/> si aucun type ne correspond (404).</description></item>
    /// </list>
    /// </returns>
    [HttpPut("{id}")]
    public async Task<ActionResult> Put(int id, [FromBody] TypeProduitDTO dto)
    {
        if (id != dto.IdTypeProduit)
            return BadRequest();

        var toUpdate = await _manager.GetByIdAsync(id);

        if (toUpdate.Value == null)
            return NotFound();

        var updatedEntity = _typeMapper.Map<TypeProduit>(dto);
        await _manager.UpdateAsync(toUpdate.Value, updatedEntity);

        return NoContent();
    }

    /// <summary>
    /// Supprime un type de produit existant.
    /// </summary>
    /// <param name="id">Identifiant unique du type de produit à supprimer.</param>
    /// <returns>
    /// <list type="bullet">
    /// <item><description><see cref="NoContentResult"/> si la suppression réussit (204).</description></item>
    /// <item><description><see cref="NotFoundResult"/> si aucun type ne correspond (404).</description></item>
    /// </list>
    /// </returns>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _manager.GetByIdAsync(id);

        if (entity.Value == null)
            return NotFound();

        await _manager.DeleteAsync(entity.Value);
        return NoContent();
    }
}