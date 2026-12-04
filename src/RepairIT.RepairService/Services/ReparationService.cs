using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using RepairIT.RepairService.Data;
using RepairIT.RepairService.Exceptions;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Enums;
using RepairIT.Shared.Models;

namespace RepairIT.RepairService.Services;

public class ReparationService : IReparationService
{
    private readonly RepairDbContext _context;
    private readonly ILogger<ReparationService> _logger;

    public ReparationService(
        RepairDbContext context,
        ILogger<ReparationService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<ReparationDto>> ListerAsync()
    {
        var reparations = await _context.Reparations
            .AsNoTracking()
            .OrderByDescending(r => r.DateDepot)
            .ThenByDescending(r => r.Id)
            .ToListAsync();

        return reparations.Select(VersDto).ToList();
    }

    public async Task<ReparationDto?> TrouverParIdAsync(int id)
    {
        var reparation = await _context.Reparations
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id);

        return reparation == null ? null : VersDto(reparation);
    }

    public async Task<ReparationDto> AjouterAsync(CreerReparationDto dto)
    {
        Valider(dto);

        var reparation = new Reparation
        {
            TypeReparation = dto.TypeReparation!.Value,
            Description = dto.Description,
            DateDepot = DateTime.UtcNow,
            DateCloture = null,
            Statut = StatutReparation.EnAttente,
            Montant = 0m,
            ClientId = dto.ClientId,
            OrdinateurId = dto.OrdinateurId,
            UtilisateurId = dto.UtilisateurId
        };

        _context.Reparations.Add(reparation);
        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Réparation ajoutée : {ReparationId}",
            reparation.Id);

        return VersDto(reparation);
    }

    public async Task<ReparationDto?> ChangerStatutAsync(
        int id,
        ChangerStatutDto dto)
    {
        Valider(dto);

        var reparation = await _context.Reparations.FindAsync(id);

        if (reparation == null)
            return null;

        reparation.Statut = dto.Statut!.Value;

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Statut de la réparation {ReparationId} : {Statut}",
            id,
            reparation.Statut);

        return VersDto(reparation);
    }

    public async Task<ReparationDto?> CloturerAsync(
        int id,
        CloturerReparationDto dto)
    {
        Valider(dto);

        var reparation = await _context.Reparations.FindAsync(id);

        if (reparation == null)
            return null;

        if (reparation.DateCloture.HasValue)
        {
            _logger.LogWarning(
                "Réparation {ReparationId} déjà clôturée",
                id);

            throw new ReparationDejaClotureeException(id);
        }

        reparation.Montant = dto.Montant;
        reparation.Statut = StatutReparation.Termine;
        reparation.DateCloture = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Réparation {ReparationId} clôturée pour {Montant}",
            id,
            reparation.Montant);

        return VersDto(reparation);
    }

    private static void Valider(object dto) =>
        Validator.ValidateObject(
            dto,
            new ValidationContext(dto),
            validateAllProperties: true);

    private static ReparationDto VersDto(Reparation r) =>
        new(
            r.Id,
            r.TypeReparation,
            r.Description,
            r.DateDepot,
            r.DateCloture,
            r.Statut,
            r.Montant,
            r.ClientId,
            r.OrdinateurId,
            r.UtilisateurId);
}