using HackerTerminal.Contracts;
using HackerTerminal.Data;
using HackerTerminal.Pedagogie;
using HackerTerminal.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;

namespace HackerTerminal.Controllers;

/// <summary>
/// Pages du jeu : liste des missions, introduction, terminal, réussite.
/// </summary>
public class JeuController : Controller
{
    private readonly IProgressionService _progression;
    private readonly INoeudRepository _repo;
    private readonly HackerDbContext _db;   // pour les statistiques de la page de réussite

    public JeuController(IProgressionService progression, INoeudRepository repo, HackerDbContext db)
    {
        _progression = progression;
        _repo = repo;
        _db = db;
    }

    /// <summary>Les commandes du jeu, avec l'explication affichée dans le récap.</summary>
    private static readonly Dictionary<string, string> ExplicationsCommandes = new()
    {
        ["help"] = "affiche la liste des commandes",
        ["pwd"] = "affiche le dossier où tu te trouves",
        ["ls"] = "liste les fichiers d'un dossier (ls -a montre aussi les fichiers cachés)",
        ["cd"] = "change de dossier (cd .. remonte d'un niveau)",
        ["cat"] = "affiche le contenu d'un fichier",
        ["grep"] = "cherche un mot dans un fichier (grep -r cherche partout)",
        ["find"] = "retrouve un fichier par son nom (find *.txt)",
        ["clear"] = "efface l'écran",
        ["hint"] = "demande un indice (coûte des XP)",
        ["submit"] = "valide ta réponse"
    };

