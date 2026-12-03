using RepairIT.Shared.Dtos;

namespace RepairIT.CustomerService.Services;

public interface IClientService
{
    Task<List<ClientDto>> ListerAsync();

    Task<ClientDto?> TrouverParIdAsync(int id);

    Task<ClientDto> AjouterAsync(CreerClientDto dto);

    Task<ClientDto?> ModifierAsync(int id, ModifierClientDto dto);
}