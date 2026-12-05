// =====================================================================
//  CONTRAT COMMUN : à ne plus modifier sans prévenir tout le groupe
// =====================================================================
using HackerTerminal.Models;

namespace HackerTerminal.Contracts;

/// <summary>Ce que le terminal renvoie après une commande.</summary>
public class TerminalReponse
{
    public string Sortie { get; set; } = "";        // texte à afficher dans le terminal
    public int DossierCourantId { get; set; }        // dossier où se trouve le joueur après la commande
    public string Chemin { get; set; } = "/";        // chemin à afficher dans l'invite (ex. /home/karim)
    public bool MissionReussie { get; set; }         // true après un "submit" correct
    public bool IndiceUtilise { get; set; }          // true après un "hint"
    public bool Effacer { get; set; }                // true après un "clear"
}

/// <summary>
/// Moteur du terminal.
/// Implémenté par : Personne 1 (Services/TerminalService.cs)
/// Utilisé par    : Personne 2 (TerminalApiController)
/// </summary>
public interface ITerminalService
{
    /// <param name="commande">La ligne tapée par le joueur, ex. "cat notes.txt"</param>
    /// <param name="missionId">La mission en cours</param>
    /// <param name="dossierCourantId">Le dossier où se trouve le joueur avant la commande</param>
    TerminalReponse Executer(string commande, int missionId, int dossierCourantId);
}

/// <summary>
/// Accès aux missions et au faux système de fichiers.
/// Implémenté par : Personne 3 (Data/NoeudRepository.cs)
/// Utilisé par    : Personne 1 (commandes) et Personne 2 (écran d'intro de mission)
/// </summary>
public interface INoeudRepository
{
    Mission? GetMission(int missionId);
    Noeud? GetRacine(int missionId);                  // le dossier "/" de la mission
    Noeud? GetParId(int noeudId);
    List<Noeud> GetEnfants(int dossierId);            // contenu direct d'un dossier
    List<Noeud> GetTousLesNoeuds(int missionId);      // utile pour find et grep -r
}

/// <summary>
/// Joueurs, progression et score.
/// Implémenté par : Personne 3 (Data/ProgressionService.cs)
/// Utilisé par    : Personne 2 (contrôleurs du jeu)
/// </summary>
public interface IProgressionService
{
    void EnregistrerCommande(int joueurId, int missionId, string commande);
    void EnregistrerIndice(int joueurId, int missionId);
    void ValiderMission(int joueurId, int missionId);  // marque terminée + ajoute les points
    List<Mission> GetMissions();                       // toutes les missions, triées par numéro
    bool EstDebloquee(int joueurId, int missionId);    // mission 1 toujours, sinon la précédente terminée
    bool EstTerminee(int joueurId, int missionId);
}

/// <summary>Noms des clés de session partagées.</summary>
public static class SessionKeys
{
    public const string JoueurId = "JoueurId";         // rempli par la Personne 3 à la connexion
    public const string Pseudo = "Pseudo";
    public const string MissionId = "MissionId";       // rempli par la Personne 2
    public const string DossierCourantId = "DossierCourantId";
}

/// <summary>Valeurs possibles de la colonne noeud.type.</summary>
public static class TypeNoeud
{
    public const string Dossier = "dossier";
    public const string Fichier = "fichier";
}
