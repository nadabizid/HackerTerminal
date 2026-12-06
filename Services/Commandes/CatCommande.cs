// =====================================================================
//  cat <fichier> : affiche le contenu d'un fichier (Partie 1 : Eya)
// =====================================================================
using HackerTerminal.Contracts;

namespace HackerTerminal.Services.Commandes;

public class CatCommande : ICommande
{
    public string Nom => "cat";
    public string Aide => "cat <fichier> : affiche le contenu d'un fichier";

    public TerminalReponse Executer(string[] args, ContexteCommande ctx)
    {
        if (args.Length == 0)
            return new TerminalReponse { Sortie = "cat: opérande manquant" };

        // Plusieurs fichiers possibles : cat a.txt b.txt
        var sorties = args.Select(chemin => Lire(chemin, ctx, out _));
        return new TerminalReponse { Sortie = string.Join("\n", sorties) };
    }

    /// <summary>
    /// Lit un fichier. Renvoie son contenu, ou le message d'erreur de cat.
    /// "ok" vaut false en cas d'erreur. Réutilisé par grep.
    /// </summary>
    public static string Lire(string chemin, ContexteCommande ctx, out bool ok, string prefixe = "cat")
    {
        ok = false;
        var noeud = CheminHelper.Resoudre(chemin, ctx.DossierCourant, ctx.Repo, ctx.MissionId);

        if (noeud == null)
            return $"{prefixe}: {chemin}: Aucun fichier ou dossier de ce type";

        if (noeud.Type == TypeNoeud.Dossier)
            return $"{prefixe}: {chemin}: Est un dossier";

        ok = true;
        return noeud.Contenu ?? "";
    }
}
