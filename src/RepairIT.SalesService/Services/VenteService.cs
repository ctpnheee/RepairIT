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
    private readonly TimeProvider _timeProvider;

    public VenteService(
        SalesDbContext context,
        ILogger<VenteService> logger,
        TimeProvider? timeProvider = null)
    {
        _context = context;
        _logger = logger;
        _timeProvider = timeProvider ?? TimeProvider.System;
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
            DateVente = _timeProvider.GetUtcNow().UtcDateTime,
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

    public async Task<ChiffreAffairesDto> CalculerChiffreAffairesAsync()
{
    var mois = await _context.Ventes
        .AsNoTracking()
        .GroupBy(v => new
        {
            Annee = v.DateVente.Year,
            Mois = v.DateVente.Month
        })
        .Select(g => new
        {
            g.Key.Annee,
            g.Key.Mois,
            NombreVentes = g.Count(),
            Total = g.Sum(v => v.Montant)
        })
        .OrderBy(m => m.Annee)
        .ThenBy(m => m.Mois)
        .ToListAsync();

    var parMois = mois.Select(m => new ChiffreAffairesMoisDto(
        m.Annee,
        m.Mois,
        m.NombreVentes,
        m.Total)).ToList();

    return new ChiffreAffairesDto(
        parMois.Sum(m => m.Total),
        parMois);
}

public async Task<List<TopProduitDto>> ObtenirTopProduitsAsync(
    int nombre = 5)
{
    if (nombre < 1)
        throw new ArgumentOutOfRangeException(
            nameof(nombre),
            nombre,
            "Le nombre de produits doit être strictement supérieur à 0.");

    var produits = await _context.Ventes
        .AsNoTracking()
        .GroupBy(v => v.OrdinateurId)
        .Select(g => new
        {
            OrdinateurId = g.Key,
            NombreVentes = g.Count(),
            Total = g.Sum(v => v.Montant)
        })
        .OrderByDescending(p => p.NombreVentes)
        .ThenByDescending(p => p.Total)
        .ThenBy(p => p.OrdinateurId)
        .Take(nombre)
        .ToListAsync();

    return produits.Select(p => new TopProduitDto(
        p.OrdinateurId,
        p.NombreVentes,
        p.Total)).ToList();
}

public async Task<StatistiquesVentesDto> ObtenirStatistiquesAsync()
{
    var maintenant = _timeProvider.GetUtcNow().UtcDateTime;

    var chiffreAffaires = await CalculerChiffreAffairesAsync();

    var nombreVentes = chiffreAffaires.ParMois
        .Sum(m => m.NombreVentes);

    var moisCourant = chiffreAffaires.ParMois
        .FirstOrDefault(m =>
            m.Annee == maintenant.Year &&
            m.Mois == maintenant.Month);

    return new StatistiquesVentesDto(
        nombreVentes,
        chiffreAffaires.Total,
        nombreVentes == 0
            ? 0m
            : chiffreAffaires.Total / nombreVentes,
        moisCourant?.NombreVentes ?? 0,
        moisCourant?.Total ?? 0m);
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
