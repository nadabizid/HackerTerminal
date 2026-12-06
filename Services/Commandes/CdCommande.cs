// =====================================================================
//  cd [chemin] : change de dossier (Partie 1 : Eya)
// =====================================================================
using HackerTerminal.Contracts;

namespace HackerTerminal.Services.Commandes;

public class CdCommande : ICommande
{
    public string Nom => "cd";
    public string Aide => "cd [chemin] : change de dossier (cd .. : dossier parent, cd seul : racine)";

    public TerminalReponse Executer(string[] args, ContexteCommande ctx)
    {
        // Sans argument (ou "~") : retour à la racine
        if (args.Length == 0 || args[0] == "~")
        {
            var racine = ctx.Repo.GetRacine(ctx.MissionId) ?? ctx.DossierCourant;
            return new TerminalReponse { DossierCourantId = racine.Id };
        }

        var chemin = args[0];
        var cible = CheminHelper.Resoudre(chemin, ctx.DossierCourant, ctx.Repo, ctx.MissionId);

        if (cible == null)
            return new TerminalReponse { Sortie = $"cd: {chemin}: Aucun fichier ou dossier de ce type" };

        if (cible.Type != TypeNoeud.Dossier)
            return new TerminalReponse { Sortie = $"cd: {chemin}: N'est pas un dossier" };

        return new TerminalReponse { DossierCourantId = cible.Id };
    }
}
