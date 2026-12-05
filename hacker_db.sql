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
--  Données d'exemple : 1 joueur de test + la mission 1
--  (la personne 3 ajoutera les missions 2 à 5 sur le même modèle)
-- =====================================================================

-- Joueur de test (le mot de passe sera remplacé par un vrai hachage par la personne 3)
INSERT INTO joueur (id, pseudo, mot_de_passe) VALUES (1, 'test', 'test');

INSERT INTO mission (id, numero, titre, histoire, objectif, reponse_attendue, indice, points) VALUES
(1, 1, 'Premier accès',
 'Tu viens d''être recruté par le collectif Ombre. Ta première mission : t''introduire sur le serveur de la société CyberCorp. Un employé distrait aurait laissé son mot de passe quelque part dans ses fichiers...',
 'Trouve le mot de passe de l''employé Karim.',
 'soleil2026',
 'Utilise ls pour voir les fichiers, cd pour entrer dans un dossier et cat pour lire un fichier.',
 100);

-- Arborescence de la mission 1 :
-- /
-- ├── home/
-- │   └── karim/
-- │       ├── notes.txt
-- │       └── courses.txt
-- └── readme.txt
INSERT INTO noeud (id, mission_id, parent_id, nom, type, contenu, cache) VALUES
(1, 1, NULL, '/',           'dossier', NULL, 0),
(2, 1, 1,    'home',        'dossier', NULL, 0),
(3, 1, 2,    'karim',       'dossier', NULL, 0),
(4, 1, 3,    'notes.txt',   'fichier', 'Réunion lundi 9h.\nNe pas oublier : mot de passe = soleil2026', 0),
(5, 1, 3,    'courses.txt', 'fichier', 'Pain, lait, café.', 0),
(6, 1, 1,    'readme.txt',  'fichier', 'Serveur CyberCorp - accès réservé au personnel.', 0);

-- =====================================================================
--  Missions 2 à 5 (ajoutées par la personne 3)
--  Règle des identifiants : mission n -> id = n, nœuds de n*100 à n*100+99.
-- =====================================================================

-- ---------------------------------------------------------------------
-- Mission 2 : Le labyrinthe (150 points)
-- Le code est enfoui dans plusieurs niveaux de dossiers, avec de faux
-- dossiers pour perdre le joueur.
-- /var/backup/2026/decembre/code.txt
-- ---------------------------------------------------------------------
INSERT INTO mission (id, numero, titre, histoire, objectif, reponse_attendue, indice, points) VALUES
(2, 2, 'Le labyrinthe',
 'Le collectif Ombre a repéré une ancienne sauvegarde du serveur de CyberCorp. Le code d''accès au pare-feu y est caché, mais l''arborescence est un vrai labyrinthe : les techniciens ont multiplié les dossiers pour décourager les curieux. À toi de ne pas te perdre.',
 'Retrouve le code d''accès caché dans les sauvegardes du serveur.',
 'om3ga',
 'Explore les dossiers avec ls et cd. Pense à revenir en arrière avec cd .. et à vérifier où tu te trouves avec pwd.',
 150);

INSERT INTO noeud (id, mission_id, parent_id, nom, type, contenu, cache) VALUES
(200, 2, NULL, '/',            'dossier', NULL, 0),
(201, 2, 200,  'var',          'dossier', NULL, 0),
(202, 2, 201,  'backup',       'dossier', NULL, 0),
(203, 2, 202,  '2026',         'dossier', NULL, 0),
(204, 2, 203,  'decembre',     'dossier', NULL, 0),
(205, 2, 204,  'code.txt',     'fichier', 'CODE D''ACCES PAR-FEU : om3ga\nNe pas diffuser.', 0),
(206, 2, 201,  'temp',         'dossier', NULL, 0),
(207, 2, 206,  'faux.txt',     'fichier', 'Sauvegarde temporaire, rien d''important ici.', 0),
(208, 2, 200,  'home',         'dossier', NULL, 0),
(209, 2, 208,  'readme.txt',   'fichier', 'Bienvenue sur le serveur de sauvegarde de CyberCorp.', 0),
(210, 2, 203,  'janvier',      'dossier', NULL, 0),
(211, 2, 210,  'notes.txt',    'fichier', 'Anciennes sauvegardes de janvier, obsolètes.', 0);

