// =====================================================================
//  MissionsController : administration des missions (CRUD).
//  Pages protégées : réservées au joueur dont le pseudo est "admin".
//  Personne 3 (Samar).
// =====================================================================
using HackerTerminal.Contracts;
using HackerTerminal.Data;
using HackerTerminal.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HackerTerminal.Controllers;

public class MissionsController : Controller
{
    private readonly HackerDbContext _db;

    public MissionsController(HackerDbContext db) => _db = db;

    // Vérifie que l'utilisateur connecté est l'administrateur.
    private bool EstAdmin() =>
        HttpContext.Session.GetString(SessionKeys.Pseudo) == "admin";

    public IActionResult Index()
    {
        if (!EstAdmin()) return RedirectToAction("Connexion", "Compte");

        var missions = _db.Missions.AsNoTracking().OrderBy(m => m.Numero).ToList();
        return View(missions);
    }

    public IActionResult Details(int id)
    {
        if (!EstAdmin()) return RedirectToAction("Connexion", "Compte");

        var mission = _db.Missions.AsNoTracking().FirstOrDefault(m => m.Id == id);
        if (mission == null) return NotFound();
        return View(mission);
    }

    [HttpGet]
    public IActionResult Create()
    {
        if (!EstAdmin()) return RedirectToAction("Connexion", "Compte");
        return View();
    }

    [HttpPost]
    public IActionResult Create(Mission mission)
    {
        if (!EstAdmin()) return RedirectToAction("Connexion", "Compte");

        if (!ModelState.IsValid) return View(mission);

        try
        {
            _db.Missions.Add(mission);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
        catch (Exception)
        {
            ViewData["Erreur"] = "Impossible d'ajouter la mission.";
            return View(mission);
        }
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        if (!EstAdmin()) return RedirectToAction("Connexion", "Compte");

        var mission = _db.Missions.FirstOrDefault(m => m.Id == id);
        if (mission == null) return NotFound();
        return View(mission);
    }

    [HttpPost]
    public IActionResult Edit(int id, Mission mission)
    {
        if (!EstAdmin()) return RedirectToAction("Connexion", "Compte");

        if (id != mission.Id) return NotFound();
        if (!ModelState.IsValid) return View(mission);

        try
        {
            _db.Entry(mission).State = EntityState.Modified;
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_db.Missions.Any(m => m.Id == id)) return NotFound();
            ViewData["Erreur"] = "La mission a été modifiée par quelqu'un d'autre.";
            return View(mission);
        }
        catch (Exception)
        {
            ViewData["Erreur"] = "Impossible de modifier la mission.";
            return View(mission);
        }
    }

    [HttpGet]
    public IActionResult Delete(int id)
    {
        if (!EstAdmin()) return RedirectToAction("Connexion", "Compte");

        var mission = _db.Missions.FirstOrDefault(m => m.Id == id);
        if (mission == null) return NotFound();
        return View(mission);
    }

    [HttpPost]
    public IActionResult Delete(int id, Mission mission)
    {
        if (!EstAdmin()) return RedirectToAction("Connexion", "Compte");

        try
        {
            var aSupprimer = _db.Missions.FirstOrDefault(m => m.Id == id);
            if (aSupprimer != null)
            {
                _db.Missions.Remove(aSupprimer);
                _db.SaveChanges();
            }
            return RedirectToAction("Index");
        }
        catch (Exception)
        {
            ViewData["Erreur"] = "Impossible de supprimer la mission.";
            var mission2 = _db.Missions.FirstOrDefault(m => m.Id == id);
            return View(mission2);
        }
    }
}