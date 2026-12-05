
// =====================================================================
//  Tests unitaires du moteur du terminal (Partie 1 : Eya)
//  Lancer : dotnet test Tests\HackerTerminal.Tests
//  Arborescence de FakeNoeudRepository (mission 1) :
//    / (1)
//    ├── home/ (2)
//    │   └── karim/ (3)
//    │       ├── notes.txt (4)     "Réunion lundi 9h.\nNe pas oublier : mot de passe = soleil2026"
//    │       ├── courses.txt (5)   "Pain, lait, café."
//    │       └── .historique (7)   caché
//    └── readme.txt (6)
// =====================================================================
using HackerTerminal.Fakes;
using HackerTerminal.Services;

namespace HackerTerminal.Tests;

public class TerminalServiceTests
{
    private const int Mission = 1;
    private const int Racine = 1;
    private const int Home = 2;
    private const int Karim = 3;

    private readonly TerminalService _t = new(new FakeNoeudRepository());

    // ----------------------------------------------------------- général

    [Fact]
    public void Ligne_vide_renvoie_sortie_vide()
    {
        var r = _t.Executer("   ", Mission, Karim);
        Assert.Equal("", r.Sortie);
        Assert.Equal(Karim, r.DossierCourantId);
        Assert.Equal("/home/karim", r.Chemin);
    }

    [Fact]
    public void Commande_inconnue() =>
        Assert.Equal("toto : commande introuvable. Tapez help pour la liste des commandes.",
                     _t.Executer("toto", Mission, 0).Sortie);

    [Fact]
    public void Nom_de_commande_en_majuscules_accepte() =>
        Assert.Equal("/home", _t.Executer("PWD", Mission, Home).Sortie);

    [Fact]
    public void Dossier_0_donne_la_racine()
    {
        var r = _t.Executer("pwd", Mission, 0);
        Assert.Equal("/", r.Sortie);
        Assert.Equal(Racine, r.DossierCourantId);
        Assert.Equal("/", r.Chemin);
    }

    [Fact]
    public void Dossier_introuvable_donne_la_racine() =>
        Assert.Equal(Racine, _t.Executer("pwd", Mission, 999).DossierCourantId);

    [Fact]
    public void Dossier_qui_est_un_fichier_donne_la_racine() =>
        Assert.Equal(Racine, _t.Executer("pwd", Mission, 4).DossierCourantId);

    [Fact]
    public void Mission_sans_fichiers_ne_plante_pas()
    {
        var r = _t.Executer("ls", 2, 0);
        Assert.Contains("aucun fichier", r.Sortie);
        Assert.Equal("/", r.Chemin);
    }

    [Fact]
    public void Commande_qui_ne_change_pas_de_dossier_garde_le_dossier()
    {
        var r = _t.Executer("ls", Mission, Karim);
        Assert.Equal(Karim, r.DossierCourantId);
        Assert.Equal("/home/karim", r.Chemin);
    }

    [Fact]
    public void Commande_null_ne_plante_pas() =>
        Assert.Equal("", _t.Executer(null!, Mission, 0).Sortie);

    // ----------------------------------------------------------- help

    [Fact]
    public void Help_liste_les_10_commandes()
    {
        var lignes = _t.Executer("help", Mission, 0).Sortie.Split('\n');
        Assert.Equal(10, lignes.Length);
        foreach (var nom in new[] { "help", "pwd", "ls", "cd", "cat", "grep", "find", "clear", "hint", "submit" })
            Assert.Contains(lignes, l => l.StartsWith(nom));
    }

    // ----------------------------------------------------------- pwd

    [Fact]
    public void Pwd_a_la_racine() =>
        Assert.Equal("/", _t.Executer("pwd", Mission, Racine).Sortie);

    [Fact]
    public void Pwd_dans_karim() =>
        Assert.Equal("/home/karim", _t.Executer("pwd", Mission, Karim).Sortie);

    // ----------------------------------------------------------- ls

    [Fact]
    public void Ls_racine_dossiers_avec_slash_tries_par_nom() =>
        Assert.Equal("home/  readme.txt", _t.Executer("ls", Mission, Racine).Sortie);

    [Fact]
    public void Ls_masque_les_fichiers_caches() =>
        Assert.Equal("courses.txt  notes.txt", _t.Executer("ls", Mission, Karim).Sortie);

