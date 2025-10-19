-- =============================================
-- Script de création de la base de données
-- Système de Gestion Universitaire
-- =============================================

-- Création de la base de données
CREATE DATABASE IF NOT EXISTS `pySeance7TAHI` 
CHARACTER SET utf8mb4 
COLLATE utf8mb4_unicode_ci;

USE `pySeance7TAHI`;

-- =============================================
-- Table: Categories
-- =============================================
CREATE TABLE `Categories` (
    `CategorieId` int NOT NULL AUTO_INCREMENT,
    `CatCode` varchar(10) NOT NULL,
    `CatDesignation` varchar(50) NOT NULL,
    `CatDescription` varchar(50) DEFAULT NULL,
    `ModifDate` datetime(6) NOT NULL,
    `ModifUser` varchar(50) NOT NULL,
    PRIMARY KEY (`CategorieId`),
    UNIQUE KEY `IX_Categories_CatCode` (`CatCode`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =============================================
-- Table: Utilisateurs
-- =============================================
CREATE TABLE `Utilisateurs` (
    `UtilisateurId` varchar(255) NOT NULL,
    `UserLogin` varchar(10) NOT NULL,
    `UserPassword` varchar(10) NOT NULL,
    `UserName` varchar(40) NOT NULL,
    `UserSurname` varchar(50) NOT NULL,
    `UserPhotoUrl` varchar(150) NOT NULL,
    `ModifDate` datetime(6) NOT NULL,
    `ModifUser` varchar(40) NOT NULL,
    PRIMARY KEY (`UtilisateurId`),
    UNIQUE KEY `IX_Utilisateurs_UserLogin` (`UserLogin`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =============================================
-- Table: Filieres
-- =============================================
CREATE TABLE `Filieres` (
    `filiCode` varchar(10) NOT NULL,
    `filiDesignation` varchar(100) NOT NULL,
    `filiDescription` longtext,
    PRIMARY KEY (`filiCode`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =============================================
-- Table: ClassesNiveau
-- =============================================
CREATE TABLE `ClassesNiveau` (
    `classeCode` varchar(10) NOT NULL,
    `classeDesignation` varchar(100) NOT NULL,
    `filiCode` varchar(10) NOT NULL,
    `classeSallePrinci` varchar(50) DEFAULT NULL,
    `classeNomDelegue` varchar(50) DEFAULT NULL,
    `modifUser` varchar(50) DEFAULT NULL,
    `modifDate` datetime(6) DEFAULT NULL,
    PRIMARY KEY (`classeCode`),
    KEY `IX_ClassesNiveau_filiCode` (`filiCode`),
    CONSTRAINT `FK_ClassesNiveau_Filieres_filiCode` 
        FOREIGN KEY (`filiCode`) REFERENCES `Filieres` (`filiCode`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =============================================
-- Table: Etudiants
-- =============================================
CREATE TABLE `Etudiants` (
    `etuMatricule` varchar(10) NOT NULL,
    `etuClasseActuel` varchar(10) NOT NULL,
    `etuNom` varchar(50) NOT NULL,
    `etuPrenom` varchar(50) NOT NULL,
    `etuDateNaiss` datetime(6) NOT NULL,
    `etuPhotoFaciale` longtext,
    `etuEmail` varchar(255) DEFAULT NULL,
    `etuWhatsAppNum` varchar(20) DEFAULT NULL,
    `etuUrgenceNum` varchar(20) DEFAULT NULL,
    `etuMoyAnGen` double DEFAULT NULL,
    `etuSoldeCourantDu` decimal(18,2) DEFAULT NULL,
    `modifUser` varchar(50) DEFAULT NULL,
    `modifDate` datetime(6) DEFAULT NULL,
    PRIMARY KEY (`etuMatricule`),
    KEY `IX_Etudiants_etuClasseActuel` (`etuClasseActuel`),
    CONSTRAINT `FK_Etudiants_ClassesNiveau_etuClasseActuel` 
        FOREIGN KEY (`etuClasseActuel`) REFERENCES `ClassesNiveau` (`classeCode`) ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =============================================
-- Table: Enseignants
-- =============================================
CREATE TABLE `Enseignants` (
    `ensMatricule` varchar(10) NOT NULL,
    `ensNom` varchar(50) NOT NULL,
    `ensPrenom` varchar(50) NOT NULL,
    `ensEmail` varchar(255) DEFAULT NULL,
    `ensTelephone` varchar(20) DEFAULT NULL,
    `ensSpecialite` varchar(100) DEFAULT NULL,
    `ensGrade` varchar(50) DEFAULT NULL,
    `ensDateEmbauche` datetime(6) DEFAULT NULL,
    `ensActif` tinyint(1) NOT NULL DEFAULT 1,
    `modifUser` varchar(50) DEFAULT NULL,
    `modifDate` datetime(6) DEFAULT NULL,
    PRIMARY KEY (`ensMatricule`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =============================================
-- Table: Matieres
-- =============================================
CREATE TABLE `Matieres` (
    `matCode` varchar(10) NOT NULL,
    `matDesignation` varchar(100) NOT NULL,
    `matDescription` varchar(500) DEFAULT NULL,
    `matCoefficient` int NOT NULL DEFAULT 1,
    `matVolumeHoraire` int NOT NULL,
    `classeCode` varchar(10) DEFAULT NULL,
    `matActif` tinyint(1) NOT NULL DEFAULT 1,
    `modifUser` varchar(50) DEFAULT NULL,
    `modifDate` datetime(6) DEFAULT NULL,
    PRIMARY KEY (`matCode`),
    KEY `IX_Matieres_classeCode` (`classeCode`),
    CONSTRAINT `FK_Matieres_ClassesNiveau_classeCode` 
        FOREIGN KEY (`classeCode`) REFERENCES `ClassesNiveau` (`classeCode`) ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =============================================
-- Table: Inscriptions
-- =============================================
CREATE TABLE `Inscriptions` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `etuMatricule` varchar(10) NOT NULL,
    `classeCode` varchar(10) NOT NULL,
    `anAcadem` varchar(10) NOT NULL,
    `datelnscrip` datetime(6) NOT NULL,
    `TotalScolarite` decimal(18,2) NOT NULL,
    `totalRegle` decimal(18,2) NOT NULL,
    `modifUser` varchar(50) DEFAULT NULL,
    `modifDate` datetime(6) DEFAULT NULL,
    PRIMARY KEY (`Id`),
    KEY `IX_Inscriptions_classeCode` (`classeCode`),
    KEY `IX_Inscriptions_etuMatricule` (`etuMatricule`),
    CONSTRAINT `FK_Inscriptions_ClassesNiveau_classeCode` 
        FOREIGN KEY (`classeCode`) REFERENCES `ClassesNiveau` (`classeCode`) ON DELETE CASCADE,
    CONSTRAINT `FK_Inscriptions_Etudiants_etuMatricule` 
        FOREIGN KEY (`etuMatricule`) REFERENCES `Etudiants` (`etuMatricule`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =============================================
-- Table: Paiements
-- =============================================
CREATE TABLE `Paiements` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `inscription_id` int NOT NULL,
    `montant` decimal(18,2) NOT NULL,
    `type_paiement` varchar(20) DEFAULT NULL,
    `mode_paiement` varchar(20) DEFAULT NULL,
    `date_paiement` datetime(6) NOT NULL,
    `numero_recu` varchar(50) DEFAULT NULL,
    `banque` varchar(50) DEFAULT NULL,
    `reference_transaction` varchar(100) DEFAULT NULL,
    `statut` varchar(20) DEFAULT NULL,
    `observations` longtext,
    `date_creation` datetime(6) NOT NULL,
    PRIMARY KEY (`Id`),
    KEY `IX_Paiements_inscription_id` (`inscription_id`),
    CONSTRAINT `FK_Paiements_Inscriptions_inscription_id` 
        FOREIGN KEY (`inscription_id`) REFERENCES `Inscriptions` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =============================================
-- Table: Cours
-- =============================================
CREATE TABLE `Cours` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `matCode` varchar(10) NOT NULL,
    `ensMatricule` varchar(10) NOT NULL,
    `classeCode` varchar(10) NOT NULL,
    `dateCours` datetime(6) NOT NULL,
    `heureDebut` time(6) NOT NULL,
    `heureFin` time(6) NOT NULL,
    `salle` varchar(50) DEFAULT NULL,
    `contenuCours` varchar(500) DEFAULT NULL,
    `observations` varchar(500) DEFAULT NULL,
    `coursRealise` tinyint(1) NOT NULL DEFAULT 0,
    `modifUser` varchar(50) DEFAULT NULL,
    `modifDate` datetime(6) DEFAULT NULL,
    PRIMARY KEY (`Id`),
    KEY `IX_Cours_classeCode` (`classeCode`),
    KEY `IX_Cours_ensMatricule` (`ensMatricule`),
    KEY `IX_Cours_matCode` (`matCode`),
    CONSTRAINT `FK_Cours_ClassesNiveau_classeCode` 
        FOREIGN KEY (`classeCode`) REFERENCES `ClassesNiveau` (`classeCode`) ON DELETE CASCADE,
    CONSTRAINT `FK_Cours_Enseignants_ensMatricule` 
        FOREIGN KEY (`ensMatricule`) REFERENCES `Enseignants` (`ensMatricule`) ON DELETE CASCADE,
    CONSTRAINT `FK_Cours_Matieres_matCode` 
        FOREIGN KEY (`matCode`) REFERENCES `Matieres` (`matCode`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =============================================
-- Table: Absences
-- =============================================
CREATE TABLE `Absences` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `etuMatricule` varchar(10) NOT NULL,
    `coursId` int NOT NULL,
    `dateAbsence` datetime(6) NOT NULL,
    `typeAbsence` varchar(20) DEFAULT NULL,
    `motif` varchar(500) DEFAULT NULL,
    `justificatif` varchar(500) DEFAULT NULL,
    `absenceJustifiee` tinyint(1) NOT NULL DEFAULT 0,
    `modifUser` varchar(50) DEFAULT NULL,
    `modifDate` datetime(6) DEFAULT NULL,
    PRIMARY KEY (`Id`),
    KEY `IX_Absences_coursId` (`coursId`),
    KEY `IX_Absences_etuMatricule` (`etuMatricule`),
    CONSTRAINT `FK_Absences_Cours_coursId` 
        FOREIGN KEY (`coursId`) REFERENCES `Cours` (`Id`) ON DELETE CASCADE,
    CONSTRAINT `FK_Absences_Etudiants_etuMatricule` 
        FOREIGN KEY (`etuMatricule`) REFERENCES `Etudiants` (`etuMatricule`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =============================================
-- Table: Honoraires
-- =============================================
CREATE TABLE `Honoraires` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `ensMatricule` varchar(10) NOT NULL,
    `anAcadem` varchar(10) NOT NULL,
    `mois` int NOT NULL,
    `montantHeures` decimal(18,2) NOT NULL,
    `nombreHeures` int NOT NULL,
    `tauxHoraire` decimal(18,2) NOT NULL,
    `montantTotal` decimal(18,2) NOT NULL,
    `montantVerse` decimal(18,2) DEFAULT NULL,
    `dateVersement` datetime(6) DEFAULT NULL,
    `statut` varchar(20) DEFAULT NULL,
    `observations` varchar(500) DEFAULT NULL,
    `modifUser` varchar(50) DEFAULT NULL,
    `modifDate` datetime(6) DEFAULT NULL,
    PRIMARY KEY (`Id`),
    KEY `IX_Honoraires_ensMatricule` (`ensMatricule`),
    CONSTRAINT `FK_Honoraires_Enseignants_ensMatricule` 
        FOREIGN KEY (`ensMatricule`) REFERENCES `Enseignants` (`ensMatricule`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =============================================
-- Table: Evaluations
-- =============================================
CREATE TABLE `Evaluations` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `etuMatricule` varchar(10) NOT NULL,
    `matCode` varchar(10) NOT NULL,
    `ensMatricule` varchar(10) NOT NULL,
    `anAcadem` varchar(10) NOT NULL,
    `typeEvaluation` varchar(50) NOT NULL,
    `dateEvaluation` datetime(6) NOT NULL,
    `note` decimal(18,2) NOT NULL,
    `noteMax` decimal(18,2) NOT NULL DEFAULT 20.00,
    `commentaires` varchar(500) DEFAULT NULL,
    `noteDefinitive` tinyint(1) NOT NULL DEFAULT 0,
    `modifUser` varchar(50) DEFAULT NULL,
    `modifDate` datetime(6) DEFAULT NULL,
    PRIMARY KEY (`Id`),
    KEY `IX_Evaluations_ensMatricule` (`ensMatricule`),
    KEY `IX_Evaluations_etuMatricule` (`etuMatricule`),
    KEY `IX_Evaluations_matCode` (`matCode`),
    CONSTRAINT `FK_Evaluations_Enseignants_ensMatricule` 
        FOREIGN KEY (`ensMatricule`) REFERENCES `Enseignants` (`ensMatricule`) ON DELETE CASCADE,
    CONSTRAINT `FK_Evaluations_Etudiants_etuMatricule` 
        FOREIGN KEY (`etuMatricule`) REFERENCES `Etudiants` (`etuMatricule`) ON DELETE CASCADE,
    CONSTRAINT `FK_Evaluations_Matieres_matCode` 
        FOREIGN KEY (`matCode`) REFERENCES `Matieres` (`matCode`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =============================================
-- Table: Soutenances
-- =============================================
CREATE TABLE `Soutenances` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `etuMatricule` varchar(10) NOT NULL,
    `titreMemoire` varchar(100) NOT NULL,
    `descriptionMemoire` varchar(500) DEFAULT NULL,
    `dateSoutenance` datetime(6) NOT NULL,
    `heureDebut` time(6) NOT NULL,
    `heureFin` time(6) NOT NULL,
    `salle` varchar(50) DEFAULT NULL,
    `ensMatriculePresident` varchar(10) NOT NULL,
    `ensMatriculeRapporteur1` varchar(10) DEFAULT NULL,
    `ensMatriculeRapporteur2` varchar(10) DEFAULT NULL,
    `noteSoutenance` decimal(18,2) DEFAULT NULL,
    `noteMemoire` decimal(18,2) DEFAULT NULL,
    `noteFinale` decimal(18,2) DEFAULT NULL,
    `statut` varchar(20) DEFAULT NULL,
    `observations` varchar(500) DEFAULT NULL,
    `modifUser` varchar(50) DEFAULT NULL,
    `modifDate` datetime(6) DEFAULT NULL,
    PRIMARY KEY (`Id`),
    KEY `IX_Soutenances_ensMatriculePresident` (`ensMatriculePresident`),
    KEY `IX_Soutenances_ensMatriculeRapporteur1` (`ensMatriculeRapporteur1`),
    KEY `IX_Soutenances_ensMatriculeRapporteur2` (`ensMatriculeRapporteur2`),
    KEY `IX_Soutenances_etuMatricule` (`etuMatricule`),
    CONSTRAINT `FK_Soutenances_Enseignants_ensMatriculePresident` 
        FOREIGN KEY (`ensMatriculePresident`) REFERENCES `Enseignants` (`ensMatricule`) ON DELETE CASCADE,
    CONSTRAINT `FK_Soutenances_Enseignants_ensMatriculeRapporteur1` 
        FOREIGN KEY (`ensMatriculeRapporteur1`) REFERENCES `Enseignants` (`ensMatricule`) ON DELETE RESTRICT,
    CONSTRAINT `FK_Soutenances_Enseignants_ensMatriculeRapporteur2` 
        FOREIGN KEY (`ensMatriculeRapporteur2`) REFERENCES `Enseignants` (`ensMatricule`) ON DELETE RESTRICT,
    CONSTRAINT `FK_Soutenances_Etudiants_etuMatricule` 
        FOREIGN KEY (`etuMatricule`) REFERENCES `Etudiants` (`etuMatricule`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =============================================
-- Données de test (optionnel)
-- =============================================

-- Insertion de quelques filières
INSERT INTO `Filieres` (`filiCode`, `filiDesignation`, `filiDescription`) VALUES
('INFO', 'Informatique', 'Formation en développement et systèmes informatiques'),
('GEST', 'Gestion', 'Formation en gestion d\'entreprise et administration'),
('COMP', 'Comptabilité', 'Formation en comptabilité et finance');

-- Insertion de quelques classes
INSERT INTO `ClassesNiveau` (`classeCode`, `classeDesignation`, `filiCode`, `classeSallePrinci`, `classeNomDelegue`) VALUES
('INFO1', 'Informatique 1ère année', 'INFO', 'Salle A101', 'Dupont Jean'),
('INFO2', 'Informatique 2ème année', 'INFO', 'Salle A201', 'Martin Marie'),
('GEST1', 'Gestion 1ère année', 'GEST', 'Salle B101', 'Durand Pierre');

-- Insertion d'un utilisateur admin
INSERT INTO `Utilisateurs` (`UtilisateurId`, `UserLogin`, `UserPassword`, `UserName`, `UserSurname`, `UserPhotoUrl`, `ModifDate`, `ModifUser`) VALUES
('admin-001', 'admin', 'admin123', 'Administrateur', 'Système', '/images/admin.jpg', NOW(), 'System');

-- Insertion d'une catégorie
INSERT INTO `Categories` (`CatCode`, `CatDesignation`, `CatDescription`, `ModifDate`, `ModifUser`) VALUES
('ADMIN', 'Administrateur', 'Utilisateur administrateur du système', NOW(), 'System');

-- =============================================
-- Fin du script
-- =============================================
