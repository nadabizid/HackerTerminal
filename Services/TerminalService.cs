// =====================================================================
//  Moteur du terminal : implémente ITerminalService (Partie 1 : Eya)
//  Reçoit la ligne tapée, exécute la commande sur le faux système de
//  fichiers de la mission et renvoie un TerminalReponse.
// =====================================================================
using HackerTerminal.Contracts;
using HackerTerminal.Models;
using HackerTerminal.Services.Commandes;

namespace HackerTerminal.Services;

public class TerminalService : ITerminalService
{
    private readonly INoeudRepository _repo;

    // Les 10 commandes, rangées par nom (clé = Nom)
    private readonly Dictionary<string, ICommande> _commandes = new();

    public TerminalService(INoeudRepository repo)
    {
        _repo = repo;

        var liste = new List<ICommande>
        {
            new HelpCommande(_commandes), // help lit le dictionnaire une fois rempli
            new PwdCommande(),
            new LsCommande(),
            new CdCommande(),
            new CatCommande(),
            new GrepCommande(),
            new FindCommande(),
            new ClearCommande(),
            new HintCommande(),
            new SubmitCommande()
        };

        foreach (var c in liste)
            _commandes[c.Nom] = c;
    }

    public TerminalReponse Executer(string commande, int missionId, int dossierCourantId)
    {
        Noeud? dossier = null;

        try
        {
            // 1. Retrouver le dossier courant (sinon : racine de la mission)
            dossier = TrouverDossierCourant(missionId, dossierCourantId);

            if (dossier == null)
                return new TerminalReponse
                {
                    Sortie = "Erreur : cette mission ne contient aucun fichier.",
                    DossierCourantId = dossierCourantId,
                    Chemin = "/"
                };

            // 2. Découper la ligne. Ligne vide → sortie vide.
            var morceaux = (commande ?? "").Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            if (morceaux.Length == 0)
                return Finaliser(new TerminalReponse { Sortie = "" }, dossier);

            // 3. Chercher la commande (nom en minuscules)
            var nom = morceaux[0];
            if (!_commandes.TryGetValue(nom.ToLowerInvariant(), out var cmd))
                return Finaliser(new TerminalReponse
                {
                    Sortie = $"{nom} : commande introuvable. Tapez help pour la liste des commandes."
                }, dossier);

            // 4. Exécuter
            var contexte = new ContexteCommande
            {
                MissionId = missionId,
                DossierCourant = dossier,
                Repo = _repo
            };

            var reponse = cmd.Executer(morceaux.Skip(1).ToArray(), contexte)
                          ?? new TerminalReponse();

            // 5. Si la commande n'a pas changé de dossier, on garde le dossier actuel
            var dossierFinal = dossier;
            if (reponse.DossierCourantId != 0 && reponse.DossierCourantId != dossier.Id)
                dossierFinal = _repo.GetParId(reponse.DossierCourantId) ?? dossier;

            return Finaliser(reponse, dossierFinal);
        }
        catch (Exception)
        {
            // 7. Jamais de plantage : message lisible
            return new TerminalReponse
            {
                Sortie = "Erreur interne du terminal.",
                DossierCourantId = dossier?.Id ?? dossierCourantId,
                Chemin = CheminSansErreur(dossier)
            };
        }
    }

    // Le dossier courant s'il est valide (existe, est un dossier, même mission), sinon la racine
    private Noeud? TrouverDossierCourant(int missionId, int dossierCourantId)
    {
        if (dossierCourantId != 0)
        {
            var d = _repo.GetParId(dossierCourantId);
            if (d != null && d.MissionId == missionId && d.Type == TypeNoeud.Dossier)
                return d;
        }
        return _repo.GetRacine(missionId);
    }

    // 6. Toujours remplir DossierCourantId et Chemin avec le dossier final
    private TerminalReponse Finaliser(TerminalReponse reponse, Noeud dossierFinal)
    {
        reponse.Sortie ??= "";
        reponse.DossierCourantId = dossierFinal.Id;
        reponse.Chemin = CheminHelper.CheminComplet(dossierFinal, _repo);
        return reponse;
    }

    private string CheminSansErreur(Noeud? dossier)
    {
        try { return dossier == null ? "/" : CheminHelper.CheminComplet(dossier, _repo); }
        catch { return "/"; }
    }
}