    /// <summary>L'admin (enseignant) ne joue pas : il est renvoyé vers le tableau de bord.</summary>
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        if (HttpContext.Session.GetString(SessionKeys.Pseudo) == "admin")
            context.Result = RedirectToAction("Index", "TableauBord");
        base.OnActionExecuting(context);
    }

    /// <summary>Renvoie l'id du joueur connecté, ou null s'il n'est pas connecté.</summary>
    private int? JoueurConnecte()
    {
        return HttpContext.Session.GetInt32(SessionKeys.JoueurId);
    }

    // GET /Jeu
    public IActionResult Index()
    {
        var joueurId = JoueurConnecte();
        if (joueurId == null) return RedirectToAction("Connexion", "Compte");

        var cartes = _progression.GetMissions()
            .OrderBy(m => m.Numero)
            .Select(m => new MissionCarteViewModel
            {
                Mission = m,
                Etat = _progression.EstTerminee(joueurId.Value, m.Id) ? EtatMission.Terminee
                     : _progression.EstDebloquee(joueurId.Value, m.Id) ? EtatMission.Debloquee
                     : EtatMission.Verrouillee
            })
            .ToList();

        // Statistiques pour la barre de progression en haut de la page
        var terminees = cartes.Where(c => c.Etat == EtatMission.Terminee).ToList();
        ViewBag.NbTerminees = terminees.Count;
        ViewBag.NbTotal = cartes.Count;
        // Le vrai score du joueur (avec la pénalité des indices), comme dans le menu
        int score;
        try { score = _db.Joueurs.AsNoTracking().Where(j => j.Id == joueurId).Select(j => j.Score).FirstOrDefault(); }
        catch { score = terminees.Sum(c => c.Mission.Points); }
        ViewBag.Xp = score;

        return View(cartes);
    }

    // GET /Jeu/Mission/5
    public IActionResult Mission(int id)
    {
        var joueurId = JoueurConnecte();
        if (joueurId == null) return RedirectToAction("Connexion", "Compte");

        var mission = _repo.GetMission(id);
        if (mission == null || !_progression.EstDebloquee(joueurId.Value, id))
            return RedirectToAction(nameof(Index));

        return View(mission);
    }

    // GET /Jeu/Jouer/5
    public IActionResult Jouer(int id)
    {
        var joueurId = JoueurConnecte();
        if (joueurId == null) return RedirectToAction("Connexion", "Compte");

        var mission = _repo.GetMission(id);
        var racine = _repo.GetRacine(id);
        if (mission == null || racine == null || !_progression.EstDebloquee(joueurId.Value, id))
            return RedirectToAction(nameof(Index));

        // Début de mission : on part de la racine "/"
        HttpContext.Session.SetInt32(SessionKeys.MissionId, id);
        HttpContext.Session.SetInt32(SessionKeys.DossierCourantId, racine.Id);
        HttpContext.Session.SetInt32(TerminalApiController.CleNiveauIndice, 0);   // les indices repartent du niveau 1

        return View(mission);
    }

    // GET /Jeu/Reussite/5
    public IActionResult Reussite(int id)
    {
        var joueurId = JoueurConnecte();
        if (joueurId == null) return RedirectToAction("Connexion", "Compte");

        var missions = _progression.GetMissions();
        var mission = missions.FirstOrDefault(m => m.Id == id);
        if (mission == null || !_progression.EstTerminee(joueurId.Value, id))
            return RedirectToAction(nameof(Index));

        // Mission suivante (par numéro), s'il y en a une
        var suivante = missions
            .Where(m => m.Numero > mission.Numero)
            .OrderBy(m => m.Numero)
            .FirstOrDefault();

        var vm = new ReussiteViewModel { Mission = mission, SuivanteId = suivante?.Id };

        try
        {
            // Toutes les commandes du joueur pour cette mission, dans l'ordre
            var commandes = _db.HistoriqueCommandes.AsNoTracking()
                .Where(h => h.JoueurId == joueurId && h.MissionId == id)
                .OrderBy(h => h.Id)
                .Select(h => h.Commande)
                .ToList();

            // On ne garde que la DERNIÈRE partie : les commandes depuis la réussite précédente
            // (le joueur peut rejouer une mission pour gagner plus d'étoiles).
            var reussites = commandes
                .Select((c, index) => new { c, index })
                .Where(x => EstSubmitCorrect(x.c, mission.ReponseAttendue))
                .Select(x => x.index)
                .ToList();
            int debut = reussites.Count >= 2 ? reussites[^2] + 1 : 0;
            int fin = reussites.Count >= 1 ? reussites[^1] : commandes.Count - 1;
            var partie = commandes.Skip(debut).Take(fin - debut + 1).ToList();

            var noms = partie
                .Select(c => c.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault()?.ToLowerInvariant() ?? "")
                .ToList();

            vm.NbCommandes = partie.Count;
            vm.IndicesUtilises = Math.Min(3, noms.Count(n => n == "hint"));   // 3 niveaux d'indice au maximum par partie
            vm.Etoiles = vm.IndicesUtilises == 0 ? 3 : vm.IndicesUtilises == 1 ? 2 : 1;
            vm.DejaGagne = reussites.Count >= 2;   // les XP ne se gagnent qu'à la première réussite
            vm.XpGagne = vm.DejaGagne ? 0 : Math.Max(10, mission.Points - 20 * vm.IndicesUtilises);

            vm.CommandesApprises = noms
                .Where(n => ExplicationsCommandes.ContainsKey(n) && n != "submit" && n != "clear")
                .Distinct()
                .Select(n => new CommandeApprise(n, ExplicationsCommandes[n]))
                .ToList();

            // Score total et rang du joueur
            vm.ScoreTotal = _db.Joueurs.AsNoTracking()
                .Where(j => j.Id == joueurId).Select(j => j.Score).FirstOrDefault();
        }
        catch
        {
            // En cas de problème de base, la page s'affiche quand même (valeurs par défaut)
            vm.Etoiles = 3;
            vm.XpGagne = mission.Points;
        }

        vm.Rang = Rangs.Pour(vm.ScoreTotal);
        vm.RangSuivant = Rangs.Suivant(vm.ScoreTotal);
        vm.PourcentageRang = Rangs.PourcentageVersSuivant(vm.ScoreTotal);

        return View(vm);
    }

    // GET /Jeu/Memo : fiche mémo des commandes, débloquées au fil des missions
    public IActionResult Memo()
    {
        var joueurId = JoueurConnecte();
        if (joueurId == null) return RedirectToAction("Connexion", "Compte");

        var missions = _progression.GetMissions();
        var fiches = ContenuPedagogique.Memo.Select(f =>
        {
            var mission = missions.FirstOrDefault(m => m.Numero == f.Mission);
            bool debloquee = mission != null && _progression.EstDebloquee(joueurId.Value, mission.Id);
            return new FicheMemoAffichage(f, debloquee, mission?.Titre ?? "");
        }).ToList();

        return View(fiches);
    }

    // GET /Jeu/Certificat : certificat de fin de parcours (toutes les missions terminées)
    public IActionResult Certificat()
    {
        var joueurId = JoueurConnecte();
        if (joueurId == null) return RedirectToAction("Connexion", "Compte");

        var missions = _progression.GetMissions();
        if (missions.Count == 0 || !missions.All(m => _progression.EstTerminee(joueurId.Value, m.Id)))
            return RedirectToAction(nameof(Index));

        var joueur = _db.Joueurs.AsNoTracking().FirstOrDefault(j => j.Id == joueurId);
        if (joueur == null) return RedirectToAction(nameof(Index));

        var dateFin = _db.Progressions.AsNoTracking()
            .Where(p => p.JoueurId == joueurId && p.Terminee && p.DateFin != null)
            .Select(p => p.DateFin)
            .Max() ?? DateTime.Now;

        var vm = new CertificatViewModel
        {
            Pseudo = joueur.Pseudo,
            Score = joueur.Score,
            ScoreMax = missions.Sum(m => m.Points),
            Rang = Rangs.Pour(joueur.Score),
            DateObtention = dateFin,
            Missions = missions.OrderBy(m => m.Numero).Select(m => m.Titre).ToList(),
            // Code unique affiché sur le certificat (ex. HT-0007-20261206)
            Code = $"HT-{joueur.Id:0000}-{dateFin:yyyyMMdd}"
        };
        return View(vm);
    }

    /// <summary>Vrai si la commande est "submit" suivi de la bonne réponse (comme le moteur d'Eya).</summary>
    private static bool EstSubmitCorrect(string commande, string reponseAttendue)
    {
        var morceaux = commande.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        return morceaux.Length == 2
            && morceaux[0].Equals("submit", StringComparison.OrdinalIgnoreCase)
            && morceaux[1].Trim().Equals(reponseAttendue.Trim(), StringComparison.OrdinalIgnoreCase);
    }
}
