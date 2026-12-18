using Microsoft.AspNetCore.Mvc;
using RepairIT.SalesService.Services;
using RepairIT.Shared.Dtos;
using System.Globalization;
using System.Text;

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

    [HttpGet("chiffre-affaires")]
public async Task<ActionResult<ChiffreAffairesDto>> ChiffreAffaires()
{
    return Ok(await _service.CalculerChiffreAffairesAsync());
}

[HttpGet("chiffre-affaires/export")]
public async Task<IActionResult> ExporterChiffreAffaires()
{
    var chiffres = await _service.CalculerChiffreAffairesAsync();

    var csv = new StringBuilder(
        "Annee;Mois;NombreVentes;Total\r\n");

    foreach (var mois in chiffres.ParMois)
    {
        AjouterLigneCsv(
            csv,
            mois.Annee.ToString(CultureInfo.InvariantCulture),
            mois.Mois.ToString(CultureInfo.InvariantCulture),
            mois.NombreVentes.ToString(CultureInfo.InvariantCulture),
            FormaterMontant(mois.Total));
    }

    AjouterLigneCsv(
        csv,
        "TOTAL",
        "",
        chiffres.ParMois.Sum(m => m.NombreVentes)
            .ToString(CultureInfo.InvariantCulture),
        FormaterMontant(chiffres.Total));

    return CreerFichierCsv(csv, "chiffre-affaires.csv");
}

[HttpGet("top-produits")]
public async Task<ActionResult<List<TopProduitDto>>> TopProduits(
    [FromQuery] int nombre = 5)
{
    if (nombre < 1)
        return BadRequest(new
        {
            message = "Le nombre de produits doit être supérieur à 0."
        });

    return Ok(await _service.ObtenirTopProduitsAsync(nombre));
}

[HttpGet("top-produits/export")]
public async Task<IActionResult> ExporterTopProduits(
    [FromQuery] int nombre = 5)
{
    if (nombre < 1)
        return BadRequest(new
        {
            message = "Le nombre de produits doit être supérieur à 0."
        });

    var produits = await _service.ObtenirTopProduitsAsync(nombre);

    var csv = new StringBuilder(
        "OrdinateurId;NombreVentes;Total\r\n");

    foreach (var produit in produits)
    {
        AjouterLigneCsv(
            csv,
            produit.OrdinateurId.ToString(CultureInfo.InvariantCulture),
            produit.NombreVentes.ToString(CultureInfo.InvariantCulture),
            FormaterMontant(produit.Total));
    }

    return CreerFichierCsv(csv, "top-produits.csv");
}

[HttpGet("statistiques")]
public async Task<ActionResult<StatistiquesVentesDto>> Statistiques()
{
    return Ok(await _service.ObtenirStatistiquesAsync());
}

private static string FormaterMontant(decimal montant) =>
    montant.ToString(CultureInfo.GetCultureInfo("fr-FR"));

private static void AjouterLigneCsv(
    StringBuilder csv,
    params string[] champs)
{
    csv.Append(string.Join(";", champs));
    csv.Append("\r\n");
}

private FileContentResult CreerFichierCsv(
    StringBuilder csv,
    string nomFichier)
{
    var encodage = new UTF8Encoding(
        encoderShouldEmitUTF8Identifier: true);

    var contenu = encodage.GetPreamble()
        .Concat(encodage.GetBytes(csv.ToString()))
        .ToArray();

    return File(
        contenu,
        "text/csv; charset=utf-8",
        nomFichier);
}
}
