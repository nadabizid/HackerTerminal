using HackerTerminal.Models;

namespace HackerTerminal.ViewModels;

/// <summary>État d'une mission pour le joueur connecté.</summary>
public enum EtatMission
{
    Verrouillee,
    Debloquee,
    Terminee
}

/// <summary>Une carte de mission affichée sur la page /Jeu.</summary>
public class MissionCarteViewModel
{
    public Mission Mission { get; set; } = null!;
    public EtatMission Etat { get; set; }
}
