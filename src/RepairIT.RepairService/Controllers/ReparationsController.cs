using Microsoft.AspNetCore.Mvc;
using RepairIT.RepairService.Exceptions;
using RepairIT.RepairService.Services;
using RepairIT.Shared.Dtos;

namespace RepairIT.RepairService.Controllers;

[ApiController]
[Route("api/reparations")]
public class ReparationsController : ControllerBase
{
    private readonly IReparationService _service;

    public ReparationsController(IReparationService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<ReparationDto>>> Lister()
    {
        return Ok(await _service.ListerAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ReparationDto>> TrouverParId(int id)
    {
        var reparation = await _service.TrouverParIdAsync(id);

        if (reparation == null)
            return NotFound();

        return Ok(reparation);
    }

    [HttpPost]
    public async Task<ActionResult<ReparationDto>> Ajouter(
        CreerReparationDto dto)
    {
        var reparation = await _service.AjouterAsync(dto);

        return CreatedAtAction(
            nameof(TrouverParId),
            new { id = reparation.Id },
            reparation);
    }

    [HttpPut("{id:int}/statut")]
    public async Task<ActionResult<ReparationDto>> ChangerStatut(
        int id,
        ChangerStatutDto dto)
    {
        var reparation = await _service.ChangerStatutAsync(id, dto);

        if (reparation == null)
            return NotFound();

        return Ok(reparation);
    }

    [HttpPut("{id:int}/cloturer")]
    public async Task<ActionResult<ReparationDto>> Cloturer(
        int id,
        CloturerReparationDto dto)
    {
        try
        {
            var reparation = await _service.CloturerAsync(id, dto);

            if (reparation == null)
                return NotFound();

            return Ok(reparation);
        }
        catch (ReparationDejaClotureeException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}