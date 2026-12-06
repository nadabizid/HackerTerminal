// =====================================================================
//  hint : affiche l'indice de la mission (Partie 1 : Eya)
// =====================================================================
using HackerTerminal.Contracts;

namespace HackerTerminal.Services.Commandes;

public class HintCommande : ICommande
{
    public string Nom => "hint";
    public string Aide => "hint : affiche un indice (coûte des points)";

    public TerminalReponse Executer(string[] args, ContexteCommande ctx)
    {
        var mission = ctx.Repo.GetMission(ctx.MissionId);

        // Pas d'indice : on ne le compte pas comme utilisé
        if (mission == null || string.IsNullOrWhiteSpace(mission.Indice))
            return new TerminalReponse { Sortie = "[INDICE] Aucun indice disponible pour cette mission." };

        return new TerminalReponse
        {
            Sortie = "[INDICE] " + mission.Indice,
            IndiceUtilise = true
        };
    }
}
