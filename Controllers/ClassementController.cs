// =====================================================================
//  ClassementController : tableau des scores des joueurs.
//  Personne 3 (Samar).
// =====================================================================
using HackerTerminal.Contracts;
using HackerTerminal.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HackerTerminal.Controllers;

// Une ligne du classement (vue).
public class LigneClassement
{
    public int Rang { get; set; }
    public string Pseudo { get; set; } = "";
    public int Score { get; set; }
    public int MissionsTerminees { get; set; }
    public bool EstMoi { get; set; }
}

public class ClassementController : Controller
{
    private readonly HackerDbContext _db;

    public ClassementController(HackerDbContext db) => _db = db;

    public IActionResult Index()
    {
        var joueurId = HttpContext.Session.GetInt32(SessionKeys.JoueurId);

        var joueurs = _db.Joueurs
            .AsNoTracking()
            .Where(j => j.Pseudo != "admin")      // l'admin (enseignant) ne joue pas
            .OrderByDescending(j => j.Score)
            .ThenBy(j => j.Pseudo)
            .ToList();

        var lignes = new List<LigneClassement>();
        int rang = 0;
        foreach (var j in joueurs)
        {
            rang++;
            lignes.Add(new LigneClassement
            {
                Rang = rang,
                Pseudo = j.Pseudo,
                Score = j.Score,
                MissionsTerminees = _db.Progressions.AsNoTracking().Count(p => p.JoueurId == j.Id && p.Terminee),
                EstMoi = joueurId != null && joueurId == j.Id
            });
        }

        return View(lignes);
    }
}