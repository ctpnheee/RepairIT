using Microsoft.EntityFrameworkCore;
using RepairIT.AuthentificationService.Data;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Models;

namespace RepairIT.AuthentificationService.Services;

// Toute la logique des utilisateurs est ici.
public class UtilisateurService : IUtilisateurService
{
    private readonly UsersDbContext _context;
    private readonly ILogger<UtilisateurService> _logger;

    public UtilisateurService(
        UsersDbContext context,
        ILogger<UtilisateurService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<UtilisateurDto>> ListerAsync()
    {
        var utilisateurs = await _context.Utilisateurs
            .OrderBy(u => u.Nom)
            .ThenBy(u => u.Prenom)
            .ToListAsync();

        return utilisateurs
            .Select(VersDto)
            .ToList();
    }

    public async Task<UtilisateurDto?> TrouverParIdAsync(int id)
    {
        var utilisateur =
            await _context.Utilisateurs.FindAsync(id);

        return utilisateur == null
            ? null
            : VersDto(utilisateur);
    }

    public async Task<UtilisateurDto> AjouterAsync(
        CreerUtilisateurDto dto)
    {
        var utilisateur = new Utilisateur
        {
            Nom = dto.Nom,
            Prenom = dto.Prenom,
            Email = dto.Email,
            Role = dto.Role
        };

        _context.Utilisateurs.Add(utilisateur);
        await _context.SaveChangesAsync();

        _logger.LogInformation(
            $"Utilisateur ajouté : {utilisateur.Prenom} " +
            $"{utilisateur.Nom} (id {utilisateur.Id})");

        return VersDto(utilisateur);
    }

    private static UtilisateurDto VersDto(Utilisateur utilisateur)
    {
        return new UtilisateurDto(
            utilisateur.Id,
            utilisateur.UserKeycloak,
            utilisateur.Nom,
            utilisateur.Prenom,
            utilisateur.Email,
            utilisateur.Role,
            utilisateur.EstActif,
            utilisateur.DateCreation);
    }
}