    [Fact]
    public void Ls_a_affiche_les_fichiers_caches() =>
        Assert.Equal(".historique  courses.txt  notes.txt", _t.Executer("ls -a", Mission, Karim).Sortie);

    [Fact]
    public void Ls_avec_un_dossier_en_argument() =>
        Assert.Equal("courses.txt  notes.txt", _t.Executer("ls home/karim", Mission, Racine).Sortie);

    [Fact]
    public void Ls_options_dans_n_importe_quel_ordre() =>
        Assert.Equal(".historique  courses.txt  notes.txt", _t.Executer("ls /home/karim -a", Mission, Racine).Sortie);

    [Fact]
    public void Ls_dossier_inexistant() =>
        Assert.Equal("ls: truc: Aucun fichier ou dossier de ce type", _t.Executer("ls truc", Mission, Racine).Sortie);

    [Fact]
    public void Ls_ne_change_pas_de_dossier() =>
        Assert.Equal(Racine, _t.Executer("ls home", Mission, Racine).DossierCourantId);

    // ----------------------------------------------------------- cd

    [Fact]
    public void Cd_puis_cat_affiche_le_mot_de_passe()
    {
        var r1 = _t.Executer("cd home/karim", Mission, 0);
        Assert.Equal("/home/karim", r1.Chemin);
        Assert.Equal(Karim, r1.DossierCourantId);
        Assert.Equal("", r1.Sortie);

        var r2 = _t.Executer("cat notes.txt", Mission, r1.DossierCourantId);
        Assert.Contains("soleil2026", r2.Sortie);
    }

    [Fact]
    public void Cd_sans_argument_va_a_la_racine()
    {
        var r = _t.Executer("cd", Mission, Karim);
        Assert.Equal(Racine, r.DossierCourantId);
        Assert.Equal("/", r.Chemin);
    }

    [Fact]
    public void Cd_point_point_remonte()
    {
        var r = _t.Executer("cd ..", Mission, Karim);
        Assert.Equal(Home, r.DossierCourantId);
        Assert.Equal("/home", r.Chemin);
    }

    [Fact]
    public void Cd_point_point_a_la_racine_reste_a_la_racine() =>
        Assert.Equal(Racine, _t.Executer("cd ..", Mission, Racine).DossierCourantId);

    [Fact]
    public void Cd_chemin_absolu() =>
        Assert.Equal("/home/karim", _t.Executer("cd /home/karim", Mission, Home).Chemin);

    [Fact]
    public void Cd_chemin_avec_point_et_point_point() =>
        Assert.Equal("/home/karim", _t.Executer("cd ./home/../home/karim/.", Mission, Racine).Chemin);

    [Fact]
    public void Cd_avec_slash_final() =>
        Assert.Equal("/home", _t.Executer("cd home/", Mission, Racine).Chemin);

    [Fact]
    public void Cd_dossier_inexistant_reste_sur_place()
    {
        var r = _t.Executer("cd secret", Mission, Home);
        Assert.Equal("cd: secret: Aucun fichier ou dossier de ce type", r.Sortie);
        Assert.Equal(Home, r.DossierCourantId);
    }

    [Fact]
    public void Cd_dans_un_fichier()
    {
        var r = _t.Executer("cd readme.txt", Mission, Racine);
        Assert.Equal("cd: readme.txt: N'est pas un dossier", r.Sortie);
        Assert.Equal(Racine, r.DossierCourantId);
    }

    [Fact]
    public void Cd_a_travers_un_fichier() =>
        Assert.Equal("cd: readme.txt/x: Aucun fichier ou dossier de ce type",
                     _t.Executer("cd readme.txt/x", Mission, Racine).Sortie);

    [Fact]
    public void Cd_respecte_la_casse() =>
        Assert.Contains("Aucun fichier", _t.Executer("cd HOME", Mission, Racine).Sortie);

    // ----------------------------------------------------------- cat

    [Fact]
    public void Cat_chemin_relatif() =>
        Assert.Equal("Serveur CyberCorp - accès réservé au personnel.", _t.Executer("cat readme.txt", Mission, Racine).Sortie);

    [Fact]
    public void Cat_chemin_absolu() =>
        Assert.Contains("soleil2026", _t.Executer("cat /home/karim/notes.txt", Mission, Home).Sortie);

