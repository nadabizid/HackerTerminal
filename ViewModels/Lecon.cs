namespace HackerTerminal.ViewModels;

/// <summary>
/// Le texte d'une mission (colonne histoire) contient l'histoire, puis la leçon
/// après le marqueur 📘. Cette classe sépare les deux pour les afficher différemment.
/// </summary>
public class Lecon
{
    public string Histoire { get; private set; } = "";
    public string Titre { get; private set; } = "";
    public List<string> Lignes { get; private set; } = new();
    public bool Existe => Lignes.Count > 0 || Titre != "";

    public static Lecon Decouper(string? texte)
    {
        var lecon = new Lecon();
        texte ??= "";
        int i = texte.IndexOf("📘", StringComparison.Ordinal);
        if (i < 0)
        {
            lecon.Histoire = texte.Trim();
            return lecon;
        }

        lecon.Histoire = texte[..i].Trim();
        var lignes = texte[(i + "📘".Length)..]
            .Replace("\r", "")
            .Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(l => l.Trim())
            .Where(l => l != "")
            .ToList();

        if (lignes.Count > 0)
        {
            lecon.Titre = lignes[0];
            lecon.Lignes = lignes.Skip(1).Select(l => l.TrimStart('•').Trim()).ToList();
        }
        return lecon;
    }
}
