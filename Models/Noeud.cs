using System;
using System.Collections.Generic;

namespace HackerTerminal.Models;

public partial class Noeud
{
    public int Id { get; set; }

    public int MissionId { get; set; }

    public int? ParentId { get; set; }

    public string Nom { get; set; } = null!;

    public string Type { get; set; } = null!;

    public string? Contenu { get; set; }

    public bool Cache { get; set; }

    public virtual ICollection<Noeud> InverseParent { get; set; } = new List<Noeud>();

    public virtual Mission Mission { get; set; } = null!;

    public virtual Noeud? Parent { get; set; }
}
