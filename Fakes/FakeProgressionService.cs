// =====================================================================
//  FAUX service de progression, en mémoire.
//  Sert à la Personne 2 en attendant le vrai ProgressionService de la Personne 3.
//  Les données sont perdues à chaque redémarrage : c'est normal.
// =====================================================================
using HackerTerminal.Contracts;
using HackerTerminal.Models;

namespace HackerTerminal.Fakes;

public class FakeProgressionService : IProgressionService
{
    // Partagés entre les requêtes (le service est enregistré en Singleton)
    private readonly HashSet<(int joueurId, int missionId)> _terminees = new();
    private readonly INoeudRepository _repo;

    public FakeProgressionService(INoeudRepository repo) => _repo = repo;

    public void EnregistrerCommande(int joueurId, int missionId, string commande)
        => Console.WriteLine($"[FAKE] joueur {joueurId}, mission {missionId} : {commande}");

    public void EnregistrerIndice(int joueurId, int missionId)
        => Console.WriteLine($"[FAKE] joueur {joueurId} a utilisé un indice (mission {missionId})");

    public void ValiderMission(int joueurId, int missionId)
        => _terminees.Add((joueurId, missionId));

    public List<Mission> GetMissions()
    {
        // Le faux dépôt ne contient que la mission 1 : on ajoute 2 missions fictives
        // pour que la Personne 2 puisse tester l'affichage verrouillé / débloqué.
        var liste = new List<Mission>();
        var m1 = _repo.GetMission(1);
        if (m1 != null) liste.Add(m1);
        liste.Add(new Mission { Id = 2, Numero = 2, Titre = "Le labyrinthe", Histoire = "...", Objectif = "...", ReponseAttendue = "x", Indice = "...", Points = 150 });
        liste.Add(new Mission { Id = 3, Numero = 3, Titre = "Fichier invisible", Histoire = "...", Objectif = "...", ReponseAttendue = "x", Indice = "...", Points = 200 });
        return liste;
    }

    public bool EstTerminee(int joueurId, int missionId)
        => _terminees.Contains((joueurId, missionId));

    public bool EstDebloquee(int joueurId, int missionId)
        => missionId == 1 || EstTerminee(joueurId, missionId - 1);
}
