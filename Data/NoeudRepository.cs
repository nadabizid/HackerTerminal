// =====================================================================
//  NoeudRepository : accès aux missions et au faux système de fichiers.
//  Implémente INoeudRepository (contrat commun) avec EF Core / MySQL.
//  Personne 3 (Samar).
// =====================================================================
using HackerTerminal.Contracts;
using HackerTerminal.Models;
using Microsoft.EntityFrameworkCore;

namespace HackerTerminal.Data;

public class NoeudRepository : INoeudRepository
{
    private readonly HackerDbContext _db;

    public NoeudRepository(HackerDbContext db) => _db = db;

    // Une mission par son identifiant.
    public Mission? GetMission(int missionId) =>
        _db.Missions.AsNoTracking().FirstOrDefault(m => m.Id == missionId);

    // Le dossier racine "/" de la mission (parent_id NULL).
    public Noeud? GetRacine(int missionId) =>
        _db.Noeuds.AsNoTracking().FirstOrDefault(n => n.MissionId == missionId && n.ParentId == null);

    // Un nœud par son identifiant.
    public Noeud? GetParId(int noeudId) =>
        _db.Noeuds.AsNoTracking().FirstOrDefault(n => n.Id == noeudId);

    // Le contenu direct d'un dossier, trié par nom.
    public List<Noeud> GetEnfants(int dossierId) =>
        _db.Noeuds.AsNoTracking()
            .Where(n => n.ParentId == dossierId)
            .OrderBy(n => n.Nom)
            .ToList();

    // Tous les nœuds d'une mission (utile pour find et grep -r).
    public List<Noeud> GetTousLesNoeuds(int missionId) =>
        _db.Noeuds.AsNoTracking()
            .Where(n => n.MissionId == missionId)
            .ToList();
}