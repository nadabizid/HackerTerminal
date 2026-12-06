namespace HackerTerminal.Pedagogie;

// =====================================================================
//  Contenu pédagogique du parcours (guidage, indices, quiz, mémo).
//  Il complète les missions de la base : la clé est le NUMÉRO de mission.
//  Aucune modification de la base de données n'est nécessaire.
// =====================================================================

/// <summary>
/// Une étape du mode guidé : Bit affiche le texte, puis attend que le joueur
/// tape une commande qui correspond à <see cref="Commande"/> (expression régulière)
/// et/ou qu'il arrive dans le dossier <see cref="Chemin"/>.
/// </summary>
public record EtapeGuide(string Texte, string? Commande = null, string? Chemin = null);

/// <summary>Une question du mini-quiz de fin de mission.</summary>
public record QuestionQuiz(string Question, string[] Choix, int BonneReponse, string Explication);

/// <summary>Une fiche de la page "Mes commandes".</summary>
public record FicheMemo(string Commande, string Syntaxe, string Description, string Exemple, int Mission);

/// <summary>Tout le contenu pédagogique d'une mission.</summary>
public record MissionPedagogique(
    string MessageAccueil,          // premier message de Bit dans le terminal
    List<EtapeGuide> Guide,         // vide = mission en autonomie
    string[] Indices,               // 3 niveaux : piste, méthode, solution
    List<QuestionQuiz> Quiz);

public static class ContenuPedagogique
{
    public static MissionPedagogique? Pour(int numeroMission) =>
        Missions.TryGetValue(numeroMission, out var m) ? m : null;

