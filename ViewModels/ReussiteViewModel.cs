using HackerTerminal.Models;

namespace HackerTerminal.ViewModels;

/// <summary>Une commande apprise pendant la mission, avec son explication.</summary>
public record CommandeApprise(string Nom, string Explication);

/// <summary>Données de la page "Mission réussie".</summary>
public class ReussiteViewModel
{
    public Mission Mission { get; set; } = null!;
    public int? SuivanteId { get; set; }

    public int Etoiles { get; set; }            // 3 = sans indice, 2 = 1 indice, 1 = plus
    public int IndicesUtilises { get; set; }
    public int NbCommandes { get; set; }
    public int XpGagne { get; set; }            // points - 20 par indice (minimum 10)
    public bool DejaGagne { get; set; }         // mission rejouée : XP déjà gagnés avant

    public int ScoreTotal { get; set; }
    public Rang Rang { get; set; } = null!;
    public Rang? RangSuivant { get; set; }
    public int PourcentageRang { get; set; }

    public List<CommandeApprise> CommandesApprises { get; set; } = new();
}
