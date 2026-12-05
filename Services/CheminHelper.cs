// =====================================================================
//  Outils pour les chemins du faux système de fichiers (Partie 1 : Eya)
// =====================================================================
using HackerTerminal.Contracts;
using HackerTerminal.Models;

namespace HackerTerminal.Services;

public static class CheminHelper
{
    // Garde-fou contre une arborescence mal formée (boucle de parents)
    private const int ProfondeurMax = 1000;

    /// <summary>
    /// Trouve le nœud désigné par un chemin.
    /// Chemin absolu (commence par /) : départ à la racine. Sinon : départ au dossier courant.
    /// "." = rester, ".." = parent (à la racine, on reste à la racine),
    /// un nom = l'enfant qui porte ce nom (sensible à la casse).
    /// Renvoie null si une étape n'existe pas ou si on essaie d'entrer dans un fichier.
    /// </summary>
    public static Noeud? Resoudre(string chemin, Noeud courant, INoeudRepository repo, int missionId)
    {
        if (string.IsNullOrEmpty(chemin))
            return courant;

        Noeud? noeud = courant;

        if (chemin.StartsWith('/'))
        {
            noeud = repo.GetRacine(missionId);
            if (noeud == null) return null;
        }

        var etapes = chemin.Split('/', StringSplitOptions.RemoveEmptyEntries);

        foreach (var etape in etapes)
        {
            if (etape == ".")
                continue;

            if (etape == "..")
            {
                // À la racine, ".." reste à la racine
                if (noeud.ParentId != null)
                {
                    noeud = repo.GetParId(noeud.ParentId.Value);
                    if (noeud == null) return null;
                }
                continue;
            }

            // On ne peut pas entrer "dans" un fichier
            if (noeud.Type != TypeNoeud.Dossier)
                return null;

            noeud = repo.GetEnfants(noeud.Id)
                        .FirstOrDefault(n => string.Equals(n.Nom, etape, StringComparison.Ordinal));

            if (noeud == null)
                return null;
        }

        return noeud;
    }

    /// <summary>
    /// Calcule le chemin complet d'un nœud en remontant ses parents.
    /// Racine → "/". Sinon "/home/karim" (pas de / final).
    /// </summary>
    public static string CheminComplet(Noeud noeud, INoeudRepository repo)
    {
        var noms = new List<string>();
        Noeud? n = noeud;
        int garde = 0;

        while (n != null && n.ParentId != null && garde < ProfondeurMax)
        {
            noms.Add(n.Nom);
            n = repo.GetParId(n.ParentId.Value);
            garde++;
        }

        if (noms.Count == 0)
            return "/";

        noms.Reverse();
        return "/" + string.Join("/", noms);
    }

    /// <summary>
    /// Renvoie tous les descendants d'un dossier (enfants, petits-enfants, ...),
    /// en utilisant GetTousLesNoeuds et LINQ (on remonte les ParentId).
    /// </summary>
    public static List<Noeud> Descendants(Noeud dossier, INoeudRepository repo, int missionId)
    {
        var tous = repo.GetTousLesNoeuds(missionId);
        var parId = tous.GroupBy(n => n.Id).ToDictionary(g => g.Key, g => g.First());

        return tous.Where(n => n.Id != dossier.Id && EstSous(n, dossier.Id, parId)).ToList();
    }

    // Vrai si "noeud" se trouve (directement ou non) sous le dossier "ancetreId"
    private static bool EstSous(Noeud noeud, int ancetreId, Dictionary<int, Noeud> parId)
    {
        int? parent = noeud.ParentId;
        int garde = 0;

        while (parent != null && garde < ProfondeurMax)
        {
            if (parent.Value == ancetreId) return true;
            if (!parId.TryGetValue(parent.Value, out var p)) return false;
            parent = p.ParentId;
            garde++;
        }
        return false;
    }

    /// <summary>
    /// Sépare les options (-a, -i, -r, ou groupées comme -ri) des autres arguments.
    /// Renvoie les lettres d'options trouvées et les arguments restants.
    /// </summary>
    public static (HashSet<char> options, List<string> autres) SeparerOptions(string[] args)
    {
        var options = new HashSet<char>();
        var autres = new List<string>();

        foreach (var a in args)
        {
            if (a.Length > 1 && a[0] == '-')
                foreach (var c in a.Substring(1)) options.Add(c);
            else
                autres.Add(a);
        }
        return (options, autres);
    }
}
