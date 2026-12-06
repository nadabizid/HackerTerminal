// =====================================================================
//  ls [-a] [dossier] : liste le contenu d'un dossier (Partie 1 : Eya)
// =====================================================================
using HackerTerminal.Contracts;

namespace HackerTerminal.Services.Commandes;

public class LsCommande : ICommande
{
    public string Nom => "ls";
    public string Aide => "ls [-a] [dossier] : liste le contenu d'un dossier (-a : affiche aussi les fichiers cachés)";

    public TerminalReponse Executer(string[] args, ContexteCommande ctx)
    {
        var (options, autres) = CheminHelper.SeparerOptions(args);
        bool toutAfficher = options.Contains('a');

        var cible = ctx.DossierCourant;

        if (autres.Count > 0)
        {
            var trouve = CheminHelper.Resoudre(autres[0], ctx.DossierCourant, ctx.Repo, ctx.MissionId);
            if (trouve == null)
                return new TerminalReponse { Sortie = $"ls: {autres[0]}: Aucun fichier ou dossier de ce type" };

            // ls sur un fichier : on affiche simplement son nom (comme sous Linux)
            if (trouve.Type != TypeNoeud.Dossier)
                return new TerminalReponse { Sortie = trouve.Nom };

            cible = trouve;
        }

        var noms = ctx.Repo.GetEnfants(cible.Id)
            .Where(n => toutAfficher || !n.Cache)
            .OrderBy(n => n.Nom, StringComparer.Ordinal)
            .Select(n => n.Type == TypeNoeud.Dossier ? n.Nom + "/" : n.Nom);

        return new TerminalReponse { Sortie = string.Join("  ", noms) };
    }
}
