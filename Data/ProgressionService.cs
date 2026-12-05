// =====================================================================
//  ProgressionService : joueurs, progression, score et historique.
//  Implémente IProgressionService (contrat commun) avec EF Core / MySQL.
//  Personne 3 (Samar).
// =====================================================================
using HackerTerminal.Contracts;
using HackerTerminal.Models;
using Microsoft.EntityFrameworkCore;

namespace HackerTerminal.Data;

public class ProgressionService : IProgressionService
{
    private readonly HackerDbContext _db;

    public ProgressionService(HackerDbContext db) => _db = db;

    // Récupère la progression (joueur, mission), ou la crée si elle n'existe pas.
    private Progression GetOuCreer(int joueurId, int missionId)
    {
        var prog = _db.Progressions.FirstOrDefault(p => p.JoueurId == joueurId && p.MissionId == missionId);
        if (prog == null)
        {
            prog = new Progression { JoueurId = joueurId, MissionId = missionId };
            _db.Progressions.Add(prog);
        }
        return prog;
    }

    // Enregistre la commande dans l'historique et incrémente le compteur de la mission.
    public void EnregistrerCommande(int joueurId, int missionId, string commande)
    {
        _db.HistoriqueCommandes.Add(new HistoriqueCommande
        {
            JoueurId = joueurId,
            MissionId = missionId,
            Commande = commande
        });

        var prog = GetOuCreer(joueurId, missionId);
        prog.NbCommandes += 1;
        _db.SaveChanges();
    }

    // Incrémente le nombre d'indices utilisés pour la mission.
    public void EnregistrerIndice(int joueurId, int missionId)
    {
        var prog = GetOuCreer(joueurId, missionId);
        prog.IndicesUtilises += 1;
        _db.SaveChanges();
    }

    // Valide la mission : points gagnés une seule fois (points - 20 par indice, minimum 10).
    public void ValiderMission(int joueurId, int missionId)
    {
        var prog = GetOuCreer(joueurId, missionId);
        if (prog.Terminee) return;   // déjà terminée : on ne redonne pas les points

        var mission = _db.Missions.FirstOrDefault(m => m.Id == missionId);
        if (mission == null) return;

        prog.Terminee = true;
        prog.DateFin = DateTime.Now;

        var joueur = _db.Joueurs.FirstOrDefault(j => j.Id == joueurId);
        if (joueur != null)
        {
            int gain = Math.Max(10, mission.Points - 20 * prog.IndicesUtilises);
            joueur.Score += gain;
        }

        _db.SaveChanges();
    }

    // Toutes les missions, triées par numéro.
    public List<Mission> GetMissions() =>
        _db.Missions.AsNoTracking().OrderBy(m => m.Numero).ToList();

    // Vrai si une progression existe avec Terminee = true.
    public bool EstTerminee(int joueurId, int missionId) =>
        _db.Progressions.AsNoTracking().Any(p => p.JoueurId == joueurId && p.MissionId == missionId && p.Terminee);

    // Mission 1 toujours débloquée, sinon la mission de numéro précédent doit être terminée.
    public bool EstDebloquee(int joueurId, int missionId)
    {
        var mission = _db.Missions.AsNoTracking().FirstOrDefault(m => m.Id == missionId);
        if (mission == null) return false;
        if (mission.Numero == 1) return true;

        // On cherche la mission dont le numéro est exactement le précédent (Numero - 1).
        var precedente = _db.Missions.AsNoTracking().FirstOrDefault(m => m.Numero == mission.Numero - 1);
        if (precedente == null) return false;

        return _db.Progressions.AsNoTracking().Any(p =>
            p.JoueurId == joueurId &&
            p.MissionId == precedente.Id &&
            p.Terminee);
    }
}