-- ---------------------------------------------------------------------
-- Mission 3 : Fichier invisible (200 points)
-- Le mot de passe est dans un fichier caché (cache = 1, nom commençant
-- par un point) d'un dossier qui semble vide.
-- /home/alice/.secret
-- ---------------------------------------------------------------------
INSERT INTO mission (id, numero, titre, histoire, objectif, reponse_attendue, indice, points) VALUES
(3, 3, 'Fichier invisible',
 'La responsable de la sécurité de CyberCorp, Alice, est très prudente. Son dossier personnel paraît vide... trop vide. Ombre soupçonne qu''elle y a dissimulé un fichier que le terminal ne montre pas au premier regard.',
 'Débusque le mot de passe caché dans le dossier d''Alice.',
 'lune42',
 'Certains fichiers sont invisibles avec un simple ls. Essaie ls -a pour afficher les fichiers cachés.',
 200);

INSERT INTO noeud (id, mission_id, parent_id, nom, type, contenu, cache) VALUES
(300, 3, NULL, '/',            'dossier', NULL, 0),
(301, 3, 300,  'home',         'dossier', NULL, 0),
(302, 3, 301,  'alice',        'dossier', NULL, 0),
(303, 3, 302,  '.secret',      'fichier', 'mot de passe : lune42', 1),
(304, 3, 300,  'var',          'dossier', NULL, 0),
(305, 3, 304,  'motd.txt',     'fichier', 'mot de passe : faux123\n(ancien, inutilisé)', 0),
(306, 3, 300,  'readme.txt',   'fichier', 'Dossier personnel d''Alice - accès interdit.', 0);

-- ---------------------------------------------------------------------
-- Mission 4 : Aiguille dans une botte de foin (250 points)
-- Un dossier /logs avec plusieurs fichiers de journaux. Une seule ligne
-- contient ALERTE et l'adresse IP de l'intrus (la réponse).
-- ---------------------------------------------------------------------
INSERT INTO mission (id, numero, titre, histoire, objectif, reponse_attendue, indice, points) VALUES
(4, 4, 'Aiguille dans une botte de foin',
 'CyberCorp a détecté une intrusion, mais le pare-feu a noyé l''information dans des milliers de lignes de journaux. Quelque part dans les logs se trouve l''adresse IP de l''intrus. Ombre a besoin de cette adresse pour remonter sa trace.',
 'Trouve l''adresse IP de l''intrus dans les journaux du serveur.',
 '10.0.0.66',
 'Avec grep, cherche le mot ALERTE dans les fichiers de logs. L''option -r fouille tous les fichiers d''un dossier.',
 250);

INSERT INTO noeud (id, mission_id, parent_id, nom, type, contenu, cache) VALUES
(400, 4, NULL, '/',            'dossier', NULL, 0),
(401, 4, 400,  'logs',         'dossier', NULL, 0),
(402, 4, 401,  'lundi.log',    'fichier',
 '08:01 demarrage du serveur\n08:15 connexion utilisateur martin\n09:02 sauvegarde automatique\n09:40 connexion utilisateur sophie\n10:12 mise a jour effectuee\n11:00 deconnexion martin\n12:30 pause dejeuner\n13:10 reprise du service\n14:22 connexion utilisateur karim\n15:00 verification des disques\n16:45 fin de sauvegarde\n17:30 arret du serveur', 0),
(403, 4, 401,  'mardi.log',    'fichier',
 '08:00 demarrage du serveur\n08:20 connexion utilisateur alice\n09:05 connexion utilisateur bob\n10:30 rapport hebdomadaire\n11:15 connexion utilisateur martin\n12:00 verification securite\n13:20 sauvegarde incrementale\n14:00 connexion utilisateur sophie\n15:35 mise a jour antivirus\n16:10 deconnexion bob\n17:00 arret du serveur', 0),
(404, 4, 401,  'mercredi.log', 'fichier',
 '08:03 demarrage du serveur\n08:25 connexion utilisateur karim\n09:10 connexion utilisateur alice\n10:00 audit interne\n11:20 connexion utilisateur bob\n12:15 sauvegarde automatique\n13:00 reprise du service\n14:40 connexion utilisateur martin\n15:50 verification des journaux\n16:20 deconnexion alice\n17:05 arret du serveur', 0),
(405, 4, 401,  'jeudi.log',    'fichier',
 '08:02 demarrage du serveur\n08:18 connexion utilisateur sophie\n09:00 connexion utilisateur karim\n10:25 connexion utilisateur bob\n11:30 mise a jour du pare-feu\n12:20 sauvegarde automatique\n13:15 reprise du service\n14:05 connexion utilisateur alice\n15:15 verification securite\n16:40 deconnexion sophie\n17:10 arret du serveur', 0),
