// =====================================================================
//  Ce dont une commande a besoin pour s'exécuter (Partie 1 : Eya)
// =====================================================================
using HackerTerminal.Contracts;
using HackerTerminal.Models;

namespace HackerTerminal.Services.Commandes;

public class ContexteCommande
{
    /// <summary>La mission en cours.</summary>
    public int MissionId { get; set; }

    /// <summary>Le dossier où se trouve le joueur avant la commande.</summary>
    public Noeud DossierCourant { get; set; } = null!;

    /// <summary>Accès au faux système de fichiers de la mission.</summary>
    public INoeudRepository Repo { get; set; } = null!;
}
