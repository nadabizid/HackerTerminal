// =====================================================================
//  find <nom> : cherche des fichiers et dossiers par nom (Partie 1 : Eya)
// =====================================================================
using System.Text.RegularExpressions;
using HackerTerminal.Contracts;
using HackerTerminal.Models;

namespace HackerTerminal.Services.Commandes;

public class FindCommande : ICommande
{
    private const string Usage = "find: usage : find <nom>";

    public string Nom => "find";
    public string Aide => "find <nom> : cherche les fichiers et dossiers par nom sous le dossier courant (* = joker, ex. find *.txt)";

    public TerminalReponse Executer(string[] args, ContexteCommande ctx)
    {
        // On accepte aussi la forme Linux "find -name motif" et "find <dossier> <motif>"
        var restants = args.Where(a => a != "-name").ToList();

        if (restants.Count == 0 || restants.Count > 2)
            return new TerminalReponse { Sortie = Usage };

        Noeud depart = ctx.DossierCourant;
        string motif = restants[^1];

        if (restants.Count == 2)
        {
            var trouve = CheminHelper.Resoudre(restants[0], ctx.DossierCourant, ctx.Repo, ctx.MissionId);
            if (trouve == null || trouve.Type != TypeNoeud.Dossier)
                return new TerminalReponse { Sortie = $"find: {restants[0]}: Aucun fichier ou dossier de ce type" };
            depart = trouve;
        }

        motif = motif.Trim('"', '\'');
        var regex = new Regex("^" + Regex.Escape(motif).Replace("\\*", ".*") + "$");

        var chemins = CheminHelper.Descendants(depart, ctx.Repo, ctx.MissionId)
            .Where(n => regex.IsMatch(n.Nom))
            .Select(n => CheminHelper.CheminComplet(n, ctx.Repo))
            .OrderBy(c => c, StringComparer.Ordinal);

        return new TerminalReponse { Sortie = string.Join("\n", chemins) };
    }
}
