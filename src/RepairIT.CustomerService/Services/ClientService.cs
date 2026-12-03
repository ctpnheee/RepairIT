using Microsoft.EntityFrameworkCore;
using RepairIT.CustomerService.Data;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Models;

namespace RepairIT.CustomerService.Services;

public class ClientService : IClientService
{
    private readonly CustomerDbContext _context;
    private readonly ILogger<ClientService> _logger;

    public ClientService(
        CustomerDbContext context,
        ILogger<ClientService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<ClientDto>> ListerAsync()
    {
        var clients = await _context.Clients
            .AsNoTracking()
            .OrderBy(c => c.Nom)
            .ThenBy(c => c.Prenom)
            .ThenBy(c => c.Id)
            .ToListAsync();

        return clients.Select(VersDto).ToList();
    }

    public async Task<ClientDto?> TrouverParIdAsync(int id)
    {
        var client = await _context.Clients
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        return client == null ? null : VersDto(client);
    }

    public async Task<ClientDto> AjouterAsync(CreerClientDto dto)
    {
        var client = new Client();

        CopierDonnees(dto, client);

        _context.Clients.Add(client);
        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Client ajouté : {ClientId}",
            client.Id);

        return VersDto(client);
    }

    public async Task<ClientDto?> ModifierAsync(
        int id,
        ModifierClientDto dto)
    {
        var client = await _context.Clients.FindAsync(id);

        if (client == null)
        {
            _logger.LogWarning(
                "Client {ClientId} introuvable pour modification",
                id);

            return null;
        }

        CopierDonnees(dto, client);

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Client modifié : {ClientId}",
            id);

        return VersDto(client);
    }

    private static void CopierDonnees(
        CreerClientDto dto,
        Client client)
    {
        client.Nom = dto.Nom;
        client.Prenom = dto.Prenom;
        client.Telephone = dto.Telephone;
        client.Email = dto.Email;
        client.AdressePostale = dto.AdressePostale;
    }

    private static ClientDto VersDto(Client c) =>
        new(
            c.Id,
            c.Nom,
            c.Prenom,
            c.Telephone,
            c.Email,
            c.AdressePostale,
            c.DateCreation);
}