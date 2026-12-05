// =====================================================================
//  CompteController : inscription, connexion et déconnexion des joueurs.
//  Personne 3 (Samar).
//  Les mots de passe sont hachés avec PasswordHasher<Joueur>.
// =====================================================================
using HackerTerminal.Contracts;
using HackerTerminal.Data;
using HackerTerminal.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HackerTerminal.Controllers;

public class CompteController : Controller
{
    private readonly HackerDbContext _db;
    private readonly PasswordHasher<Joueur> _hasher = new();

    public CompteController(HackerDbContext db) => _db = db;

    // ------------------------- INSCRIPTION -------------------------
    [HttpGet]
    public IActionResult Inscription() => View();

    [HttpPost]
    public IActionResult Inscription(string pseudo, string motDePasse, string confirmation)
    {
        // Validation des champs
        if (string.IsNullOrWhiteSpace(pseudo) || pseudo.Length < 3 || pseudo.Length > 20)
        {
            ViewData["Erreur"] = "Le pseudo doit contenir entre 3 et 20 caractères.";
            return View();
        }
        if (string.IsNullOrWhiteSpace(motDePasse) || motDePasse.Length < 4)
        {
            ViewData["Erreur"] = "Le mot de passe doit contenir au moins 4 caractères.";
            return View();
        }
        if (motDePasse != confirmation)
        {
            ViewData["Erreur"] = "Les deux mots de passe ne correspondent pas.";
            return View();
        }

        // Le pseudo doit être unique
        if (_db.Joueurs.Any(j => j.Pseudo == pseudo))
        {
            ViewData["Erreur"] = "Ce pseudo est déjà utilisé.";
            return View();
        }

        try
        {
            var joueur = new Joueur { Pseudo = pseudo };
            joueur.MotDePasse = _hasher.HashPassword(joueur, motDePasse);   // hachage
            _db.Joueurs.Add(joueur);
            _db.SaveChanges();

            TempData["Message"] = "Compte créé. Vous pouvez maintenant vous connecter.";
            return RedirectToAction("Connexion");
        }
        catch (Exception)
        {
            // Aucune exception ne doit remonter jusqu'à l'utilisateur
            ViewData["Erreur"] = "Impossible de créer le compte pour le moment.";
            return View();
        }
    }

    // ------------------------- CONNEXION -------------------------
    [HttpGet]
    public IActionResult Connexion() => View();

    [HttpPost]
    public IActionResult Connexion(string pseudo, string motDePasse)
    {
        var joueur = _db.Joueurs.FirstOrDefault(j => j.Pseudo == pseudo);
        if (joueur == null)
        {
            ViewData["Erreur"] = "Pseudo ou mot de passe incorrect.";
            return View();
        }

        var resultat = _hasher.VerifyHashedPassword(joueur, joueur.MotDePasse, motDePasse);
        if (resultat == PasswordVerificationResult.Success
            || resultat == PasswordVerificationResult.SuccessRehashNeeded)
        {
            // On remplit la session partagée (clés du contrat)
            HttpContext.Session.SetInt32(SessionKeys.JoueurId, joueur.Id);
            HttpContext.Session.SetString(SessionKeys.Pseudo, joueur.Pseudo);
            return RedirectToAction("Index", "Jeu");
        }

        ViewData["Erreur"] = "Pseudo ou mot de passe incorrect.";
        return View();
    }

    // ------------------------- DECONNEXION -------------------------
    public IActionResult Deconnexion()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index", "Home");
    }
}