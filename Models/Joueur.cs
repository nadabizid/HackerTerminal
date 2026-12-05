using System;
using System.Collections.Generic;

namespace HackerTerminal.Models;

public partial class Joueur
{
    public int Id { get; set; }

    public string Pseudo { get; set; } = null!;

    public string MotDePasse { get; set; } = null!;

    public int Score { get; set; }

    public DateTime DateInscription { get; set; }

    public virtual ICollection<HistoriqueCommande> HistoriqueCommandes { get; set; } = new List<HistoriqueCommande>();

    public virtual ICollection<Progression> Progressions { get; set; } = new List<Progression>();
}
