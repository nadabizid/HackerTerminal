using System;
using System.Collections.Generic;

namespace HackerTerminal.Models;

public partial class Progression
{
    public int Id { get; set; }

    public int JoueurId { get; set; }

    public int MissionId { get; set; }

    public bool Terminee { get; set; }

    public int NbCommandes { get; set; }

    public int IndicesUtilises { get; set; }

    public DateTime? DateFin { get; set; }

    public virtual Joueur Joueur { get; set; } = null!;

    public virtual Mission Mission { get; set; } = null!;
}
