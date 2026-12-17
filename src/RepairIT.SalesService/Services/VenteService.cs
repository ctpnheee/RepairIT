using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using RepairIT.SalesService.Data;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Models;

namespace RepairIT.SalesService.Services;

public class VenteService : IVenteService
{
    private readonly SalesDbContext _context;
    private readonly ILogger<VenteService> _logger;

    public VenteService(
        SalesDbContext context,
        ILogger<VenteService> logger)
    {
        _context = context;
        _logger = logger;
    }

    // Historique : la vente la plus récente en premier
    public async Task<List<VenteDto>> ListerAsync()
    {
        var ventes = await _context.Ventes
            .AsNoTracking()
            .OrderByDescending(v => v.DateVente)
            .ThenByDescending(v => v.Id)
            .ToListAsync();

        return ventes.Select(VersDto).ToList();
    }

    public async Task<VenteDto?> TrouverParIdAsync(int id)
    {
        var vente = await _context.Ventes
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.Id == id);

        return vente == null ? null : VersDto(vente);
    }

    public async Task<VenteDto> AjouterAsync(CreerVenteDto dto)
    {
        Valider(dto);

        // Pour l'instant on ne touche pas au stock du catalogue (les services seront reliés en V4)
        var vente = new Vente
        {
            DateVente = DateTime.UtcNow,
            Montant = dto.Montant,
            ClientId = dto.ClientId,
            UtilisateurId = dto.UtilisateurId,
            OrdinateurId = dto.OrdinateurId
        };

        _context.Ventes.Add(vente);
        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Vente enregistrée : {VenteId} pour {Montant}",
            vente.Id,
            vente.Montant);

        return VersDto(vente);
    }

    private static void Valider(object dto) =>
        Validator.ValidateObject(
            dto,
            new ValidationContext(dto),
            validateAllProperties: true);

    private static VenteDto VersDto(Vente v) =>
        new(
            v.Id,
            v.DateVente,
            v.Montant,
            v.ClientId,
            v.UtilisateurId,
            v.OrdinateurId);
}
