using HackerTerminal.Pedagogie;

namespace HackerTerminal.ViewModels;

/// <summary>Une fiche de la page "Mes commandes", avec son état pour le joueur.</summary>
public record FicheMemoAffichage(FicheMemo Fiche, bool Debloquee, string TitreMission);
