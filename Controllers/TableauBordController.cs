using HackerTerminal.Contracts;
using HackerTerminal.Data;
using HackerTerminal.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HackerTerminal.Controllers;

// =====================================================================
//  TableauBordController : tableau de bord enseignant (/TableauBord)
//  Statistiques calculées à partir des tables progression et
//  historique_commande. Réservé au compte "admin".
// =====================================================================
public class TableauBordController : Controller
{
    private readonly HackerDbContext _db;

    public TableauBordController(HackerDbContext db) => _db = db;

    private static readonly HashSet<string> CommandesConnues = new()
        { "help", "pwd", "ls", "cd", "cat", "grep", "find", "clear", "hint", "submit" };

    public IActionResult Index()
    {
        // Réservé à l'enseignant : un joueur connecté est renvoyé vers ses missions
        if (HttpContext.Session.GetString(SessionKeys.Pseudo) != "admin")
            return HttpContext.Session.GetInt32(SessionKeys.JoueurId) == null
                ? RedirectToAction("Connexion", "Compte")
                : RedirectToAction("Index", "Jeu");

        // On ne compte pas le compte admin dans les statistiques
        var joueurs = _db.Joueurs.AsNoTracking().Where(j => j.Pseudo != "admin").ToList();
        var idsJoueurs = joueurs.Select(j => j.Id).ToHashSet();

        var missions = _db.Missions.AsNoTracking().OrderBy(m => m.Numero).ToList();
        var progressions = _db.Progressions.AsNoTracking().ToList()
            .Where(p => idsJoueurs.Contains(p.JoueurId)).ToList();
        var historique = _db.HistoriqueCommandes.AsNoTracking().ToList()
            .Where(h => idsJoueurs.Contains(h.JoueurId)).ToList();

        var vm = new TableauBordViewModel
        {
            NbJoueurs = joueurs.Count,
            NbMissions = missions.Count,
            MissionsTerminees = progressions.Count(p => p.Terminee),
            ProgressionsCommencees = progressions.Count,
            CommandesTapees = historique.Count,
            IndicesUtilises = progressions.Sum(p => p.IndicesUtilises)
        };
        vm.TauxReussite = vm.ProgressionsCommencees == 0 ? 0
            : vm.MissionsTerminees * 100 / vm.ProgressionsCommencees;

        // ---------- Statistiques par mission ----------
        foreach (var m in missions)
        {
            var progs = progressions.Where(p => p.MissionId == m.Id).ToList();
            var finies = progs.Where(p => p.Terminee).ToList();
            vm.ParMission.Add(new StatMission
            {
                Numero = m.Numero,
                Titre = m.Titre,
                Commencees = progs.Count,
                Terminees = finies.Count,
                TauxReussite = progs.Count == 0 ? 0 : finies.Count * 100 / progs.Count,
                MoyenneIndices = progs.Count == 0 ? 0 : Math.Round(progs.Average(p => p.IndicesUtilises), 1),
                MoyenneCommandes = progs.Count == 0 ? 0 : Math.Round(progs.Average(p => p.NbCommandes), 1)
            });
        }

        // Mission la plus difficile : celle où l'on utilise le plus d'indices (parmi les missions jouées)
        vm.MissionDifficile = vm.ParMission
            .Where(s => s.Commencees > 0)
            .OrderByDescending(s => s.MoyenneIndices)
            .ThenBy(s => s.TauxReussite)
            .FirstOrDefault();

        // ---------- Commandes les plus utilisées et commandes inconnues ----------
        var premiersMots = historique
            .Select(h => h.Commande.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault()?.ToLowerInvariant() ?? "")
            .Where(n => n != "")
            .ToList();

        vm.TopCommandes = premiersMots
            .Where(CommandesConnues.Contains)
            .GroupBy(n => n)
            .Select(g => new StatCommande(g.Key, g.Count()))
            .OrderByDescending(s => s.Nombre)
            .ToList();

        // Ce que les élèves tapent alors que ça n'existe pas : révèle les erreurs fréquentes
        vm.CommandesInconnues = premiersMots
            .Where(n => !CommandesConnues.Contains(n))
            .GroupBy(n => n)
            .Select(g => new StatCommande(g.Key, g.Count()))
            .OrderByDescending(s => s.Nombre)
            .Take(8)
            .ToList();

        // ---------- Suivi des élèves ----------
        vm.Eleves = joueurs
            .Select(j => new SuiviEleve
            {
                Pseudo = j.Pseudo,
                Score = j.Score,
                Rang = Rangs.Pour(j.Score),
                MissionsTerminees = progressions.Count(p => p.JoueurId == j.Id && p.Terminee),
                Indices = progressions.Where(p => p.JoueurId == j.Id).Sum(p => p.IndicesUtilises),
                Commandes = historique.Count(h => h.JoueurId == j.Id),
                DerniereActivite = historique.Where(h => h.JoueurId == j.Id && h.DateCommande.Year > 2000)
                                             .Select(h => (DateTime?)h.DateCommande)
                                             .Max()
            })
            .OrderByDescending(e => e.Score)
            .ToList();

        return View(vm);
    }
}
