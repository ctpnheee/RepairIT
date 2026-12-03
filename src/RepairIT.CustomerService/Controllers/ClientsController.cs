using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using RepairIT.CustomerService.Services;
using RepairIT.Shared.Dtos;

namespace RepairIT.CustomerService.Controllers;

[ApiController]
[Route("api/clients")]
public class ClientsController : ControllerBase
{
    private readonly IClientService _service;

    public ClientsController(IClientService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<ClientDto>>> Lister()
    {
        return Ok(await _service.ListerAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClientDto>> TrouverParId(int id)
    {
        var client = await _service.TrouverParIdAsync(id);

        if (client == null)
            return NotFound();

        return Ok(client);
    }

    [HttpPost]
    public async Task<ActionResult<ClientDto>> Ajouter(
        CreerClientDto dto)
    {
        var client = await _service.AjouterAsync(dto);

        return CreatedAtAction(
            nameof(TrouverParId),
            new { id = client.Id },
            client);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ClientDto>> Modifier(
        int id,
        ModifierClientDto dto)
    {
        var client = await _service.ModifierAsync(id, dto);

        if (client == null)
            return NotFound();

        return Ok(client);
    }

    [HttpGet("export")]
    public async Task<IActionResult> Exporter()
    {
        var clients = await _service.ListerAsync();

        var csv = new StringBuilder();

        csv.Append(
            "Id;Nom;Prenom;Telephone;Email;AdressePostale;DateCreation\r\n");

        foreach (var client in clients)
        {
            string?[] champs =
            [
                client.Id.ToString(CultureInfo.InvariantCulture),
                client.Nom,
                client.Prenom,
                client.Telephone,
                client.Email,
                client.AdressePostale,
                client.DateCreation.ToString(
                    "O",
                    CultureInfo.InvariantCulture)
            ];

            csv.Append(
                string.Join(";", champs.Select(EchapperChampCsv)));

            csv.Append("\r\n");
        }

        var encodage = new UTF8Encoding(
            encoderShouldEmitUTF8Identifier: true);

        var contenu = encodage.GetPreamble()
            .Concat(encodage.GetBytes(csv.ToString()))
            .ToArray();

        return File(
            contenu,
            "text/csv; charset=utf-8",
            "clients.csv");
    }

    private static string EchapperChampCsv(string? valeur)
    {
        // Une seule ligne physique par client.
        var texte = (valeur ?? "")
            .Replace("\r\n", " ")
            .Replace("\r", " ")
            .Replace("\n", " ");

        // Doubler les guillemets internes et entourer le champ.
        return "\"" + texte.Replace("\"", "\"\"") + "\"";
    }
}