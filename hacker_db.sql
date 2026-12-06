-- =====================================================================
--  Hacker Terminal : base de données hacker_db
--  À importer dans phpMyAdmin (onglet "Importer") ou à coller dans "SQL"
-- =====================================================================

DROP DATABASE IF EXISTS hacker_db;
CREATE DATABASE hacker_db CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;
USE hacker_db;

-- ---------------------------------------------------------------------
-- Joueurs
-- ---------------------------------------------------------------------
CREATE TABLE joueur (
    id               INT AUTO_INCREMENT PRIMARY KEY,
    pseudo           VARCHAR(50)  NOT NULL UNIQUE,
    mot_de_passe     VARCHAR(255) NOT NULL,          -- mot de passe haché
    score            INT          NOT NULL DEFAULT 0,
    date_inscription DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- ---------------------------------------------------------------------
-- Missions (une mission = un chapitre de l'histoire)
-- ---------------------------------------------------------------------
CREATE TABLE mission (
    id               INT AUTO_INCREMENT PRIMARY KEY,
    numero           INT          NOT NULL UNIQUE,   -- ordre des missions
    titre            VARCHAR(100) NOT NULL,
    histoire         TEXT         NOT NULL,          -- texte d'introduction
    objectif         VARCHAR(255) NOT NULL,          -- ce que le joueur doit trouver
    reponse_attendue VARCHAR(100) NOT NULL,          -- à taper avec : submit <réponse>
    indice           TEXT         NOT NULL,          -- affiché par la commande hint
    points           INT          NOT NULL DEFAULT 100
);

-- ---------------------------------------------------------------------
-- Faux système de fichiers : chaque nœud est un dossier ou un fichier.
-- parent_id = NULL  => c'est la racine "/" de la mission
-- ---------------------------------------------------------------------
CREATE TABLE noeud (
    id         INT AUTO_INCREMENT PRIMARY KEY,
    mission_id INT          NOT NULL,
    parent_id  INT          NULL,
    nom        VARCHAR(100) NOT NULL,
    type       VARCHAR(10)  NOT NULL,                -- 'dossier' ou 'fichier'
    contenu    TEXT         NULL,                    -- NULL pour un dossier
    cache      TINYINT(1)   NOT NULL DEFAULT 0,      -- 1 = visible seulement avec ls -a
    CONSTRAINT fk_noeud_mission FOREIGN KEY (mission_id) REFERENCES mission(id) ON DELETE CASCADE,
    CONSTRAINT fk_noeud_parent  FOREIGN KEY (parent_id)  REFERENCES noeud(id)   ON DELETE CASCADE,
    CONSTRAINT chk_noeud_type   CHECK (type IN ('dossier', 'fichier'))
);

-- ---------------------------------------------------------------------
-- Progression d'un joueur sur une mission
-- ---------------------------------------------------------------------
CREATE TABLE progression (
    id               INT AUTO_INCREMENT PRIMARY KEY,
    joueur_id        INT        NOT NULL,
    mission_id       INT        NOT NULL,
    terminee         TINYINT(1) NOT NULL DEFAULT 0,
    nb_commandes     INT        NOT NULL DEFAULT 0,
    indices_utilises INT        NOT NULL DEFAULT 0,
    date_fin         DATETIME   NULL,
    CONSTRAINT fk_prog_joueur  FOREIGN KEY (joueur_id)  REFERENCES joueur(id)  ON DELETE CASCADE,
    CONSTRAINT fk_prog_mission FOREIGN KEY (mission_id) REFERENCES mission(id) ON DELETE CASCADE,
    CONSTRAINT uq_prog UNIQUE (joueur_id, mission_id)
);

-- ---------------------------------------------------------------------
-- Historique de toutes les commandes tapées (statistiques)
-- ---------------------------------------------------------------------
CREATE TABLE historique_commande (
    id            INT AUTO_INCREMENT PRIMARY KEY,
    joueur_id     INT          NOT NULL,
    mission_id    INT          NOT NULL,
    commande      VARCHAR(255) NOT NULL,
    date_commande DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_hist_joueur  FOREIGN KEY (joueur_id)  REFERENCES joueur(id)  ON DELETE CASCADE,
    CONSTRAINT fk_hist_mission FOREIGN KEY (mission_id) REFERENCES mission(id) ON DELETE CASCADE
);


-- =====================================================================
--  Données : 12 missions pédagogiques (une notion nouvelle par mission)
--  Chaque mission n a des nœuds numérotés de n*100 à n*100+99
-- =====================================================================

-- Compte administrateur (enseignant) créé par défaut : pseudo admin / mot de passe Admin2026!
-- Le mot de passe est haché avec PasswordHasher (comme les comptes créés par l'inscription).
INSERT INTO joueur (id, pseudo, mot_de_passe) VALUES (1, 'admin', 'AQAAAAIAAYagAAAAEKLy2PrNyu0SCTVUmFIMpSFDvbfrE39Z3hLJ5MeV4G5q9qllingaZoFxPrCfRCJ9sg==');

-- ---------- Mission 1 : Connexion établie ----------
INSERT INTO mission (id, numero, titre, histoire, objectif, reponse_attendue, indice, points) VALUES
(1, 1, 'Connexion établie', 'Bienvenue dans le collectif Ombre, agent. Notre objectif : prouver que la société CyberCorp protège mal ses serveurs.\nTu viens d''obtenir ton premier accès. Avant tout, regarde autour de toi.\n\n📘 LEÇON : se repérer\n• pwd  → affiche le dossier où tu te trouves (« / » est la racine, le point de départ).\n• ls   → liste ce que contient le dossier.\n• cat <fichier> → affiche le contenu d''un fichier.\nExemple : cat bienvenue.txt', 'Lis le message de bienvenue et trouve le code d''activation.', 'DEBUT', 'Tape ls pour voir les fichiers, puis cat bienvenue.txt pour lire le message.', 50);
INSERT INTO noeud (id, mission_id, parent_id, nom, type, contenu, cache) VALUES
(100, 1, NULL, '/', 'dossier', NULL, 0),
(101, 1, 100, 'bienvenue.txt', 'fichier', 'Bienvenue sur le serveur CyberCorp.\nCe serveur est réservé au personnel.\nCode d''activation du compte invité : DEBUT', 0),
(102, 1, 100, 'regles.txt', 'fichier', '1. Ne jamais partager son mot de passe.\n2. Toujours fermer sa session.', 0);

-- ---------- Mission 2 : Premier accès ----------
INSERT INTO mission (id, numero, titre, histoire, objectif, reponse_attendue, indice, points) VALUES
(2, 2, 'Premier accès', 'Un employé distrait, Karim, aurait noté son mot de passe dans ses fichiers personnels.\nLes dossiers personnels sont rangés dans le dossier home.\n\n📘 LEÇON : entrer dans un dossier\n• cd <dossier> → entre dans un dossier (cd = change directory).\n• On peut descendre de plusieurs niveaux d''un coup : cd home/karim\n• Dans ls, les noms qui finissent par / sont des dossiers.', 'Trouve le mot de passe de l''employé Karim.', 'soleil2026', 'Fais cd home, puis ls pour voir les employés. Entre dans le dossier de Karim et lis ses fichiers avec cat.', 80);
INSERT INTO noeud (id, mission_id, parent_id, nom, type, contenu, cache) VALUES
(200, 2, NULL, '/', 'dossier', NULL, 0),
(201, 2, 200, 'home', 'dossier', NULL, 0),
(202, 2, 201, 'karim', 'dossier', NULL, 0),
(203, 2, 202, 'courses.txt', 'fichier', 'Pain, lait, café.', 0),
(204, 2, 202, 'notes.txt', 'fichier', 'Réunion lundi 9h.\nNe pas oublier : mot de passe = soleil2026', 0),
(205, 2, 201, 'sarah', 'dossier', NULL, 0),
(206, 2, 205, 'todo.txt', 'fichier', 'Préparer la présentation du trimestre.', 0),
(207, 2, 200, 'readme.txt', 'fichier', 'Serveur CyberCorp - accès réservé au personnel.', 0);

-- ---------- Mission 3 : Demi-tour ----------
INSERT INTO mission (id, numero, titre, histoire, objectif, reponse_attendue, indice, points) VALUES
(3, 3, 'Demi-tour', 'Le code du projet secret de CyberCorp est caché dans le dossier projets.\nMais attention : la première piste n''est pas la bonne, il faudra revenir sur tes pas.\n\n📘 LEÇON : remonter\n• cd ..  → remonte d''un niveau (vers le dossier parent).\n• cd     → (tout seul) retourne directement à la racine /.\n• Tape pwd si tu ne sais plus où tu es.', 'Trouve le code du projet secret.', 'B3TA-77', 'Commence par cd projets/alpha et lis l''indice. Ensuite, cd .. pour remonter, puis va dans beta.', 100);
INSERT INTO noeud (id, mission_id, parent_id, nom, type, contenu, cache) VALUES
(300, 3, NULL, '/', 'dossier', NULL, 0),
(301, 3, 300, 'lisezmoi.txt', 'fichier', 'Pour trouver le code, commence par le dossier projets/alpha.', 0),
(302, 3, 300, 'projets', 'dossier', NULL, 0),
(303, 3, 302, 'alpha', 'dossier', NULL, 0),
(304, 3, 303, 'indice.txt', 'fichier', 'Le code n''est pas ici.\nRemonte d''un niveau et va dans le dossier beta.', 0),
(305, 3, 302, 'beta', 'dossier', NULL, 0),
(306, 3, 305, 'code.txt', 'fichier', 'Code du projet secret : B3TA-77', 0),
(307, 3, 302, 'gamma', 'dossier', NULL, 0),
(308, 3, 307, 'vide.txt', 'fichier', 'Projet abandonné.', 0);

-- ---------- Mission 4 : Le labyrinthe ----------
INSERT INTO mission (id, numero, titre, histoire, objectif, reponse_attendue, indice, points) VALUES
(4, 4, 'Le labyrinthe', 'Les sauvegardes du serveur sont enfouies dans une arborescence profonde, avec de fausses pistes.\nLe code de sauvegarde de décembre 2026 s''y trouve.\n\n📘 LEÇON : les longs chemins et la touche Tab\n• Tu peux enchaîner les dossiers : cd var/backup/2026\n• Astuce de pro : tape le début d''un nom puis appuie sur Tab, le terminal le complète pour toi !\n• Perdu ? cd te ramène à la racine.', 'Trouve le code de la sauvegarde de décembre 2026.', 'om3ga', 'Va dans var, puis backup, puis l''année 2026, puis le mois de décembre. Utilise Tab pour aller plus vite.', 120);
INSERT INTO noeud (id, mission_id, parent_id, nom, type, contenu, cache) VALUES
(400, 4, NULL, '/', 'dossier', NULL, 0),
(401, 4, 400, 'tmp', 'dossier', NULL, 0),
(402, 4, 401, 'cache.txt', 'fichier', 'Fichier temporaire.', 0),
(403, 4, 400, 'var', 'dossier', NULL, 0),
(404, 4, 403, 'backup', 'dossier', NULL, 0),
(405, 4, 404, '2025', 'dossier', NULL, 0),
(406, 4, 405, 'note.txt', 'fichier', 'Rien ici, essaie l''année suivante.', 0),
(407, 4, 404, '2026', 'dossier', NULL, 0),
(408, 4, 407, 'decembre', 'dossier', NULL, 0),
(409, 4, 408, 'code.txt', 'fichier', 'Code de la sauvegarde de décembre : om3ga', 0),
(410, 4, 407, 'janvier', 'dossier', NULL, 0),
(411, 4, 410, 'note.txt', 'fichier', 'Pas encore de sauvegarde ce mois-ci.', 0),
(412, 4, 407, 'juin', 'dossier', NULL, 0),
(413, 4, 412, 'note.txt', 'fichier', 'Sauvegarde corrompue.', 0),
(414, 4, 403, 'log', 'dossier', NULL, 0),
(415, 4, 414, 'systeme.log', 'fichier', 'Démarrage du serveur : OK', 0);

-- ---------- Mission 5 : Raccourci ----------
INSERT INTO mission (id, numero, titre, histoire, objectif, reponse_attendue, indice, points) VALUES
(5, 5, 'Raccourci', 'Un mémo indique où se trouve la configuration du réseau Wi-Fi de CyberCorp.\nUn vrai hacker lit un fichier directement, sans perdre de temps à se déplacer.\n\n📘 LEÇON : les chemins absolus\n• Un chemin qui commence par / part de la racine : c''est un chemin absolu.\n• Tu peux lire un fichier sans y aller : cat /etc/config/reseau.conf\n• Un chemin sans / au début part du dossier où tu es : c''est un chemin relatif.', 'Trouve le mot de passe du Wi-Fi de CyberCorp.', 'R0UT3UR', 'Lis le mémo dans /home/invite, puis lis directement le fichier qu''il indique avec cat et son chemin complet.', 140);
INSERT INTO noeud (id, mission_id, parent_id, nom, type, contenu, cache) VALUES
(500, 5, NULL, '/', 'dossier', NULL, 0),
(501, 5, 500, 'etc', 'dossier', NULL, 0),
(502, 5, 501, 'config', 'dossier', NULL, 0),
(503, 5, 502, 'reseau.conf', 'fichier', '# Configuration réseau\npasserelle = 192.168.1.1\ndns = 8.8.8.8\nwifi_nom = CyberCorp-Interne\nwifi_mot_de_passe = R0UT3UR', 0),
(504, 5, 501, 'hosts', 'fichier', '127.0.0.1 localhost', 0),
(505, 5, 500, 'home', 'dossier', NULL, 0),
(506, 5, 505, 'invite', 'dossier', NULL, 0),
(507, 5, 506, 'memo.txt', 'fichier', 'La configuration réseau est dans le fichier /etc/config/reseau.conf', 0);

-- ---------- Mission 6 : Fichier invisible ----------
INSERT INTO mission (id, numero, titre, histoire, objectif, reponse_attendue, indice, points) VALUES
(6, 6, 'Fichier invisible', 'Alice, la directrice technique, prétend que son dossier est vide.\nPourtant, nos informateurs sont formels : elle y cache son mot de passe.\n\n📘 LEÇON : les fichiers cachés\n• Sous Linux, un fichier dont le nom commence par un point (.secret) est caché.\n• ls ne les montre pas. Pour les voir : ls -a (a = all, tout).\n• On les lit normalement : cat .secret', 'Trouve le mot de passe caché d''Alice.', 'LUNE42', 'Va dans home/alice et tape ls -a pour faire apparaître les fichiers cachés.', 160);
INSERT INTO noeud (id, mission_id, parent_id, nom, type, contenu, cache) VALUES
(600, 6, NULL, '/', 'dossier', NULL, 0),
(601, 6, 600, 'home', 'dossier', NULL, 0),
(602, 6, 601, 'alice', 'dossier', NULL, 0),
(603, 6, 602, '.config', 'fichier', 'theme = sombre', 1),
(604, 6, 602, '.secret', 'fichier', 'Mot de passe d''Alice : LUNE42', 1),
(605, 6, 602, 'photos', 'dossier', NULL, 0),
(606, 6, 601, 'bob', 'dossier', NULL, 0),
(607, 6, 606, 'vacances.txt', 'fichier', 'Départ le 20 juillet.', 0);

-- ---------- Mission 7 : Aiguille dans un fichier ----------
INSERT INTO mission (id, numero, titre, histoire, objectif, reponse_attendue, indice, points) VALUES
(7, 7, 'Aiguille dans un fichier', 'L''annuaire de CyberCorp contient tous les employés… et une erreur grave : quelqu''un y a écrit un mot de passe.\nLe fichier est long, le lire en entier prendrait trop de temps.\n\n📘 LEÇON : chercher un mot avec grep\n• grep <mot> <fichier> → affiche seulement les lignes qui contiennent ce mot.\n• Exemple : grep Comptable employes.txt\n• Attention, grep fait la différence entre majuscules et minuscules.', 'Trouve le mot de passe de l''administrateur dans l''annuaire.', 'CAFE2024', 'Va dans annuaire et tape grep Administrateur employes.txt (avec un A majuscule).', 180);
INSERT INTO noeud (id, mission_id, parent_id, nom, type, contenu, cache) VALUES
(700, 7, NULL, '/', 'dossier', NULL, 0),
(701, 7, 700, 'annuaire', 'dossier', NULL, 0),
(702, 7, 701, 'employes.txt', 'fichier', 'Amine Trabelsi - Comptable - poste 201\nSonia Gharbi - Ressources humaines - poste 202\nMehdi Jaziri - Commercial - poste 203\nLeila Mansour - Commerciale - poste 204\nKarim Haddad - Développeur - poste 205\nInes Bouaziz - Développeuse - poste 206\nWalid Chebbi - Technicien - poste 207\nRania Ayari - Designer - poste 208\nHatem Sassi - Juriste - poste 209\nNour Belhaj - Assistante - poste 210\nYassine Ben Ali - Administrateur - mot de passe : CAFE2024\nOlfa Riahi - Marketing - poste 212\nSami Kefi - Logistique - poste 213\nAsma Dridi - Qualité - poste 214\nFares Mejri - Support - poste 215\nDorra Zouari - Direction - poste 216\nBilel Hamdi - Stagiaire - poste 217\nSalma Jebali - Achats - poste 218', 0),
(703, 7, 701, 'lisezmoi.txt', 'fichier', 'Annuaire interne. Ne pas diffuser.', 0);

-- ---------- Mission 8 : Majuscules piégées ----------
INSERT INTO mission (id, numero, titre, histoire, objectif, reponse_attendue, indice, points) VALUES
(8, 8, 'Majuscules piégées', 'Nous avons intercepté une discussion entre deux employés. Un message urgent contient le code du coffre-fort.\nMais l''auteur écrit en criant… EN MAJUSCULES.\n\n📘 LEÇON : grep sans tenir compte des majuscules\n• grep urgent discussion.txt ne trouve pas « URGENT ».\n• Ajoute l''option -i (i = ignore case) : grep -i urgent discussion.txt\n• L''option -i trouve urgent, Urgent et URGENT.', 'Trouve le code du coffre dans le message urgent.', '4815', 'Dans le dossier messages, essaie grep urgent discussion.txt, puis grep -i urgent discussion.txt.', 200);
INSERT INTO noeud (id, mission_id, parent_id, nom, type, contenu, cache) VALUES
(800, 8, NULL, '/', 'dossier', NULL, 0),
(801, 8, 800, 'messages', 'dossier', NULL, 0),
(802, 8, 801, 'archive.txt', 'fichier', 'Ancienne discussion sans importance.', 0),
(803, 8, 801, 'discussion.txt', 'fichier', 'Sami : salut, tu viens à la réunion ?\nLeila : oui, j''arrive dans 5 minutes.\nSami : n''oublie pas le rapport.\nLeila : il n''est pas urgent, je le finis demain... enfin, pas vraiment urgent.\nSami : URGENT : le code du coffre est 4815, ne le donne à personne !\nLeila : d''accord, je note.\nSami : merci, à tout à l''heure.', 0);

-- ---------- Mission 9 : Les journaux ----------
INSERT INTO mission (id, numero, titre, histoire, objectif, reponse_attendue, indice, points) VALUES
(9, 9, 'Les journaux', 'Cette semaine, quelqu''un d''autre que nous s''est introduit sur le serveur ! Le pirate a laissé une trace dans l''un des journaux.\nIl y a un fichier de journal par jour : impossible de tous les ouvrir un par un.\n\n📘 LEÇON : chercher dans tous les fichiers\n• grep -r <mot> → cherche le mot dans TOUS les fichiers du dossier courant et de ses sous-dossiers (r = récursif).\n• Chaque résultat indique le fichier où il a été trouvé.\n• Exemple : cd logs puis grep -r ALERTE', 'Trouve l''adresse IP de l''intrus (le mot ALERTE apparaît dans les journaux).', '10.0.0.66', 'Va dans le dossier logs et tape grep -r ALERTE.', 220);
INSERT INTO noeud (id, mission_id, parent_id, nom, type, contenu, cache) VALUES
(900, 9, NULL, '/', 'dossier', NULL, 0),
(901, 9, 900, 'logs', 'dossier', NULL, 0),
(902, 9, 901, 'dimanche.log', 'fichier', '08:06 connexion de l''utilisateur karim depuis 10.0.0.16\n09:16 sauvegarde automatique terminée\n12:36 mise à jour du pare-feu\n18:46 déconnexion de l''utilisateur karim', 0),
(903, 9, 901, 'jeudi.log', 'fichier', '08:03 connexion de l''utilisateur karim depuis 10.0.0.13\n09:13 sauvegarde automatique terminée\n03:17 ALERTE intrusion détectée depuis l''adresse 10.0.0.66\n12:33 mise à jour du pare-feu\n18:43 déconnexion de l''utilisateur karim', 0),
(904, 9, 901, 'lundi.log', 'fichier', '08:00 connexion de l''utilisateur karim depuis 10.0.0.10\n09:10 sauvegarde automatique terminée\n12:30 mise à jour du pare-feu\n18:40 déconnexion de l''utilisateur karim', 0),
(905, 9, 901, 'mardi.log', 'fichier', '08:01 connexion de l''utilisateur karim depuis 10.0.0.11\n09:11 sauvegarde automatique terminée\n12:31 mise à jour du pare-feu\n18:41 déconnexion de l''utilisateur karim', 0),
(906, 9, 901, 'mercredi.log', 'fichier', '08:02 connexion de l''utilisateur karim depuis 10.0.0.12\n09:12 sauvegarde automatique terminée\n12:32 mise à jour du pare-feu\n18:42 déconnexion de l''utilisateur karim', 0),
(907, 9, 901, 'samedi.log', 'fichier', '08:05 connexion de l''utilisateur karim depuis 10.0.0.15\n09:15 sauvegarde automatique terminée\n12:35 mise à jour du pare-feu\n18:45 déconnexion de l''utilisateur karim', 0),
(908, 9, 901, 'vendredi.log', 'fichier', '08:04 connexion de l''utilisateur karim depuis 10.0.0.14\n09:14 sauvegarde automatique terminée\n12:34 mise à jour du pare-feu\n18:44 déconnexion de l''utilisateur karim', 0),
(909, 9, 900, 'readme.txt', 'fichier', 'Les journaux du serveur sont dans /logs.', 0);

-- ---------- Mission 10 : Où est-il ? ----------
INSERT INTO mission (id, numero, titre, histoire, objectif, reponse_attendue, indice, points) VALUES
(10, 10, 'Où est-il ?', 'Le plan secret de CyberCorp s''appelle plan_secret.txt. Il est quelque part sur le serveur, mais personne ne sait où.\nLe serveur contient beaucoup de dossiers : chercher à la main prendrait des heures.\n\n📘 LEÇON : retrouver un fichier avec find\n• find <nom> → cherche un fichier ou un dossier par son nom, dans le dossier courant et tous ses sous-dossiers.\n• Le résultat est le chemin complet du fichier.\n• Exemple : find plan_secret.txt, puis cat avec le chemin trouvé.', 'Trouve le fichier plan_secret.txt et lis le code du plan.', 'ORION', 'Depuis la racine, tape find plan_secret.txt, puis cat suivi du chemin affiché.', 240);
INSERT INTO noeud (id, mission_id, parent_id, nom, type, contenu, cache) VALUES
(1000, 10, NULL, '/', 'dossier', NULL, 0),
(1001, 10, 1000, 'home', 'dossier', NULL, 0),
(1002, 10, 1001, 'hamza', 'dossier', NULL, 0),
(1003, 10, 1002, 'musique', 'dossier', NULL, 0),
(1004, 10, 1003, 'playlist.txt', 'fichier', 'Liste de lecture', 0),
(1005, 10, 1001, 'nora', 'dossier', NULL, 0),
(1006, 10, 1005, 'notes.txt', 'fichier', 'Penser à arroser les plantes.', 0),
(1007, 10, 1000, 'opt', 'dossier', NULL, 0),
(1008, 10, 1007, 'outils', 'dossier', NULL, 0),
(1009, 10, 1008, 'aide.txt', 'fichier', 'Outils internes.', 0),
(1010, 10, 1000, 'srv', 'dossier', NULL, 0),
(1011, 10, 1010, 'mail', 'dossier', NULL, 0),
(1012, 10, 1011, 'boite.txt', 'fichier', 'Aucun nouveau message.', 0),
(1013, 10, 1010, 'web', 'dossier', NULL, 0),
(1014, 10, 1013, 'data', 'dossier', NULL, 0),
(1015, 10, 1014, 'archives', 'dossier', NULL, 0),
(1016, 10, 1015, '2023', 'dossier', NULL, 0),
(1017, 10, 1016, 'vieux.txt', 'fichier', 'Archives anciennes.', 0),
(1018, 10, 1015, '2024', 'dossier', NULL, 0),
(1019, 10, 1018, 'plan_secret.txt', 'fichier', 'Code du plan : ORION', 0),
(1020, 10, 1013, 'index.html', 'fichier', '<h1>CyberCorp</h1>', 0);

-- ---------- Mission 11 : Jokers ----------
INSERT INTO mission (id, numero, titre, histoire, objectif, reponse_attendue, indice, points) VALUES
(11, 11, 'Jokers', 'Le fichier qui ouvre la salle des serveurs est une clé numérique. On ne connaît pas son nom exact, seulement son extension : .key\nIl faut trouver tous les fichiers qui se terminent par .key.\n\n📘 LEÇON : le joker *\n• Dans find, l''étoile * remplace « n''importe quels caractères ».\n• find *.key → tous les fichiers qui se terminent par .key\n• find rapport* → tous les fichiers qui commencent par rapport', 'Trouve le fichier .key et lis le code d''accès à la salle des serveurs.', 'ZEBRE9', 'Depuis la racine, tape find *.key. Un seul fichier contient le code de la salle des serveurs : lis-les avec cat.', 250);
INSERT INTO noeud (id, mission_id, parent_id, nom, type, contenu, cache) VALUES
(1100, 11, NULL, '/', 'dossier', NULL, 0),
(1101, 11, 1100, 'doc', 'dossier', NULL, 0),
(1102, 11, 1101, 'rapport1.txt', 'fichier', 'Rapport du mois de mars.', 0),
(1103, 11, 1101, 'rapport2.txt', 'fichier', 'Rapport du mois d''avril.', 0),
(1104, 11, 1100, 'home', 'dossier', NULL, 0),
(1105, 11, 1104, 'kais', 'dossier', NULL, 0),
(1106, 11, 1105, 'cles', 'dossier', NULL, 0),
(1107, 11, 1106, 'salle_serveurs.key', 'fichier', 'Code d''accès à la salle des serveurs : ZEBRE9', 0),
(1108, 11, 1104, 'mariem', 'dossier', NULL, 0),
(1109, 11, 1108, 'cv.txt', 'fichier', 'Curriculum vitae de Mariem.', 0),
(1110, 11, 1100, 'systeme', 'dossier', NULL, 0),
(1111, 11, 1110, 'ancien.key', 'fichier', 'Clé expirée en 2023. Ne fonctionne plus.', 0),
(1112, 11, 1110, 'config.txt', 'fichier', 'Paramètres du système.', 0);

-- ---------- Mission 12 : Le boss final ----------
INSERT INTO mission (id, numero, titre, histoire, objectif, reponse_attendue, indice, points) VALUES
(12, 12, 'Le boss final', 'Dernière mission, agent. La clé finale de CyberCorp est dans un fichier nommé cle_finale.txt, rangé dans un dossier caché.\nLe fichier est rempli de données inutiles : seule la ligne qui commence par CLE compte.\nUtilise tout ce que tu as appris.\n\n📘 LEÇON : combiner les commandes\n• find retrouve le fichier, même dans un dossier caché.\n• cat ou grep te permettent de le lire ou d''y chercher une ligne.\n• Exemple : find cle_finale.txt, puis grep CLE suivi du chemin trouvé.', 'Trouve la clé finale dans le fichier cle_finale.txt.', 'z4r0ck', 'Tape find cle_finale.txt depuis la racine, puis grep CLE suivi du chemin complet du fichier.', 300);
INSERT INTO noeud (id, mission_id, parent_id, nom, type, contenu, cache) VALUES
(1200, 12, NULL, '/', 'dossier', NULL, 0),
(1201, 12, 1200, 'home', 'dossier', NULL, 0),
(1202, 12, 1201, 'leurre', 'dossier', NULL, 0),
(1203, 12, 1202, 'cle_finale.bak', 'fichier', 'Ancienne copie, la clé a changé.', 0),
(1204, 12, 1200, 'opt', 'dossier', NULL, 0),
(1205, 12, 1204, 'projet', 'dossier', NULL, 0),
(1206, 12, 1205, '.coffre', 'dossier', NULL, 1),
(1207, 12, 1206, 'cle_finale.txt', 'fichier', 'ligne 01 : données chiffrées 7919\nligne 02 : données chiffrées 5838\nligne 03 : données chiffrées 3757\nligne 04 : données chiffrées 1676\nligne 05 : données chiffrées 9595\nligne 06 : données chiffrées 7\nCLE=z4r0ck\n514\nligne 07 : données chiffrées 5433\nligne 08 : données chiffrées 3352\nligne 09 : données chiffrées 1271\nligne 10 : données chiffrées 9190\nligne 11 : données chiffrées 7109\nligne 12 : données chiffrées 5028\nligne 13 : données chiffrées 2947\nligne 14 : données chiffrées 0866\nligne 15 : données chiffrées 8785', 0),
(1208, 12, 1205, 'docs', 'dossier', NULL, 0),
(1209, 12, 1208, 'guide.txt', 'fichier', 'Guide du projet.', 0),
(1210, 12, 1200, 'readme.txt', 'fichier', 'La clé finale est cachée quelque part. Bonne chance.', 0);
