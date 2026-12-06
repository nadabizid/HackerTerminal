// =====================================================================
//  Interface commune à toutes les commandes du terminal (Partie 1 : Eya)
// =====================================================================
using HackerTerminal.Contracts;

namespace HackerTerminal.Services.Commandes;

public interface ICommande
{
    /// <summary>Nom tapé par le joueur, ex. "ls".</summary>
    string Nom { get; }

    /// <summary>Ligne d'aide affichée par "help".</summary>
    string Aide { get; }

    /// <summary>
    /// Exécute la commande.
    /// Si la commande ne change pas de dossier, elle laisse DossierCourantId à 0 :
    /// le TerminalService remettra alors le dossier actuel.
    /// </summary>
    /// <param name="args">Les arguments, sans le nom de la commande.</param>
    /// <param name="ctx">La mission, le dossier courant et le dépôt.</param>
    TerminalReponse Executer(string[] args, ContexteCommande ctx);
}
