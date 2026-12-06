using HackerTerminal.Contracts;
using HackerTerminal.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace HackerTerminal.Controllers;

/// <summary>
/// Pages du jeu : liste des missions, introduction, terminal, réussite.
/// </summary>
public class JeuController : Controller
{
    private readonly IProgressionService _progression;
    private readonly INoeudRepository _repo;

    public JeuController(IProgressionService progression, INoeudRepository repo)
    {
        _progression = progression;
        _repo = repo;
    }

    /// <summary>Renvoie l'id du joueur connecté, ou null s'il n'est pas connecté.</summary>
    private int? JoueurConnecte()
    {
        // TEMP-INTEGRATION : à supprimer quand la connexion de Samar est branchée
        if (HttpContext.Session.GetInt32(SessionKeys.JoueurId) == null)
            HttpContext.Session.SetInt32(SessionKeys.JoueurId, 1);
        // FIN TEMP-INTEGRATION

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
        ViewBag.Xp = terminees.Sum(c => c.Mission.Points);   // XP maximum gagné (sans la pénalité des indices)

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
        ViewBag.SuivanteId = suivante?.Id;

        return View(mission);
    }
}