    [Fact]
    public void Cat_chemin_avec_point_point() =>
        Assert.Equal("Serveur CyberCorp - accès réservé au personnel.", _t.Executer("cat ../../readme.txt", Mission, Karim).Sortie);

    [Fact]
    public void Cat_sans_argument() =>
        Assert.Equal("cat: opérande manquant", _t.Executer("cat", Mission, Racine).Sortie);

    [Fact]
    public void Cat_fichier_inexistant() =>
        Assert.Equal("cat: inexistant.txt: Aucun fichier ou dossier de ce type", _t.Executer("cat inexistant.txt", Mission, Racine).Sortie);

    [Fact]
    public void Cat_dossier() =>
        Assert.Equal("cat: home: Est un dossier", _t.Executer("cat home", Mission, Racine).Sortie);

    [Fact]
    public void Cat_fichier_cache() =>
        Assert.Equal("cat notes.txt", _t.Executer("cat .historique", Mission, Karim).Sortie);

    // ----------------------------------------------------------- grep

    [Fact]
    public void Grep_affiche_les_lignes_qui_contiennent_le_motif() =>
        Assert.Equal("Ne pas oublier : mot de passe = soleil2026", _t.Executer("grep passe notes.txt", Mission, Karim).Sortie);

    [Fact]
    public void Grep_sensible_a_la_casse() =>
        Assert.Equal("", _t.Executer("grep PASSE notes.txt", Mission, Karim).Sortie);

    [Fact]
    public void Grep_i_ignore_la_casse() =>
        Assert.Equal("Ne pas oublier : mot de passe = soleil2026", _t.Executer("grep -i PASSE notes.txt", Mission, Karim).Sortie);

    [Fact]
    public void Grep_rien_trouve_sortie_vide() =>
        Assert.Equal("", _t.Executer("grep zzz notes.txt", Mission, Karim).Sortie);

    [Fact]
    public void Grep_motif_entre_guillemets() =>
        Assert.Contains("soleil2026", _t.Executer("grep \"passe\" notes.txt", Mission, Karim).Sortie);

    [Fact]
    public void Grep_sans_argument_affiche_usage() =>
        Assert.Equal("grep: usage : grep [-i] [-r] <motif> [fichier]", _t.Executer("grep", Mission, Karim).Sortie);

    [Fact]
    public void Grep_sans_fichier_affiche_usage() =>
        Assert.Equal("grep: usage : grep [-i] [-r] <motif> [fichier]", _t.Executer("grep passe", Mission, Karim).Sortie);

    [Fact]
    public void Grep_fichier_inexistant() =>
        Assert.Equal("grep: x.txt: Aucun fichier ou dossier de ce type", _t.Executer("grep a x.txt", Mission, Karim).Sortie);

    [Fact]
    public void Grep_sur_un_dossier() =>
        Assert.Equal("grep: karim: Est un dossier", _t.Executer("grep a karim", Mission, Home).Sortie);

    [Fact]
    public void Grep_r_cherche_dans_tous_les_fichiers_avec_le_chemin() =>
        Assert.Equal("/home/karim/notes.txt: Ne pas oublier : mot de passe = soleil2026",
                     _t.Executer("grep -r soleil", Mission, Racine).Sortie);

    [Fact]
    public void Grep_r_seulement_sous_le_dossier_courant() =>
        Assert.Equal("", _t.Executer("grep -r CyberCorp", Mission, Home).Sortie);

    [Fact]
    public void Grep_r_plusieurs_fichiers_tries_par_chemin()
    {
        var sortie = _t.Executer("grep -r a", Mission, Karim).Sortie;
        var lignes = sortie.Split('\n');
        Assert.StartsWith("/home/karim/.historique: ", lignes[0]);
        Assert.Contains(lignes, l => l.StartsWith("/home/karim/courses.txt: "));
        Assert.Contains(lignes, l => l.StartsWith("/home/karim/notes.txt: "));
    }

    [Fact]
    public void Grep_options_groupees_et_dans_le_desordre()
    {
        var attendu = "/home/karim/notes.txt: Ne pas oublier : mot de passe = soleil2026";
        Assert.Equal(attendu, _t.Executer("grep -ri SOLEIL", Mission, Racine).Sortie);
        Assert.Equal(attendu, _t.Executer("grep SOLEIL -i -r", Mission, Racine).Sortie);
    }

