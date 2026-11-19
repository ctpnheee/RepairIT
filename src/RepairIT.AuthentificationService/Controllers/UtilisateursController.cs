using Microsoft.AspNetCore.Mvc;
using RepairIT.AuthentificationService.Services;
using RepairIT.Shared.Dtos;

namespace RepairIT.AuthentificationService.Controllers;

// Toutes les routes commencent par /api/utilisateurs
[ApiController]
[Route("api/[controller]")]
public class UtilisateursController : ControllerBase
{
    private readonly IUtilisateurService _service;

    public UtilisateursController(IUtilisateurService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<UtilisateurDto>>> Lister()
    {
        return Ok(await _service.ListerAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UtilisateurDto>> TrouverParId(int id)
    {
        var utilisateur =
            await _service.TrouverParIdAsync(id);

        if (utilisateur == null)
        {
            return NotFound();
        }

        return Ok(utilisateur);
    }

    [HttpPost]
    public async Task<ActionResult<UtilisateurDto>> Ajouter(
        CreerUtilisateurDto dto)
    {
        var utilisateur =
            await _service.AjouterAsync(dto);

        return CreatedAtAction(
            nameof(TrouverParId),
            new { id = utilisateur.Id },
            utilisateur);
    }
}