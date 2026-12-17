using Microsoft.AspNetCore.Mvc;
using RepairIT.SalesService.Services;
using RepairIT.Shared.Dtos;

namespace RepairIT.SalesService.Controllers;

[ApiController]
[Route("api/ventes")]
public class VentesController : ControllerBase
{
    private readonly IVenteService _service;

    public VentesController(IVenteService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<VenteDto>>> Lister()
    {
        return Ok(await _service.ListerAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<VenteDto>> TrouverParId(int id)
    {
        var vente = await _service.TrouverParIdAsync(id);

        if (vente == null)
            return NotFound();

        return Ok(vente);
    }

    [HttpPost]
    public async Task<ActionResult<VenteDto>> Ajouter(CreerVenteDto dto)
    {
        var vente = await _service.AjouterAsync(dto);

        return CreatedAtAction(
            nameof(TrouverParId),
            new { id = vente.Id },
            vente);
    }
}
