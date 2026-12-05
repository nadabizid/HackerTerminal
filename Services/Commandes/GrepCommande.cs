// =====================================================================
//  grep [-i] [-r] <motif> [fichier] : cherche du texte (Partie 1 : Eya)
// =====================================================================
using HackerTerminal.Contracts;
using HackerTerminal.Models;

namespace HackerTerminal.Services.Commandes;

public class GrepCommande : ICommande
{
    private const string Usage = "grep: usage : grep [-i] [-r] <motif> [fichier]";

    public string Nom => "grep";
    public string Aide => "grep [-i] [-r] <motif> [fichier] : affiche les lignes qui contiennent le motif (-i : ignore la casse, -r : cherche dans tous les fichiers)";

    public TerminalReponse Executer(string[] args, ContexteCommande ctx)
    {
        var (options, autres) = CheminHelper.SeparerOptions(args);
        bool ignorerCasse = options.Contains('i');
        bool recursif = options.Contains('r');

        if (autres.Count == 0)
            return new TerminalReponse { Sortie = Usage };

        var motif = EnleverGuillemets(autres[0]);
        var comparaison = ignorerCasse ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;

        if (recursif)
            return new TerminalReponse { Sortie = ChercherRecursif(motif, comparaison, autres, ctx) };

        // Sans -r, il faut un fichier
        if (autres.Count < 2)
            return new TerminalReponse { Sortie = Usage };

        var contenu = CatCommande.Lire(autres[1], ctx, out bool ok, "grep");
        if (!ok)
            return new TerminalReponse { Sortie = contenu }; // message d'erreur

        var lignes = Lignes(contenu).Where(l => l.Contains(motif, comparaison));
        return new TerminalReponse { Sortie = string.Join("\n", lignes) };
    }

    // grep -r : tous les fichiers sous le dossier courant (ou sous le chemin donné)
    private static string ChercherRecursif(string motif, StringComparison comparaison,
                                           List<string> autres, ContexteCommande ctx)
    {
        Noeud depart = ctx.DossierCourant;

        if (autres.Count >= 2)
        {
            var trouve = CheminHelper.Resoudre(autres[1], ctx.DossierCourant, ctx.Repo, ctx.MissionId);
            if (trouve == null)
                return $"grep: {autres[1]}: Aucun fichier ou dossier de ce type";
            depart = trouve;
        }

        // Si le départ est un fichier, on ne cherche que dans lui
        var fichiers = depart.Type == TypeNoeud.Dossier
            ? CheminHelper.Descendants(depart, ctx.Repo, ctx.MissionId)
                          .Where(n => n.Type == TypeNoeud.Fichier)
            : new[] { depart };

        var resultats =
            from f in fichiers
            let chemin = CheminHelper.CheminComplet(f, ctx.Repo)
            orderby chemin ascending
            from ligne in Lignes(f.Contenu ?? "")
            where ligne.Contains(motif, comparaison)
            select $"{chemin}: {ligne}";

        return string.Join("\n", resultats);
    }

    // Découpe un contenu en lignes (accepte \n et \r\n)
    private static IEnumerable<string> Lignes(string contenu) =>
        contenu.Replace("\r\n", "\n").Split('\n');

    // grep "ALERTE" fichier : on enlève les guillemets autour du motif
    private static string EnleverGuillemets(string s)
    {
        if (s.Length >= 2 && ((s[0] == '"' && s[^1] == '"') || (s[0] == '\'' && s[^1] == '\'')))
            return s.Substring(1, s.Length - 2);
        return s;
    }
}