    public static readonly Dictionary<int, MissionPedagogique> Missions = new()
    {
        [1] = new(
            "Bienvenue agent ! Je vais te guider pas à pas pour ta première mission.",
            new()
            {
                new("Commence par savoir où tu es : tape <b>pwd</b> puis Entrée.", Commande: @"^pwd$"),
                new("« / » est la <b>racine</b>, le point de départ. Regarde ce qu'il y a ici : tape <b>ls</b>.", Commande: @"^ls\b"),
                new("Deux fichiers ! Lis le message de bienvenue : <b>cat bienvenue.txt</b>.", Commande: @"^cat\s+bienvenue\.txt$"),
                new("Tu as trouvé le code d'activation ? Valide-le avec <b>submit</b> suivi du code.", Commande: @"^submit\s+\S")
            },
            new[]
            {
                "Commence par regarder ce qu'il y a dans le dossier où tu te trouves.",
                "La commande ls liste les fichiers, et cat affiche le contenu d'un fichier.",
                "Solution : cat bienvenue.txt, puis submit DEBUT"
            },
            new()
            {
                new("Quelle commande affiche le contenu d'un fichier ?", new[] { "ls", "cat", "pwd" }, 1,
                    "cat affiche le contenu d'un fichier. ls liste les fichiers d'un dossier, pwd affiche où tu es."),
                new("Que signifie « / » quand pwd l'affiche ?", new[] { "La racine, le point de départ", "Un fichier vide", "Une erreur" }, 0,
                    "« / » est la racine : le dossier qui contient tous les autres.")
            }),

        [2] = new(
            "Nouvelle notion : entrer dans un dossier avec cd. Je te guide encore un peu.",
            new()
            {
                new("Liste le contenu de la racine : <b>ls</b>.", Commande: @"^ls\b"),
                new("<b>home/</b> finit par / : c'est un dossier. Entre dedans : <b>cd home</b>.", Chemin: "/home"),
                new("Tu es dans /home (regarde l'invite). Qui travaille ici ? Tape <b>ls</b>.", Commande: @"^ls\b", Chemin: "/home"),
                new("Entre dans le dossier de Karim : <b>cd karim</b>.", Chemin: "/home/karim"),
                new("Liste ses fichiers, puis lis celui qui semble intéressant avec <b>cat</b>.", Commande: @"^cat\s+notes\.txt$"),
                new("Bien joué ! Valide le mot de passe avec <b>submit</b>.", Commande: @"^submit\s+\S")
            },
            new[]
            {
                "Les dossiers personnels des employés sont rangés dans home.",
                "Utilise cd pour entrer dans home, puis dans le dossier de Karim. Ensuite, lis ses fichiers.",
                "Solution : cd home/karim, puis cat notes.txt, puis submit soleil2026"
            },
            new()
            {
                new("Dans le résultat de ls, comment reconnaît-on un dossier ?", new[] { "Son nom finit par /", "Il est en majuscules", "Il commence par un point" }, 0,
                    "Dans ce terminal, ls ajoute un / à la fin des noms de dossiers."),
                new("Quelle commande entre dans le dossier docs ?", new[] { "cat docs", "cd docs", "ls docs" }, 1,
                    "cd docs entre dans le dossier. ls docs affiche son contenu sans y entrer, et cat ne lit que les fichiers.")
            }),

        [3] = new(
            "Aujourd'hui, tu apprends à revenir en arrière avec cd ..",
            new()
            {
                new("Lis d'abord le fichier <b>lisezmoi.txt</b> avec cat.", Commande: @"^cat\s+lisezmoi\.txt$"),
                new("Va dans projets/alpha en une seule commande : <b>cd projets/alpha</b>.", Chemin: "/projets/alpha"),
                new("Lis l'indice laissé ici : <b>cat indice.txt</b>.", Commande: @"^cat\s+indice\.txt$"),
                new("Il faut remonter d'un niveau : tape <b>cd ..</b> (avec un espace entre cd et ..).", Chemin: "/projets"),
                new("Te voilà dans /projets. Entre dans <b>beta</b> et lis le code.", Commande: @"^cat\s+.*code\.txt$"),
                new("Valide le code avec <b>submit</b>.", Commande: @"^submit\s+\S")
            },
            new[]
            {
                "Le fichier lisezmoi.txt te dit par où commencer.",
                "Après le dossier alpha, remonte d'un niveau avec cd .. puis va dans beta.",
                "Solution : cd projets/beta, puis cat code.txt, puis submit B3TA-77"
            },
            new()
            {
                new("Que fait cd .. ?", new[] { "Remonte au dossier parent", "Supprime le dossier", "Affiche les fichiers" }, 0,
                    "« .. » désigne le dossier parent : cd .. remonte d'un niveau."),
                new("Que fait cd tout seul, sans rien après ?", new[] { "Rien", "Retourne à la racine /", "Remonte d'un niveau" }, 1,
                    "Dans ce jeu, cd seul te ramène directement à la racine.")
            }),

        [4] = new(
            "Les chemins deviennent longs : je vais te montrer l'astuce de la touche Tab.",
            new()
            {
                new("Tape <b>cd v</b> puis appuie sur la touche <b>Tab</b> : le terminal complète tout seul ! Valide avec Entrée.", Chemin: "/var"),
                new("Continue jusqu'à <b>backup/2026</b>. Tab marche aussi pour les dossiers.", Chemin: "/var/backup/2026"),
                new("Quel mois nous intéresse ? Entre dans le bon dossier et lis le code.", Commande: @"^cat\s+.*code\.txt$"),
                new("Valide le code avec <b>submit</b>.", Commande: @"^submit\s+\S")
            },
            new[]
            {
                "Les sauvegardes sont rangées par année, puis par mois.",
                "Le chemin commence par var/backup. Utilise Tab pour compléter les noms.",
                "Solution : cat var/backup/2026/decembre/code.txt, puis submit om3ga"
            },
            new()
            {
                new("À quoi sert la touche Tab dans le terminal ?", new[] { "Compléter un nom de fichier ou de dossier", "Effacer la ligne", "Valider la commande" }, 0,
                    "Tab complète automatiquement les noms : plus rapide et sans faute de frappe."),
                new("Depuis la racine, quelle commande va dans var/backup/2026 ?", new[] { "cd var backup 2026", "cd var/backup/2026", @"cd var\backup\2026" }, 1,
                    @"Sous Linux, les dossiers d'un chemin sont séparés par / (et non par \ comme sous Windows).")
            }),

        [5] = new(
            "Nouvelle notion : les chemins absolus. Plus besoin de te déplacer !",
            new()
            {
                new("Lis le mémo sans bouger d'ici : <b>cat /home/invite/memo.txt</b>.", Commande: @"^cat\s+/home/invite/memo\.txt$"),
                new("Le mémo donne un chemin qui commence par / . Lis ce fichier directement avec <b>cat</b> suivi du chemin.", Commande: @"^cat\s+/etc/config/reseau\.conf$"),
                new("Trouve la ligne du mot de passe Wi-Fi et valide avec <b>submit</b>.", Commande: @"^submit\s+\S")
            },
            new[]
            {
                "Un mémo se trouve dans le dossier de l'invité.",
                "cat accepte un chemin complet qui commence par / : pas besoin de faire cd avant.",
                "Solution : cat /etc/config/reseau.conf, puis submit R0UT3UR"
            },
            new()
            {
                new("Un chemin qui commence par / est…", new[] { "absolu : il part de la racine", "relatif : il part du dossier courant", "invalide" }, 0,
                    "Un chemin absolu part toujours de la racine, peu importe où tu te trouves."),
                new("Tu es dans /home. Que fait cat /etc/hosts ?", new[] { "Une erreur, car tu n'es pas dans /etc", "Il affiche le fichier /etc/hosts", "Il va dans /etc" }, 1,
                    "Avec un chemin absolu, cat lit le fichier où qu'il soit.")
            }),

        [6] = new(
            "À partir de maintenant, je te guide moins : tu deviens autonome !",
            new()
            {
                new("Entre dans le dossier d'Alice : <b>home/alice</b>.", Chemin: "/home/alice"),
                new("Un simple ls montre seulement photos/… Relis la leçon : quelle option de ls montre les fichiers <b>cachés</b> ?", Commande: @"^ls\s+-a\b")
            },
            new[]
            {
                "Le dossier d'Alice semble vide… seulement en apparence.",
                "Les fichiers cachés commencent par un point. La commande ls a une option pour les afficher.",
                "Solution : cd home/alice, puis ls -a, puis cat .secret, puis submit LUNE42"
            },
            new()
            {
                new("Comment reconnaît-on un fichier caché sous Linux ?", new[] { "Son nom commence par un point", "Il finit par .cache", "Il est en majuscules" }, 0,
                    "Tout fichier dont le nom commence par un point est caché : .secret, .config…"),
                new("Quelle commande montre aussi les fichiers cachés ?", new[] { "ls -h", "ls -a", "cat -a" }, 1,
                    "ls -a (a = all) affiche tout, y compris les fichiers cachés.")
            }),

        [7] = new(
            "Le fichier de cette mission est long. Une nouvelle commande va t'aider : grep.",
            new()
            {
                new("Va dans le dossier <b>annuaire</b>. Au lieu de tout lire avec cat, essaie <b>grep</b> suivi d'un mot et du nom du fichier.", Commande: @"^grep\s")
            },
            new[]
            {
                "Ne lis pas tout le fichier : cherche seulement le poste qui t'intéresse.",
                "grep cherche un mot dans un fichier. Attention : il fait la différence entre majuscules et minuscules.",
                "Solution : grep Administrateur annuaire/employes.txt, puis submit CAFE2024"
            },
            new()
            {
                new("Que fait grep erreur journal.txt ?", new[] { "Affiche les lignes de journal.txt qui contiennent « erreur »", "Supprime les erreurs du fichier", "Compte les lignes du fichier" }, 0,
                    "grep affiche uniquement les lignes qui contiennent le mot cherché."),
                new("grep admin trouve-t-il le mot « Administrateur » ?", new[] { "Oui, toujours", "Non : grep fait la différence entre majuscules et minuscules", "Oui, si le fichier est court" }, 1,
                    "« admin » et « Admin » sont différents pour grep. La mission suivante t'apprend à ignorer les majuscules.")
            }),

        [8] = new(
            "Attention au piège des majuscules dans cette mission !",
            new()
            {
                new("Dans <b>messages</b>, essaie d'abord <b>grep urgent discussion.txt</b>… puis compare avec l'option <b>-i</b>.", Commande: @"^grep\s+-i\b")
            },
            new[]
            {
                "Le mot urgent apparaît sous plusieurs formes dans la discussion.",
                "grep a une option qui ignore la différence entre majuscules et minuscules.",
                "Solution : grep -i urgent messages/discussion.txt, puis submit 4815"
            },
            new()
            {
                new("Que fait l'option -i de grep ?", new[] { "Ignore la différence entre majuscules et minuscules", "Inverse le résultat", "Cherche dans les fichiers cachés" }, 0,
                    "-i = ignore case : urgent, Urgent et URGENT sont alors trouvés."),
                new("Quelle commande trouve « URGENT », « Urgent » et « urgent » ?", new[] { "grep urgent f.txt", "grep -i urgent f.txt", "grep URGENT f.txt" }, 1,
                    "Seul grep -i trouve toutes les écritures du mot.")
            }),

        [9] = new(
            "Mission en autonomie ! Relis la leçon si tu as besoin.",
            new(),
            new[]
            {
                "Il y a un journal par jour : il faut chercher dans tous les fichiers à la fois.",
                "grep -r cherche un mot dans tous les fichiers du dossier courant et de ses sous-dossiers.",
                "Solution : cd logs, puis grep -r ALERTE, puis submit 10.0.0.66"
            },
            new()
            {
                new("Que fait grep -r ALERTE ?", new[] { "Cherche ALERTE dans tous les fichiers du dossier et des sous-dossiers", "Cherche seulement dans le premier fichier", "Renomme les fichiers" }, 0,
                    "-r = récursif : grep parcourt tous les fichiers, même dans les sous-dossiers."),
                new("Pourquoi grep -r affiche-t-il un nom de fichier avant chaque ligne ?", new[] { "Pour savoir dans quel fichier le mot a été trouvé", "C'est une erreur", "Pour faire joli" }, 0,
                    "Comme on cherche dans plusieurs fichiers, il faut savoir d'où vient chaque ligne.")
            }),

        [10] = new(
            "Mission en autonomie ! Nouvelle commande à découvrir dans la leçon : find.",
            new(),
            new[]
            {
                "Tu connais le nom exact du fichier, mais pas son emplacement.",
                "find cherche un fichier par son nom dans tous les sous-dossiers, puis affiche son chemin.",
                "Solution : find plan_secret.txt, puis cat /srv/web/data/archives/2024/plan_secret.txt, puis submit ORION"
            },
            new()
            {
                new("À quoi sert find ?", new[] { "Retrouver un fichier par son nom", "Chercher un mot dans un fichier", "Afficher le dossier courant" }, 0,
                    "find cherche des noms de fichiers et de dossiers."),
                new("Quelle est la différence entre find et grep ?", new[] { "find cherche des noms de fichiers, grep cherche du texte dans les fichiers", "Il n'y en a aucune", "grep est plus rapide" }, 0,
                    "On les combine souvent : find pour trouver le fichier, grep pour chercher dedans.")
            }),

        [11] = new(
            "Mission en autonomie ! Attention, il y a un piège.",
            new(),
            new[]
            {
                "Tu ne connais que la fin du nom du fichier : .key",
                "Dans find, l'étoile * remplace n'importe quels caractères. Méfie-toi : il y a une fausse clé !",
                "Solution : find *.key, puis cat /home/kais/cles/salle_serveurs.key, puis submit ZEBRE9"
            },
            new()
            {
                new("Que trouve find *.txt ?", new[] { "Les fichiers dont le nom se termine par .txt", "Le fichier nommé exactement *.txt", "Les dossiers nommés txt" }, 0,
                    "L'étoile remplace n'importe quels caractères : tous les noms qui finissent par .txt."),
                new("Quel motif trouve rapport1.txt et rapport2.txt ?", new[] { "find rapport*", "find *rapport", "find rapport" }, 0,
                    "rapport* = tout ce qui commence par « rapport ».")
            }),

        [12] = new(
            "Dernière mission, en totale autonomie. Montre tout ce que tu as appris !",
            new(),
            new[]
            {
                "Le fichier est dans un dossier caché, mais find le trouve quand même.",
                "Une fois le fichier trouvé, inutile de tout lire : cherche la ligne qui commence par CLE.",
                "Solution : find cle_finale.txt, puis grep CLE /opt/projet/.coffre/cle_finale.txt, puis submit z4r0ck"
            },
            new()
            {
                new("Pour chercher un mot dans un fichier dont tu ne connais pas l'emplacement, tu fais…", new[] { "find pour trouver le fichier, puis grep pour chercher dedans", "grep, puis find", "cd dans tous les dossiers un par un" }, 0,
                    "find localise, grep extrait : c'est la combinaison des pros."),
                new("find voit-il les fichiers rangés dans un dossier caché ?", new[] { "Oui", "Non, jamais", "Seulement avec cat" }, 0,
                    "Contrairement à ls, find parcourt aussi les dossiers cachés.")
            }),
    };

