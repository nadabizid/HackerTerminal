// =====================================================================
//  clear : efface l'écran du terminal (Partie 1 : Eya)
// =====================================================================
using HackerTerminal.Contracts;

namespace HackerTerminal.Services.Commandes;

public class ClearCommande : ICommande
{
    public string Nom => "clear";
    public string Aide => "clear : efface l'écran";

    public TerminalReponse Executer(string[] args, ContexteCommande ctx)
    {
        return new TerminalReponse { Sortie = "", Effacer = true };
    }
}
