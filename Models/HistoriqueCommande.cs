using System;
using System.Collections.Generic;

namespace HackerTerminal.Models;

public partial class HistoriqueCommande
{
    public int Id { get; set; }

    public int JoueurId { get; set; }

    public int MissionId { get; set; }

    public string Commande { get; set; } = null!;

    public DateTime DateCommande { get; set; }

    public virtual Joueur Joueur { get; set; } = null!;

    public virtual Mission Mission { get; set; } = null!;
}
