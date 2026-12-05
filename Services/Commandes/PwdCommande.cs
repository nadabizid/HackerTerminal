// =====================================================================
//  pwd : affiche le chemin du dossier courant (Partie 1 : Eya)
// =====================================================================
using HackerTerminal.Contracts;

namespace HackerTerminal.Services.Commandes;

public class PwdCommande : ICommande
{
    public string Nom => "pwd";
    public string Aide => "pwd : affiche le chemin du dossier courant";

    public TerminalReponse Executer(string[] args, ContexteCommande ctx)
    {
        return new TerminalReponse { Sortie = CheminHelper.CheminComplet(ctx.DossierCourant, ctx.Repo) };
    }
}
