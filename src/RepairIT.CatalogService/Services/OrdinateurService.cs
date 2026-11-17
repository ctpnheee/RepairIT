using Microsoft.EntityFrameworkCore;
using RepairIT.CatalogService.Data;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Models;

namespace RepairIT.CatalogService.Services;

// Toute la logique du catalogue est ici : le contrôleur ne fait qu'appeler ces méthodes.
public class OrdinateurService : IOrdinateurService
{
    private readonly CatalogDbContext _context;
    private readonly ILogger<OrdinateurService> _logger;

    public OrdinateurService(CatalogDbContext context, ILogger<OrdinateurService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<OrdinateurDto>> ListerAsync()
    {
        var ordinateurs = await _context.Ordinateurs.OrderBy(o => o.Nom).ToListAsync();
        return ordinateurs.Select(VersDto).ToList();
    }

    public async Task<OrdinateurDto?> TrouverParIdAsync(int id)
    {
        var ordinateur = await _context.Ordinateurs.FindAsync(id);
        return ordinateur == null ? null : VersDto(ordinateur);
    }

    public async Task<OrdinateurDto> AjouterAsync(CreerOrdinateurDto dto)
    {
        var ordinateur = new Ordinateur();
        CopierDonnees(dto, ordinateur);

        _context.Ordinateurs.Add(ordinateur);
        await _context.SaveChangesAsync();

        _logger.LogInformation($"Ordinateur ajouté : {ordinateur.Nom} (id {ordinateur.Id})");
        return VersDto(ordinateur);
    }

    public async Task<OrdinateurDto?> ModifierAsync(int id, ModifierOrdinateurDto dto)
    {
        var ordinateur = await _context.Ordinateurs.FindAsync(id);
        if (ordinateur == null)
        {
            _logger.LogWarning($"Modification impossible : ordinateur {id} introuvable");
            return null;
        }

        CopierDonnees(dto, ordinateur);
        await _context.SaveChangesAsync();

        _logger.LogInformation($"Ordinateur modifié : {ordinateur.Nom} (id {id})");
        return VersDto(ordinateur);
    }

    public async Task<bool> SupprimerAsync(int id)
    {
        var ordinateur = await _context.Ordinateurs.FindAsync(id);
        if (ordinateur == null)
        {
            _logger.LogWarning($"Suppression impossible : ordinateur {id} introuvable");
            return false;
        }

        _context.Ordinateurs.Remove(ordinateur);
        await _context.SaveChangesAsync();

        _logger.LogInformation($"Ordinateur supprimé : {ordinateur.Nom} (id {id})");
        return true;
    }

    private static void CopierDonnees(CreerOrdinateurDto dto, Ordinateur ordinateur)
    {
        ordinateur.Nom = dto.Nom;
        ordinateur.Marque = dto.Marque;
        ordinateur.Modele = dto.Modele;
        ordinateur.NumeroSerie = dto.NumeroSerie;
        ordinateur.Processeur = dto.Processeur;
        ordinateur.Ram = dto.Ram;
        ordinateur.StockageGo = dto.StockageGo;
        ordinateur.TypeStockage = dto.TypeStockage;
        ordinateur.Prix = dto.Prix;
        ordinateur.QuantiteEnStock = dto.QuantiteEnStock;
        ordinateur.Etat = dto.Etat;
    }

    private static OrdinateurDto VersDto(Ordinateur o)
    {
        return new OrdinateurDto(o.Id, o.Nom, o.Marque, o.Modele, o.NumeroSerie, o.Processeur,
            o.Ram, o.StockageGo, o.TypeStockage, o.Prix, o.QuantiteEnStock, o.Etat, o.DateAjout);
    }
}
