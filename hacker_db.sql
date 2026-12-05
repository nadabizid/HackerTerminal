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
