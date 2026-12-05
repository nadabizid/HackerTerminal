// =====================================================================
//  FAUX moteur de terminal.
//  Sert à la Personne 2 en attendant le vrai TerminalService de la Personne 1.
//  Il reconnaît juste quelques mots pour tester l'interface.
// =====================================================================
using HackerTerminal.Contracts;

namespace HackerTerminal.Fakes;

public class FakeTerminalService : ITerminalService
{
    public TerminalReponse Executer(string commande, int missionId, int dossierCourantId)
    {
        var ligne = (commande ?? "").Trim();

        return ligne switch
        {
            "clear" => new TerminalReponse { Effacer = true, DossierCourantId = dossierCourantId },
            "hint" => new TerminalReponse
            {
                Sortie = "[INDICE] Ceci est un faux indice.",
                IndiceUtilise = true,
                DossierCourantId = dossierCourantId
            },
            "submit ok" => new TerminalReponse
            {
                Sortie = "ACCÈS AUTORISÉ. Mission réussie !",
                MissionReussie = true,
                DossierCourantId = dossierCourantId
            },
            _ => new TerminalReponse
            {
                Sortie = $"[FAKE] Commande reçue : {ligne}",
                DossierCourantId = dossierCourantId,
                Chemin = "/"
            }
        };
    }
}
