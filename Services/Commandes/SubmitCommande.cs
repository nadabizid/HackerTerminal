// =====================================================================
//  submit <réponse> : valide la réponse de la mission (Partie 1 : Eya)
// =====================================================================
using HackerTerminal.Contracts;

namespace HackerTerminal.Services.Commandes;

public class SubmitCommande : ICommande
{
    public string Nom => "submit";
    public string Aide => "submit <réponse> : valide ta réponse pour terminer la mission";

    public TerminalReponse Executer(string[] args, ContexteCommande ctx)
    {
        if (args.Length == 0)
            return new TerminalReponse { Sortie = "submit: usage : submit <réponse>" };

        var reponse = string.Join(" ", args).Trim();
        var attendue = ctx.Repo.GetMission(ctx.MissionId)?.ReponseAttendue?.Trim();

        bool juste = attendue != null
                     && string.Equals(reponse, attendue, StringComparison.OrdinalIgnoreCase);

        if (juste)
            return new TerminalReponse { Sortie = "ACCÈS AUTORISÉ. Mission réussie !", MissionReussie = true };

        return new TerminalReponse { Sortie = "ACCÈS REFUSÉ. Ce n'est pas la bonne réponse." };
    }
}
