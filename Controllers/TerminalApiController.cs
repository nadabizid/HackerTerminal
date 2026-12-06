using HackerTerminal.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace HackerTerminal.Controllers;

/// <summary>Corps de la requête envoyée par terminal.js : { "commande": "ls" }</summary>
public class TerminalRequete
{
    public string Commande { get; set; } = "";
}

/// <summary>
/// API appelée par le terminal (JavaScript) à chaque commande.
/// POST /api/terminal  →  renvoie un TerminalReponse en JSON.
/// </summary>
[ApiController]
[Route("api/terminal")]
public class TerminalApiController : ControllerBase
{
    private readonly ITerminalService _terminal;
    private readonly IProgressionService _progression;

    public TerminalApiController(ITerminalService terminal, IProgressionService progression)
    {
        _terminal = terminal;
        _progression = progression;
    }

    [HttpPost]
    public ActionResult<TerminalReponse> Post([FromBody] TerminalRequete requete)
    {
        var joueurId = HttpContext.Session.GetInt32(SessionKeys.JoueurId);
        var missionId = HttpContext.Session.GetInt32(SessionKeys.MissionId);
        var dossierId = HttpContext.Session.GetInt32(SessionKeys.DossierCourantId) ?? 0;

        // Pas de joueur ou pas de mission en cours : le JavaScript redirige vers la connexion
        if (joueurId == null || missionId == null)
            return Unauthorized();

        var commande = (requete?.Commande ?? "").Trim();

        // Le moteur (partie d'Eya) exécute la commande
        var reponse = _terminal.Executer(commande, missionId.Value, dossierId);

        // On mémorise le dossier courant pour la commande suivante
        HttpContext.Session.SetInt32(SessionKeys.DossierCourantId, reponse.DossierCourantId);

        // On enregistre la progression (partie de Samar)
        if (!string.IsNullOrWhiteSpace(commande))
            _progression.EnregistrerCommande(joueurId.Value, missionId.Value, commande);

        if (reponse.IndiceUtilise)
            _progression.EnregistrerIndice(joueurId.Value, missionId.Value);

        if (reponse.MissionReussie)
            _progression.ValiderMission(joueurId.Value, missionId.Value);

        return Ok(reponse);
    }
}
