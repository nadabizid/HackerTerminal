namespace HackerTerminal.ViewModels;

/// <summary>Statistiques d'une mission pour le tableau de bord enseignant.</summary>
public class StatMission
{
    public int Numero { get; set; }
    public string Titre { get; set; } = "";
    public int Commencees { get; set; }
    public int Terminees { get; set; }
    public int TauxReussite { get; set; }        // en %
    public double MoyenneIndices { get; set; }
    public double MoyenneCommandes { get; set; }
}

/// <summary>Une commande et son nombre d'utilisations.</summary>
public record StatCommande(string Nom, int Nombre);

/// <summary>Une ligne du suivi des élèves.</summary>
public class SuiviEleve
{
    public string Pseudo { get; set; } = "";
    public int Score { get; set; }
    public Rang Rang { get; set; } = null!;
    public int MissionsTerminees { get; set; }
    public int Indices { get; set; }
    public int Commandes { get; set; }
    public DateTime? DerniereActivite { get; set; }
}

/// <summary>Données de la page /TableauBord.</summary>
public class TableauBordViewModel
{
    public int NbJoueurs { get; set; }
    public int NbMissions { get; set; }
    public int MissionsTerminees { get; set; }
    public int ProgressionsCommencees { get; set; }
    public int TauxReussite { get; set; }
    public int CommandesTapees { get; set; }
    public int IndicesUtilises { get; set; }

    public List<StatMission> ParMission { get; set; } = new();
    public StatMission? MissionDifficile { get; set; }
    public List<StatCommande> TopCommandes { get; set; } = new();
    public List<StatCommande> CommandesInconnues { get; set; } = new();
    public List<SuiviEleve> Eleves { get; set; } = new();
}
