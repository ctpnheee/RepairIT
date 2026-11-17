using Microsoft.AspNetCore.Mvc;
using RepairIT.CatalogService.Services;
using RepairIT.Shared.Dtos;

namespace RepairIT.CatalogService.Controllers;

// Toutes les routes du catalogue commencent par /api/ordinateurs
[ApiController]
[Route("api/[controller]")]
public class OrdinateursController : ControllerBase
{
    private readonly IOrdinateurService _service;

    public OrdinateursController(IOrdinateurService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<OrdinateurDto>>> Lister()
    {
        return Ok(await _service.ListerAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<OrdinateurDto>> TrouverParId(int id)
    {
        var ordinateur = await _service.TrouverParIdAsync(id);
        if (ordinateur == null)
        {
            return NotFound();
        }

        return Ok(ordinateur);
    }

    [HttpPost]
    public async Task<ActionResult<OrdinateurDto>> Ajouter(CreerOrdinateurDto dto)
    {
        var ordinateur = await _service.AjouterAsync(dto);
        return CreatedAtAction(nameof(TrouverParId), new { id = ordinateur.Id }, ordinateur);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<OrdinateurDto>> Modifier(int id, ModifierOrdinateurDto dto)
    {
        var ordinateur = await _service.ModifierAsync(id, dto);
        if (ordinateur == null)
        {
            return NotFound();
        }

        return Ok(ordinateur);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Supprimer(int id)
    {
        var supprime = await _service.SupprimerAsync(id);
        if (!supprime)
        {
            return NotFound();
        }

        return NoContent();
    }
}
