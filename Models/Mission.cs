using System;
using System.Collections.Generic;

namespace HackerTerminal.Models;

public partial class Mission
{
    public int Id { get; set; }

    public int Numero { get; set; }

    public string Titre { get; set; } = null!;

    public string Histoire { get; set; } = null!;

    public string Objectif { get; set; } = null!;

    public string ReponseAttendue { get; set; } = null!;

    public string Indice { get; set; } = null!;

    public int Points { get; set; }

    public virtual ICollection<HistoriqueCommande> HistoriqueCommandes { get; set; } = new List<HistoriqueCommande>();

    public virtual ICollection<Noeud> Noeuds { get; set; } = new List<Noeud>();

    public virtual ICollection<Progression> Progressions { get; set; } = new List<Progression>();
}
