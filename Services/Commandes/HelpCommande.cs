// =====================================================================
//  help : liste toutes les commandes avec leur aide (Partie 1 : Eya)
// =====================================================================
using HackerTerminal.Contracts;

namespace HackerTerminal.Services.Commandes;

public class HelpCommande : ICommande
{
    // Le dictionnaire du TerminalService (rempli après la création de help)
    private readonly IReadOnlyDictionary<string, ICommande> _commandes;

    public HelpCommande(IReadOnlyDictionary<string, ICommande> commandes)
    {
        _commandes = commandes;
    }

    public string Nom => "help";
    public string Aide => "help : affiche la liste des commandes";

    public TerminalReponse Executer(string[] args, ContexteCommande ctx)
    {
        var lignes = _commandes.Values.Select(c => c.Aide);
        return new TerminalReponse { Sortie = string.Join("\n", lignes) };
    }
}