    /// <summary>Les fiches de la page "Mes commandes", débloquées mission par mission.</summary>
    public static readonly List<FicheMemo> Memo = new()
    {
        new("help", "help", "Affiche la liste des commandes disponibles.", "help", 1),
        new("pwd", "pwd", "Affiche le dossier où tu te trouves (print working directory).", "pwd", 1),
        new("ls", "ls [dossier]", "Liste le contenu d'un dossier. Les dossiers finissent par /.", "ls", 1),
        new("cat", "cat <fichier>", "Affiche le contenu d'un fichier.", "cat bienvenue.txt", 1),
        new("submit", "submit <réponse>", "Valide ta réponse pour terminer la mission.", "submit DEBUT", 1),
        new("hint", "hint", "Donne un indice (3 niveaux, chacun coûte 20 XP).", "hint", 1),
        new("clear", "clear", "Efface l'écran du terminal (raccourci : Ctrl+L).", "clear", 1),
        new("cd", "cd <dossier>", "Entre dans un dossier. On peut enchaîner : cd a/b/c.", "cd home/karim", 2),
        new("cd ..", "cd ..", "Remonte au dossier parent. cd tout seul retourne à la racine.", "cd ..", 3),
        new("Tab", "début du nom + Tab", "Complète automatiquement un nom de fichier ou de dossier.", "cd v + Tab → cd var/", 4),
        new("Chemin absolu", "/dossier/fichier", "Un chemin qui commence par / part de la racine : on peut lire un fichier sans y aller.", "cat /etc/config/reseau.conf", 5),
        new("ls -a", "ls -a [dossier]", "Liste aussi les fichiers cachés (leur nom commence par un point).", "ls -a", 6),
        new("grep", "grep <mot> <fichier>", "Affiche les lignes d'un fichier qui contiennent un mot (sensible aux majuscules).", "grep Administrateur employes.txt", 7),
        new("grep -i", "grep -i <mot> <fichier>", "Comme grep, mais sans tenir compte des majuscules.", "grep -i urgent discussion.txt", 8),
        new("grep -r", "grep -r <mot>", "Cherche un mot dans tous les fichiers du dossier courant et des sous-dossiers.", "grep -r ALERTE", 9),
        new("find", "find <nom>", "Retrouve un fichier ou un dossier par son nom, dans tous les sous-dossiers.", "find plan_secret.txt", 10),
        new("find *", "find <motif*>", "L'étoile * remplace n'importe quels caractères.", "find *.key", 11),
    };
}
