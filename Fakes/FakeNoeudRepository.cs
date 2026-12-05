// =====================================================================
//  FAUX dépôt de nœuds, en mémoire (pas besoin de MySQL).
//  Sert à la Personne 1 et à la Personne 2 en attendant le vrai NoeudRepository.
//  Contient la même mission 1 que le script SQL.
// =====================================================================
using HackerTerminal.Contracts;
using HackerTerminal.Models;

namespace HackerTerminal.Fakes;

public class FakeNoeudRepository : INoeudRepository
{
    private readonly List<Mission> _missions = new()
    {
        new Mission
        {
            Id = 1, Numero = 1, Titre = "Premier accès",
            Histoire = "Tu viens d'être recruté par le collectif Ombre. Ta première mission : t'introduire sur le serveur de la société CyberCorp. Un employé distrait aurait laissé son mot de passe quelque part dans ses fichiers...",
            Objectif = "Trouve le mot de passe de l'employé Karim.",
            ReponseAttendue = "soleil2026",
            Indice = "Utilise ls pour voir les fichiers, cd pour entrer dans un dossier et cat pour lire un fichier.",
            Points = 100
        }
    };

    private readonly List<Noeud> _noeuds = new()
    {
        new Noeud { Id = 1, MissionId = 1, ParentId = null, Nom = "/",           Type = TypeNoeud.Dossier },
        new Noeud { Id = 2, MissionId = 1, ParentId = 1,    Nom = "home",        Type = TypeNoeud.Dossier },
        new Noeud { Id = 3, MissionId = 1, ParentId = 2,    Nom = "karim",       Type = TypeNoeud.Dossier },
        new Noeud { Id = 4, MissionId = 1, ParentId = 3,    Nom = "notes.txt",   Type = TypeNoeud.Fichier,
                    Contenu = "Réunion lundi 9h.\nNe pas oublier : mot de passe = soleil2026" },
        new Noeud { Id = 5, MissionId = 1, ParentId = 3,    Nom = "courses.txt", Type = TypeNoeud.Fichier,
                    Contenu = "Pain, lait, café." },
        new Noeud { Id = 6, MissionId = 1, ParentId = 1,    Nom = "readme.txt",  Type = TypeNoeud.Fichier,
                    Contenu = "Serveur CyberCorp - accès réservé au personnel." },
        // Fichier caché, pour tester "ls -a"
        new Noeud { Id = 7, MissionId = 1, ParentId = 3,    Nom = ".historique", Type = TypeNoeud.Fichier,
                    Contenu = "cat notes.txt", Cache = true },
    };

    public Mission? GetMission(int missionId) =>
        _missions.FirstOrDefault(m => m.Id == missionId);

    public Noeud? GetRacine(int missionId) =>
        _noeuds.FirstOrDefault(n => n.MissionId == missionId && n.ParentId == null);

    public Noeud? GetParId(int noeudId) =>
        _noeuds.FirstOrDefault(n => n.Id == noeudId);

    public List<Noeud> GetEnfants(int dossierId) =>
        _noeuds.Where(n => n.ParentId == dossierId).OrderBy(n => n.Nom).ToList();

    public List<Noeud> GetTousLesNoeuds(int missionId) =>
        _noeuds.Where(n => n.MissionId == missionId).ToList();
}