(406, 4, 401,  'vendredi.log', 'fichier',
 '08:01 demarrage du serveur\n08:22 connexion utilisateur martin\n09:12 connexion utilisateur alice\n10:18 connexion utilisateur bob\n11:05 rapport de fin de semaine\n12:10 sauvegarde automatique\n13:25 reprise du service\n14:30 connexion utilisateur karim\n15:40 verification des disques\n16:50 deconnexion martin\n17:15 arret du serveur', 0),
(407, 4, 401,  'samedi.log',   'fichier',
 '09:00 demarrage du serveur\n09:30 tache de maintenance\n10:15 sauvegarde complete\n11:00 verification des logs\n12:00 pause\n13:00 reprise de la maintenance\n14:00 nettoyage des disques\n15:30 verification finale\n16:30 arret du serveur', 0),
(408, 4, 401,  'dimanche.log', 'fichier',
 '09:05 demarrage du serveur\n09:40 tache planifiee\n10:20 sauvegarde hebdomadaire\n11:10 verification de securite\n12:30 pause\n13:30 reprise\n14:15 mise a jour du systeme\n15:45 verification finale\n16:45 arret du serveur', 0),
(409, 4, 401,  'systeme.log',  'fichier',
 '00:00 rotation des journaux\n01:00 tache cron nettoyage\n02:00 verification memoire\n03:00 sauvegarde base\n04:00 verification cpu\n05:00 tache cron rapport\n06:00 verification reseau\n07:00 preparation demarrage\n08:01 demarrage du serveur\n17:30 arret du serveur', 0),
(410, 4, 401,  'securite.log', 'fichier',
 '00:10 scan automatique\n01:20 aucune anomalie\n02:35 aucune anomalie\n03:50 connexion suspecte refusee\n05:05 aucune anomalie\n06:15 mise a jour des signatures\n07:25 aucune anomalie\n08:30 demarrage du service\n09:45 ALERTE intrusion depuis 10.0.0.66\n10:00 contre-mesures activees\n11:15 journal clos', 0),
(411, 4, 400,  'readme.txt',   'fichier', 'Journaux du serveur CyberCorp - 30 derniers jours.', 0);

-- ---------------------------------------------------------------------
-- Mission 5 : Le boss final (300 points)
-- Le fichier cle_finale.txt est caché dans une grande arborescence :
-- il faut find pour le trouver, puis grep dans le fichier pour en
-- extraire le code.
-- /opt/projet/secret/cle_finale.txt
-- ---------------------------------------------------------------------
INSERT INTO mission (id, numero, titre, histoire, objectif, reponse_attendue, indice, points) VALUES
(5, 5, 'Le boss final',
 'Nous y sommes. Ombre a infiltré le cœur du réseau de CyberCorp. La clef qui déverrouille tout le système est dissimulée quelque part dans une immense arborescence. Personne ne sait exactement où. C''est ta dernière épreuve avant de devenir un vrai hacker.',
 'Localise le fichier cle_finale.txt et extrais-en le code final.',
 'z4r0ck',
 'find permet de chercher un fichier par son nom dans toute l''arborescence. Une fois le fichier trouvé, grep en extrait la ligne utile.',
 300);

INSERT INTO noeud (id, mission_id, parent_id, nom, type, contenu, cache) VALUES
(500, 5, NULL, '/',             'dossier', NULL, 0),
(501, 5, 500,  'opt',           'dossier', NULL, 0),
(502, 5, 501,  'projet',        'dossier', NULL, 0),
(503, 5, 502,  'secret',        'dossier', NULL, 0),
(504, 5, 503,  'cle_finale.txt','fichier',
 'Ceci est la clef finale du systeme CyberCorp.\nAttention : ne pas divulguer.\nCLE FINAL : z4r0ck\nFin du fichier.', 0),
(505, 5, 502,  'src',           'dossier', NULL, 0),
(506, 5, 505,  'main.cs',       'fichier', 'Console.WriteLine("CyberCorp");', 0),
(507, 5, 500,  'home',          'dossier', NULL, 0),
(508, 5, 507,  'user',          'dossier', NULL, 0),
(509, 5, 508,  '.bashrc',       'fichier', 'export PATH=$PATH:/usr/bin', 1),
(510, 5, 500,  'var',           'dossier', NULL, 0),
(511, 5, 510,  'log',           'dossier', NULL, 0),
(512, 5, 511,  'faux.txt',      'fichier', 'CLE FINAL : faux000\nCeci est un leurre.', 0),
(513, 5, 500,  'readme.txt',    'fichier', 'Serveur central de CyberCorp - zone ultra sécurisée.', 0);