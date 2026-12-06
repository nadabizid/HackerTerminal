// =====================================================================
//  NoeudsController : administration des fichiers et dossiers (CRUD).
//  Pages protégées : réservées au joueur dont le pseudo est "admin".
//  Personne 3 (Samar).
// =====================================================================
using HackerTerminal.Contracts;
using HackerTerminal.Data;
using HackerTerminal.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HackerTerminal.Controllers;

public class NoeudsController : Controller
{
    private readonly HackerDbContext _db;

    public NoeudsController(HackerDbContext db) => _db = db;

    // Vérifie que l'utilisateur connecté est l'administrateur.
    private bool EstAdmin() =>
        HttpContext.Session.GetString(SessionKeys.Pseudo) == "admin";

    // Prépare les listes déroulantes (missions et dossiers parents).
    private void ChargerListes()
    {
        ViewBag.Missions = new SelectList(
            _db.Missions.AsNoTracking().OrderBy(m => m.Numero).ToList(), "Id", "Titre");

        var dossiers = _db.Noeuds.AsNoTracking()
            .Where(n => n.Type == TypeNoeud.Dossier)
            .OrderBy(n => n.Nom)
            .ToList();
        ViewBag.Parents = new SelectList(dossiers, "Id", "Nom");
    }

    public IActionResult Index()
    {
        if (!EstAdmin()) return RedirectToAction("Connexion", "Compte");

        var noeuds = _db.Noeuds.AsNoTracking().OrderBy(n => n.MissionId).ThenBy(n => n.Id).ToList();
        return View(noeuds);
    }

    public IActionResult Details(int id)
    {
        if (!EstAdmin()) return RedirectToAction("Connexion", "Compte");

        var noeud = _db.Noeuds.AsNoTracking().FirstOrDefault(n => n.Id == id);
        if (noeud == null) return NotFound();
        return View(noeud);
    }

    [HttpGet]
    public IActionResult Create()
    {
        if (!EstAdmin()) return RedirectToAction("Connexion", "Compte");
        ChargerListes();
        return View();
    }

    [HttpPost]
    public IActionResult Create(Noeud noeud)
    {
        if (!EstAdmin()) return RedirectToAction("Connexion", "Compte");

        // La propriété de navigation "Mission" n'est pas envoyée par le formulaire :
        // on l'ignore dans la validation (sinon ModelState est toujours invalide).
        ModelState.Remove(nameof(Noeud.Mission));
        ModelState.Remove(nameof(Noeud.Parent));

        if (!ModelState.IsValid)
        {
            ChargerListes();
            return View(noeud);
        }

        try
        {
            _db.Noeuds.Add(noeud);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
        catch (Exception)
        {
            ViewData["Erreur"] = "Impossible d'ajouter le nœud.";
            ChargerListes();
            return View(noeud);
        }
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        if (!EstAdmin()) return RedirectToAction("Connexion", "Compte");

        var noeud = _db.Noeuds.FirstOrDefault(n => n.Id == id);
        if (noeud == null) return NotFound();
        ChargerListes();
        return View(noeud);
    }

    [HttpPost]
    public IActionResult Edit(int id, Noeud noeud)
    {
        if (!EstAdmin()) return RedirectToAction("Connexion", "Compte");

        if (id != noeud.Id) return NotFound();
        // La propriété de navigation "Mission" n'est pas envoyée par le formulaire :
        // on l'ignore dans la validation (sinon ModelState est toujours invalide).
        ModelState.Remove(nameof(Noeud.Mission));
        ModelState.Remove(nameof(Noeud.Parent));

        if (!ModelState.IsValid)
        {
            ChargerListes();
            return View(noeud);
        }

        try
        {
            _db.Entry(noeud).State = EntityState.Modified;
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_db.Noeuds.Any(n => n.Id == id)) return NotFound();
            ViewData["Erreur"] = "Le nœud a été modifié par quelqu'un d'autre.";
            ChargerListes();
            return View(noeud);
        }
        catch (Exception)
        {
            ViewData["Erreur"] = "Impossible de modifier le nœud.";
            ChargerListes();
            return View(noeud);
        }
    }

    [HttpGet]
    public IActionResult Delete(int id)
    {
        if (!EstAdmin()) return RedirectToAction("Connexion", "Compte");

        var noeud = _db.Noeuds.FirstOrDefault(n => n.Id == id);
        if (noeud == null) return NotFound();
        return View(noeud);
    }

    [HttpPost]
    public IActionResult Delete(int id, Noeud noeud)
    {
        if (!EstAdmin()) return RedirectToAction("Connexion", "Compte");

        try
        {
            var aSupprimer = _db.Noeuds.FirstOrDefault(n => n.Id == id);
            if (aSupprimer != null)
            {
                _db.Noeuds.Remove(aSupprimer);
                _db.SaveChanges();
            }
            return RedirectToAction("Index");
        }
        catch (Exception)
        {
            ViewData["Erreur"] = "Impossible de supprimer le nœud.";
            var noeud2 = _db.Noeuds.FirstOrDefault(n => n.Id == id);
            return View(noeud2);
        }
    }
}