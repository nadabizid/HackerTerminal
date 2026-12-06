namespace HackerTerminal.ViewModels;

/// <summary>Données du certificat de fin de parcours (/Jeu/Certificat).</summary>
public class CertificatViewModel
{
    public string Pseudo { get; set; } = "";
    public int Score { get; set; }
    public int ScoreMax { get; set; }
    public Rang Rang { get; set; } = null!;
    public DateTime DateObtention { get; set; }
    public List<string> Missions { get; set; } = new();
    public string Code { get; set; } = "";
}