    // ----------------------------------------------------------- find

    [Fact]
    public void Find_nom_exact() =>
        Assert.Equal("/home/karim/notes.txt", _t.Executer("find notes.txt", Mission, Racine).Sortie);

    [Fact]
    public void Find_avec_joker() =>
        Assert.Equal("/home/karim/courses.txt\n/home/karim/notes.txt\n/readme.txt",
                     _t.Executer("find *.txt", Mission, Racine).Sortie);

    [Fact]
    public void Find_joker_en_fin() =>
        Assert.Equal("/home/karim", _t.Executer("find kar*", Mission, Racine).Sortie);

    [Fact]
    public void Find_seulement_sous_le_dossier_courant() =>
        Assert.Equal("/home/karim/courses.txt\n/home/karim/notes.txt",
                     _t.Executer("find *.txt", Mission, Karim).Sortie);

    [Fact]
    public void Find_trouve_les_fichiers_caches() =>
        Assert.Equal("/home/karim/.historique", _t.Executer("find .hist*", Mission, Racine).Sortie);

    [Fact]
    public void Find_point_n_est_pas_un_joker() =>
        Assert.Equal("", _t.Executer("find notesXtxt", Mission, Racine).Sortie);

    [Fact]
    public void Find_aucun_resultat_sortie_vide() =>
        Assert.Equal("", _t.Executer("find secret*", Mission, Racine).Sortie);

    [Fact]
    public void Find_sans_argument_affiche_usage() =>
        Assert.Equal("find: usage : find <nom>", _t.Executer("find", Mission, Racine).Sortie);

    [Fact]
    public void Find_forme_linux_avec_name() =>
        Assert.Equal("/home/karim/notes.txt", _t.Executer("find -name notes.txt", Mission, Racine).Sortie);

    // ----------------------------------------------------------- clear

    [Fact]
    public void Clear_demande_d_effacer()
    {
        var r = _t.Executer("clear", Mission, Karim);
        Assert.True(r.Effacer);
        Assert.Equal("", r.Sortie);
        Assert.Equal(Karim, r.DossierCourantId);
    }

    // ----------------------------------------------------------- hint

    [Fact]
    public void Hint_affiche_l_indice()
    {
        var r = _t.Executer("hint", Mission, 0);
        Assert.StartsWith("[INDICE] ", r.Sortie);
        Assert.Contains("cat", r.Sortie);
        Assert.True(r.IndiceUtilise);
    }

    [Fact]
    public void Les_autres_commandes_n_utilisent_pas_d_indice() =>
        Assert.False(_t.Executer("ls", Mission, 0).IndiceUtilise);

    // ----------------------------------------------------------- submit

    [Fact]
    public void Submit_bonne_reponse()
    {
        var r = _t.Executer("submit soleil2026", Mission, Karim);
        Assert.Equal("ACCÈS AUTORISÉ. Mission réussie !", r.Sortie);
        Assert.True(r.MissionReussie);
    }

    [Fact]
    public void Submit_insensible_a_la_casse() =>
        Assert.True(_t.Executer("submit SOLEIL2026", Mission, 0).MissionReussie);

    [Fact]
    public void Submit_mauvaise_reponse()
    {
        var r = _t.Executer("submit mauvais", Mission, 0);
        Assert.Equal("ACCÈS REFUSÉ. Ce n'est pas la bonne réponse.", r.Sortie);
        Assert.False(r.MissionReussie);
    }

    [Fact]
    public void Submit_sans_argument() =>
        Assert.Equal("submit: usage : submit <réponse>", _t.Executer("submit", Mission, 0).Sortie);

    // ----------------------------------------------------------- arguments bizarres

    [Theory]
    [InlineData("ls ////")]
    [InlineData("cd ../../../..")]
    [InlineData("cat ./././")]
    [InlineData("grep -r")]
    [InlineData("grep -zz a notes.txt")]
    [InlineData("find ***")]
    [InlineData("find (a[b")]
    [InlineData("ls -")]
    [InlineData("submit      ")]
    [InlineData("\t\t")]
    public void Arguments_bizarres_ne_plantent_pas(string ligne)
    {
        var r = _t.Executer(ligne, Mission, Karim);
        Assert.NotNull(r.Sortie);
        Assert.DoesNotContain("Erreur interne", r.Sortie);
    }
}
