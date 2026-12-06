using HackerTerminal.Contracts;
using HackerTerminal.Models;
using HackerTerminal.Pedagogie;
using HackerTerminal.Services;
using Microsoft.AspNetCore.Mvc;

namespace HackerTerminal.Controllers;

/// <summary>Corps de la requête envoyée par terminal.js : { "commande": "ls" }</summary>
public class TerminalRequete
{
    public string Commande { get; set; } = "";
}

/// <summary>Réponse de l'autocomplétion (touche Tab).</summary>
public class CompletionReponse
{
    public string Ligne { get; set; } = "";
    public List<string> Options { get; set; } = new();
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
    private readonly INoeudRepository _repo;

    public TerminalApiController(ITerminalService terminal, IProgressionService progression, INoeudRepository repo)
    {
        _terminal = terminal;
        _progression = progression;
        _repo = repo;
    }

    private static readonly string[] NomsCommandes =
        { "cat", "cd", "clear", "find", "grep", "help", "hint", "ls", "pwd", "submit" };

    /// <summary>
    /// Autocomplétion avec la touche Tab.
    /// GET /api/terminal/completion?ligne=cat no  →  { "ligne": "cat notes.txt", "options": [] }
    /// S'il y a plusieurs possibilités, "options" les liste et "ligne" est complétée
    /// jusqu'à la partie commune.
    /// </summary>
    [HttpGet("completion")]
    public ActionResult<CompletionReponse> Completion([FromQuery] string? ligne)
    {
        var missionId = HttpContext.Session.GetInt32(SessionKeys.MissionId);
        var dossierId = HttpContext.Session.GetInt32(SessionKeys.DossierCourantId) ?? 0;
        if (missionId == null) return Unauthorized();

        ligne ??= "";
        var reponse = new CompletionReponse { Ligne = ligne };

        try
        {
            // Le mot à compléter = ce qui suit le dernier espace
            int dernierEspace = ligne.LastIndexOf(' ');
            string debutLigne = ligne[..(dernierEspace + 1)];
            string mot = ligne[(dernierEspace + 1)..];

            List<string> candidats;
            string prefixeChemin = "";

            if (dernierEspace < 0)
            {
                // 1er mot : on complète le nom de la commande
                candidats = NomsCommandes.Where(c => c.StartsWith(mot, StringComparison.OrdinalIgnoreCase))
                                         .Select(c => c + " ").ToList();
            }
            else
            {
                // Sinon : un fichier ou un dossier
                var courant = _repo.GetParId(dossierId);
                if (courant == null || courant.MissionId != missionId) courant = _repo.GetRacine(missionId.Value);
                if (courant == null) return Ok(reponse);

                int dernierSlash = mot.LastIndexOf('/');
                prefixeChemin = mot[..(dernierSlash + 1)];        // ex. "home/"
                string debutNom = mot[(dernierSlash + 1)..];      // ex. "ka"

                Noeud? dossier = prefixeChemin == ""
                    ? courant
                    : CheminHelper.Resoudre(prefixeChemin, courant, _repo, missionId.Value);
                if (dossier == null || dossier.Type != TypeNoeud.Dossier) return Ok(reponse);

                candidats = _repo.GetEnfants(dossier.Id)
                    .Where(n => n.Nom.StartsWith(debutNom, StringComparison.Ordinal))
                    .Where(n => !n.Cache || debutNom.StartsWith('.'))   // fichiers cachés : seulement si on tape "."
                    .Select(n => n.Type == TypeNoeud.Dossier ? n.Nom + "/" : n.Nom + " ")
                    .ToList();
            }

            if (candidats.Count == 1)
            {
                reponse.Ligne = debutLigne + prefixeChemin + candidats[0];
            }
            else if (candidats.Count > 1)
            {
                reponse.Ligne = debutLigne + prefixeChemin + PrefixeCommun(candidats).TrimEnd();
                reponse.Options = candidats.Select(c => c.TrimEnd()).ToList();
            }
        }
        catch
        {
            // L'autocomplétion ne doit jamais faire planter le terminal
        }

        return Ok(reponse);
    }

    /// <summary>Clé de session : niveau d'indice déjà donné pour la mission en cours (0 à 3).</summary>
    public const string CleNiveauIndice = "NiveauIndice";

    /// <summary>
    /// Donne l'indice suivant (niveau 1 = piste, 2 = méthode, 3 = solution).
    /// Chaque niveau compte comme un indice (−20 XP). Après la solution, plus de pénalité.
    /// </summary>
    private TerminalReponse IndiceProgressif(int missionId, int dossierId)
    {
        // On passe par le moteur pour garder le dossier courant et le chemin à jour
        var reponse = _terminal.Executer("pwd", missionId, dossierId);
        var numero = _repo.GetMission(missionId)?.Numero ?? 0;
        var contenu = ContenuPedagogique.Pour(numero);

        if (contenu == null)
            return _terminal.Executer("hint", missionId, dossierId);   // mission sans contenu : indice de la base

        int niveau = HttpContext.Session.GetInt32(CleNiveauIndice) ?? 0;
        if (niveau >= contenu.Indices.Length)
        {
            reponse.Sortie = "[INDICE] Tu as déjà la solution juste au-dessus. Relis-la bien !";
            reponse.IndiceUtilise = false;
            return reponse;
        }

        niveau++;
        HttpContext.Session.SetInt32(CleNiveauIndice, niveau);
        var suite = niveau < contenu.Indices.Length ? "  (tape encore hint pour plus d'aide, −20 XP)" : "";
        reponse.Sortie = $"[INDICE {niveau}/{contenu.Indices.Length}] {contenu.Indices[niveau - 1]}{suite}";
        reponse.IndiceUtilise = true;
        return reponse;
    }

    private static string PrefixeCommun(List<string> mots)
    {
        var prefixe = mots[0];
        foreach (var m in mots.Skip(1))
        {
            int i = 0;
            while (i < prefixe.Length && i < m.Length && prefixe[i] == m[i]) i++;
            prefixe = prefixe[..i];
        }
        return prefixe;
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

        // "hint" : indices en 3 niveaux (piste, méthode, solution) ; sinon le moteur d'Eya
        var reponse = commande.Equals("hint", StringComparison.OrdinalIgnoreCase)
            ? IndiceProgressif(missionId.Value, dossierId)
            : _terminal.Executer(commande, missionId.Value, dossierId);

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
