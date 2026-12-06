namespace HackerTerminal.ViewModels;

/// <summary>Un titre de rang débloqué à partir d'un certain nombre d'XP.</summary>
public record Rang(int XpMin, string Titre, string Icone);

/// <summary>
/// Titres de rang selon le score (XP) du joueur.
/// Le total possible avec les 12 missions est de 2040 XP.
/// </summary>
public static class Rangs
{
    public static readonly List<Rang> Liste = new()
    {
        new Rang(0,   "Script Kiddie", "🐣"),
        new Rang(250, "Apprenti",      "🔰"),
        new Rang(700, "Hacker",        "💻"),
        new Rang(1300, "Expert",        "🕶️"),
        new Rang(1800, "Légende",       "👑"),
    };

    /// <summary>Le rang correspondant à un score.</summary>
    public static Rang Pour(int score) =>
        Liste.Last(r => score >= r.XpMin);

    /// <summary>Le rang suivant, ou null si le joueur est au rang maximum.</summary>
    public static Rang? Suivant(int score) =>
        Liste.FirstOrDefault(r => r.XpMin > score);

    /// <summary>Progression (0 à 100) vers le rang suivant.</summary>
    public static int PourcentageVersSuivant(int score)
    {
        var actuel = Pour(score);
        var suivant = Suivant(score);
        if (suivant == null) return 100;
        return (score - actuel.XpMin) * 100 / (suivant.XpMin - actuel.XpMin);
    }
}
