-- ============================================================================
-- SCRIPT SQL COMPLET - BASE DE DONNÉES MAINTENANCEDB
-- Application de Gestion de Maintenance
-- ============================================================================
-- Ce script contient :
--   1. Création de la base de données
--   2. Création des tables avec toutes les contraintes (PRIMARY KEY, FOREIGN KEY, UNIQUE, CHECK, NOT NULL)
--   3. Création des index pour optimiser les performances
--   4. Création des utilisateurs SQL avec permissions sécurisées
--   5. Insertion des données d'exemple
--   6. Création des procédures stockées
--   7. Création des triggers pour automatisation et audit
-- ============================================================================

USE master;
GO

-- ============================================================================
-- PARTIE 1 : CRÉATION DE LA BASE DE DONNÉES
-- ============================================================================

-- Créer la base de données si elle n'existe pas
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'MaintenanceDB')
BEGIN
    CREATE DATABASE MaintenanceDB;
    PRINT 'Base de données MaintenanceDB créée avec succès.';
END
ELSE
BEGIN
    PRINT 'La base de données MaintenanceDB existe déjà.';
END
GO

USE MaintenanceDB;
GO

-- ============================================================================
-- PARTIE 2 : CRÉATION DES TABLES AVEC CONTRAINTES
-- ============================================================================

-- Table User (pour l'authentification avec gestion des rôles)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[User]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[User] (
        [Id] INT IDENTITY(1,1) PRIMARY KEY,
        [Username] NVARCHAR(100) NOT NULL UNIQUE,
        [PasswordHash] NVARCHAR(500) NOT NULL,
        [Email] NVARCHAR(200) NOT NULL,
        [Role] NVARCHAR(50) NOT NULL DEFAULT 'User',
        [IsActive] BIT NOT NULL DEFAULT 1,
        [CreatedAt] DATETIME NOT NULL DEFAULT GETDATE(),
        [LastLogin] DATETIME NULL,
        CONSTRAINT [CK_User_Role] CHECK ([Role] IN ('Admin', 'User')),
        CONSTRAINT [CK_User_Email] CHECK ([Email] LIKE '%@%.%')
    );
    
    -- Index pour optimiser les recherches par username et email
    CREATE INDEX [IX_User_Username] ON [dbo].[User]([Username]);
    CREATE INDEX [IX_User_Email] ON [dbo].[User]([Email]);
    
    PRINT 'Table User créée avec succès.';
END
ELSE
BEGIN
    PRINT 'La table User existe déjà.';
END
GO

-- Table Equipement avec contraintes renforcées
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Equipement]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Equipement] (
        [Id] INT IDENTITY(1,1) PRIMARY KEY,
        [Code] NVARCHAR(50) NOT NULL UNIQUE,
        [Nom] NVARCHAR(200) NOT NULL,
        [Marque] NVARCHAR(100),
        [Modele] NVARCHAR(100),
        [DateAchat] DATE,
        [Statut] NVARCHAR(50) NOT NULL DEFAULT 'Actif',
        CONSTRAINT [CK_Equipement_Code] CHECK (LEN([Code]) >= 3 AND LEN([Code]) <= 50),
        CONSTRAINT [CK_Equipement_Nom] CHECK (LEN([Nom]) >= 2 AND LEN([Nom]) <= 200),
        CONSTRAINT [CK_Equipement_DateAchat] CHECK ([DateAchat] IS NULL OR [DateAchat] <= GETDATE()),
        CONSTRAINT [CK_Equipement_Statut] CHECK ([Statut] IN ('Actif', 'Inactif', 'En maintenance', 'Hors service'))
    );
    
    -- Index pour optimiser les recherches par code et statut
    CREATE INDEX [IX_Equipement_Code] ON [dbo].[Equipement]([Code]);
    CREATE INDEX [IX_Equipement_Statut] ON [dbo].[Equipement]([Statut]);
    
    PRINT 'Table Equipement créée avec succès.';
END
ELSE
BEGIN
    PRINT 'La table Equipement existe déjà.';
END
GO

-- Table Technicien avec contraintes renforcées
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Technicien]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Technicien] (
        [Id] INT IDENTITY(1,1) PRIMARY KEY,
        [Matricule] NVARCHAR(50) NOT NULL UNIQUE,
        [Nom] NVARCHAR(100) NOT NULL,
        [Prenom] NVARCHAR(100) NOT NULL,
        [Email] NVARCHAR(200),
        [Telephone] NVARCHAR(50),
        [Specialite] NVARCHAR(200),
        [Statut] NVARCHAR(50) NOT NULL DEFAULT 'Actif',
        CONSTRAINT [CK_Technicien_Matricule] CHECK (LEN([Matricule]) >= 3 AND LEN([Matricule]) <= 50),
        CONSTRAINT [CK_Technicien_Nom] CHECK (LEN([Nom]) >= 2 AND LEN([Nom]) <= 100),
        CONSTRAINT [CK_Technicien_Prenom] CHECK (LEN([Prenom]) >= 2 AND LEN([Prenom]) <= 100),
        CONSTRAINT [CK_Technicien_Email] CHECK ([Email] IS NULL OR [Email] LIKE '%@%.%'),
        CONSTRAINT [CK_Technicien_Statut] CHECK ([Statut] IN ('Actif', 'Inactif', 'Congé', 'Retraité'))
    );
    
    -- Index pour optimiser les recherches par matricule et statut
    CREATE INDEX [IX_Technicien_Matricule] ON [dbo].[Technicien]([Matricule]);
    CREATE INDEX [IX_Technicien_Statut] ON [dbo].[Technicien]([Statut]);
    
    PRINT 'Table Technicien créée avec succès.';
END
ELSE
BEGIN
    PRINT 'La table Technicien existe déjà.';
END
GO

-- Table Maintenance avec contraintes renforcées et clés étrangères
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Maintenance]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Maintenance] (
        [Id] INT IDENTITY(1,1) PRIMARY KEY,
        [EquipementId] INT NOT NULL,
        [TechnicienId] INT,
        [TypeMaintenance] NVARCHAR(100) NOT NULL,
        [DateMaintenance] DATETIME NOT NULL,
        [Description] NVARCHAR(MAX) NOT NULL,
        [Cout] DECIMAL(18,2),
        [Statut] NVARCHAR(50) NOT NULL DEFAULT 'Planifiée',
        [DateFin] DATETIME,
        [Notes] NVARCHAR(MAX),
        CONSTRAINT [FK_Maintenance_Equipement] FOREIGN KEY ([EquipementId]) 
            REFERENCES [dbo].[Equipement]([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Maintenance_Technicien] FOREIGN KEY ([TechnicienId]) 
            REFERENCES [dbo].[Technicien]([Id]) ON DELETE SET NULL,
        CONSTRAINT [CK_Maintenance_TypeMaintenance] CHECK ([TypeMaintenance] IN ('Préventive', 'Corrective', 'Prédictive', 'Conditionnelle')),
        CONSTRAINT [CK_Maintenance_Statut] CHECK ([Statut] IN ('Planifiée', 'En cours', 'Terminée', 'Annulée')),
        CONSTRAINT [CK_Maintenance_Cout] CHECK ([Cout] IS NULL OR [Cout] >= 0),
        CONSTRAINT [CK_Maintenance_DateFin] CHECK ([DateFin] IS NULL OR [DateFin] >= [DateMaintenance]),
        CONSTRAINT [CK_Maintenance_DateMaintenance] CHECK ([DateMaintenance] >= DATEADD(YEAR, -10, GETDATE()) AND [DateMaintenance] <= DATEADD(YEAR, 1, GETDATE())),
        CONSTRAINT [CK_Maintenance_Description] CHECK (LEN([Description]) >= 10)
    );
    
    -- Index pour optimiser les recherches et jointures
    CREATE INDEX [IX_Maintenance_EquipementId] ON [dbo].[Maintenance]([EquipementId]);
    CREATE INDEX [IX_Maintenance_TechnicienId] ON [dbo].[Maintenance]([TechnicienId]);
    CREATE INDEX [IX_Maintenance_DateMaintenance] ON [dbo].[Maintenance]([DateMaintenance]);
    CREATE INDEX [IX_Maintenance_Statut] ON [dbo].[Maintenance]([Statut]);
    
    PRINT 'Table Maintenance créée avec succès.';
END
ELSE
BEGIN
    PRINT 'La table Maintenance existe déjà.';
END
GO

-- ============================================================================
-- PARTIE 3 : CRÉATION DES UTILISATEURS SQL ET PERMISSIONS
-- ============================================================================

USE master;
GO

-- Créer l'utilisateur SQL maint_app pour connexion sécurisée
IF NOT EXISTS (SELECT * FROM sys.server_principals WHERE name = 'maint_app')
BEGIN
    CREATE LOGIN maint_app WITH PASSWORD = 'MotDePasseFort#2025';
    PRINT 'Login maint_app créé avec succès.';
END
ELSE
BEGIN
    PRINT 'Le login maint_app existe déjà.';
END
GO

USE MaintenanceDB;
GO

-- Créer l'utilisateur SQL dans la base de données
IF NOT EXISTS (SELECT * FROM sys.database_principals WHERE name = 'maint_app')
BEGIN
    CREATE USER maint_app FOR LOGIN maint_app;
    ALTER ROLE db_datareader ADD MEMBER maint_app;
    ALTER ROLE db_datawriter ADD MEMBER maint_app;
    PRINT 'Utilisateur maint_app créé dans MaintenanceDB avec permissions de lecture/écriture.';
END
ELSE
BEGIN
    PRINT 'L''utilisateur maint_app existe déjà dans MaintenanceDB.';
END
GO

-- Accorder les permissions au groupe BUILTIN\Users (authentification Windows)
IF EXISTS (SELECT * FROM sys.server_principals WHERE name = 'BUILTIN\Users')
BEGIN
    IF NOT EXISTS (SELECT * FROM sys.database_principals WHERE name = 'BUILTIN\Users')
    BEGIN
        CREATE USER [BUILTIN\Users] FROM LOGIN [BUILTIN\Users];
        ALTER ROLE db_datareader ADD MEMBER [BUILTIN\Users];
        ALTER ROLE db_datawriter ADD MEMBER [BUILTIN\Users];
        PRINT 'Permissions accordées à BUILTIN\Users.';
    END
END
GO

-- ============================================================================
-- PARTIE 4 : INSERTION DES DONNÉES D'EXEMPLE
-- ============================================================================

-- Insérer des équipements d'exemple
IF NOT EXISTS (SELECT * FROM [dbo].[Equipement])
BEGIN
    INSERT INTO [dbo].[Equipement] (Code, Nom, Marque, Modele, DateAchat, Statut) VALUES
    ('EQ001', 'Ordinateur Portable Dell', 'Dell', 'Latitude 5520', '2023-01-15', 'Actif'),
    ('EQ002', 'Imprimante HP', 'HP', 'LaserJet Pro M404dn', '2023-03-20', 'Actif'),
    ('EQ003', 'Serveur IBM', 'IBM', 'System x3650', '2022-11-10', 'En maintenance');
    
    PRINT 'Données d''exemple insérées dans la table Equipement.';
END
GO

-- Insérer des techniciens d'exemple
IF NOT EXISTS (SELECT * FROM [dbo].[Technicien])
BEGIN
    INSERT INTO [dbo].[Technicien] (Matricule, Nom, Prenom, Email, Telephone, Specialite, Statut) VALUES
    ('TECH001', 'Dupont', 'Jean', 'jean.dupont@example.com', '+33 6 12 34 56 78', 'Informatique', 'Actif'),
    ('TECH002', 'Martin', 'Marie', 'marie.martin@example.com', '+33 6 98 76 54 32', 'Électronique', 'Actif'),
    ('TECH003', 'Bernard', 'Pierre', 'pierre.bernard@example.com', '+33 6 11 22 33 44', 'Mécanique', 'Actif');
    
    PRINT 'Données d''exemple insérées dans la table Technicien.';
END
GO

-- Insérer des maintenances d'exemple
IF NOT EXISTS (SELECT * FROM [dbo].[Maintenance])
BEGIN
    INSERT INTO [dbo].[Maintenance] (EquipementId, TechnicienId, TypeMaintenance, DateMaintenance, Description, Cout, Statut) VALUES
    (1, 1, 'Préventive', '2024-01-15 10:00:00', 'Nettoyage et vérification générale de l''équipement', 50.00, 'Terminée'),
    (2, 2, 'Corrective', '2024-02-01 14:30:00', 'Remplacement du tambour de l''imprimante', 120.00, 'En cours'),
    (3, 3, 'Prédictive', '2024-02-10 09:00:00', 'Analyse des performances du serveur', 200.00, 'Planifiée');
    
    PRINT 'Données d''exemple insérées dans la table Maintenance.';
END
GO

-- Créer les utilisateurs par défaut pour l'authentification
-- Hash SHA256 en Base64 pour 'admin123': jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=
IF NOT EXISTS (SELECT * FROM [dbo].[User] WHERE Username = 'admin')
BEGIN
    INSERT INTO [dbo].[User] (Username, PasswordHash, Email, Role, IsActive, CreatedAt)
    VALUES ('admin', 'jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=', 'admin@maintenanceapp.com', 'Admin', 1, GETDATE());
    PRINT 'Utilisateur admin créé (mot de passe: admin123).';
END
GO

-- Hash SHA256 en Base64 pour 'user123': CgQblkLKpKMbrDVn4Lbm/ZEAeH2yq0M9lvbdF4q/zpA=
IF NOT EXISTS (SELECT * FROM [dbo].[User] WHERE Username = 'user')
BEGIN
    INSERT INTO [dbo].[User] (Username, PasswordHash, Email, Role, IsActive, CreatedAt)
    VALUES ('user', 'CgQblkLKpKMbrDVn4Lbm/ZEAeH2yq0M9lvbdF4q/zpA=', 'user@maintenanceapp.com', 'User', 1, GETDATE());
    PRINT 'Utilisateur user créé (mot de passe: user123).';
END
GO

-- ============================================================================
-- PARTIE 5 : CRÉATION DES PROCÉDURES STOCKÉES
-- ============================================================================

-- 1. Procédure pour obtenir les statistiques de maintenance
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_GetMaintenanceStatistics]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[sp_GetMaintenanceStatistics];
GO

CREATE PROCEDURE [dbo].[sp_GetMaintenanceStatistics]
    @StartDate DATETIME = NULL,
    @EndDate DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    IF @StartDate IS NULL SET @StartDate = DATEADD(MONTH, -6, GETDATE());
    IF @EndDate IS NULL SET @EndDate = GETDATE();
    
    SELECT 
        COUNT(*) AS TotalMaintenances,
        SUM(CASE WHEN Statut = 'Terminée' THEN 1 ELSE 0 END) AS MaintenancesTerminees,
        SUM(CASE WHEN Statut = 'En cours' THEN 1 ELSE 0 END) AS MaintenancesEnCours,
        SUM(CASE WHEN Statut = 'Planifiée' THEN 1 ELSE 0 END) AS MaintenancesPlanifiees,
        SUM(ISNULL(Cout, 0)) AS TotalCout,
        AVG(ISNULL(Cout, 0)) AS MoyenneCout
    FROM Maintenance
    WHERE DateMaintenance BETWEEN @StartDate AND @EndDate;
END
GO

-- 2. Procédure pour obtenir les maintenances par équipement
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_GetMaintenancesByEquipement]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[sp_GetMaintenancesByEquipement];
GO

CREATE PROCEDURE [dbo].[sp_GetMaintenancesByEquipement]
    @EquipementId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        m.Id,
        m.EquipementId,
        m.TechnicienId,
        m.TypeMaintenance,
        m.DateMaintenance,
        m.Description,
        m.Cout,
        m.Statut,
        m.DateFin,
        m.Notes,
        e.Nom AS EquipementNom,
        t.Nom + ' ' + t.Prenom AS TechnicienNom
    FROM Maintenance m
    INNER JOIN Equipement e ON m.EquipementId = e.Id
    LEFT JOIN Technicien t ON m.TechnicienId = t.Id
    WHERE m.EquipementId = @EquipementId
    ORDER BY m.DateMaintenance DESC;
END
GO

-- 3. Procédure pour obtenir les maintenances par technicien
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_GetMaintenancesByTechnicien]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[sp_GetMaintenancesByTechnicien];
GO

CREATE PROCEDURE [dbo].[sp_GetMaintenancesByTechnicien]
    @TechnicienId INT,
    @StartDate DATETIME = NULL,
    @EndDate DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    IF @StartDate IS NULL SET @StartDate = DATEADD(MONTH, -3, GETDATE());
    IF @EndDate IS NULL SET @EndDate = GETDATE();
    
    SELECT 
        m.Id,
        m.EquipementId,
        m.TechnicienId,
        m.TypeMaintenance,
        m.DateMaintenance,
        m.Description,
        m.Cout,
        m.Statut,
        m.DateFin,
        m.Notes,
        e.Nom AS EquipementNom,
        e.Code AS EquipementCode
    FROM Maintenance m
    INNER JOIN Equipement e ON m.EquipementId = e.Id
    WHERE m.TechnicienId = @TechnicienId
        AND m.DateMaintenance BETWEEN @StartDate AND @EndDate
    ORDER BY m.DateMaintenance DESC;
END
GO

-- 4. Procédure pour obtenir les équipements nécessitant une maintenance
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_GetEquipementsNeedingMaintenance]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[sp_GetEquipementsNeedingMaintenance];
GO

CREATE PROCEDURE [dbo].[sp_GetEquipementsNeedingMaintenance]
    @DaysSinceLastMaintenance INT = 90
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        e.Id,
        e.Code,
        e.Nom,
        e.Marque,
        e.Modele,
        e.Statut,
        MAX(m.DateMaintenance) AS DerniereMaintenance,
        DATEDIFF(DAY, MAX(m.DateMaintenance), GETDATE()) AS JoursDepuisMaintenance
    FROM Equipement e
    LEFT JOIN Maintenance m ON e.Id = m.EquipementId AND m.Statut = 'Terminée'
    WHERE e.Statut = 'Actif'
    GROUP BY e.Id, e.Code, e.Nom, e.Marque, e.Modele, e.Statut
    HAVING MAX(m.DateMaintenance) IS NULL 
        OR DATEDIFF(DAY, MAX(m.DateMaintenance), GETDATE()) > @DaysSinceLastMaintenance
    ORDER BY JoursDepuisMaintenance DESC;
END
GO

-- 5. Procédure pour calculer le coût total par période
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_GetMaintenanceCostByPeriod]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[sp_GetMaintenanceCostByPeriod];
GO

CREATE PROCEDURE [dbo].[sp_GetMaintenanceCostByPeriod]
    @StartDate DATETIME,
    @EndDate DATETIME,
    @GroupBy NVARCHAR(20) = 'MONTH' -- 'DAY', 'MONTH', 'YEAR'
AS
BEGIN
    SET NOCOUNT ON;
    
    IF @GroupBy = 'DAY'
    BEGIN
        SELECT 
            CAST(DateMaintenance AS DATE) AS Periode,
            SUM(ISNULL(Cout, 0)) AS TotalCout,
            COUNT(*) AS NombreMaintenances
        FROM Maintenance
        WHERE DateMaintenance BETWEEN @StartDate AND @EndDate
            AND Cout IS NOT NULL
        GROUP BY CAST(DateMaintenance AS DATE)
        ORDER BY Periode;
    END
    ELSE IF @GroupBy = 'MONTH'
    BEGIN
        SELECT 
            FORMAT(DateMaintenance, 'yyyy-MM') AS Periode,
            SUM(ISNULL(Cout, 0)) AS TotalCout,
            COUNT(*) AS NombreMaintenances
        FROM Maintenance
        WHERE DateMaintenance BETWEEN @StartDate AND @EndDate
            AND Cout IS NOT NULL
        GROUP BY FORMAT(DateMaintenance, 'yyyy-MM')
        ORDER BY Periode;
    END
    ELSE IF @GroupBy = 'YEAR'
    BEGIN
        SELECT 
            YEAR(DateMaintenance) AS Periode,
            SUM(ISNULL(Cout, 0)) AS TotalCout,
            COUNT(*) AS NombreMaintenances
        FROM Maintenance
        WHERE DateMaintenance BETWEEN @StartDate AND @EndDate
            AND Cout IS NOT NULL
        GROUP BY YEAR(DateMaintenance)
        ORDER BY Periode;
    END
END
GO

-- Accorder les permissions pour exécuter les procédures stockées
GRANT EXECUTE ON SCHEMA::dbo TO maint_app;
IF EXISTS (SELECT * FROM sys.database_principals WHERE name = 'BUILTIN\Users')
BEGIN
    GRANT EXECUTE ON SCHEMA::dbo TO [BUILTIN\Users];
END
GO

PRINT 'Procédures stockées créées avec succès!';
GO

-- ============================================================================
-- PARTIE 6 : CRÉATION DES TRIGGERS
-- ============================================================================

-- 1. Trigger pour mettre à jour automatiquement le statut de l'équipement lors d'une maintenance
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[trg_UpdateEquipementStatusOnMaintenance]') AND type = 'TR')
    DROP TRIGGER [dbo].[trg_UpdateEquipementStatusOnMaintenance];
GO

CREATE TRIGGER [dbo].[trg_UpdateEquipementStatusOnMaintenance]
ON [dbo].[Maintenance]
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Mettre à jour le statut de l'équipement si une maintenance est en cours
    UPDATE e
    SET e.Statut = CASE 
        WHEN EXISTS (
            SELECT 1 FROM inserted i 
            WHERE i.EquipementId = e.Id 
            AND i.Statut = 'En cours'
        ) THEN 'En maintenance'
        WHEN EXISTS (
            SELECT 1 FROM inserted i 
            WHERE i.EquipementId = e.Id 
            AND i.Statut = 'Terminée'
            AND NOT EXISTS (
                SELECT 1 FROM Maintenance m 
                WHERE m.EquipementId = e.Id 
                AND m.Statut = 'En cours'
            )
        ) THEN 'Actif'
        ELSE e.Statut
    END
    FROM Equipement e
    WHERE e.Id IN (SELECT EquipementId FROM inserted);
END
GO

-- 2. Table d'audit pour logger les modifications de maintenance
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[MaintenanceAudit]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[MaintenanceAudit] (
        [Id] INT IDENTITY(1,1) PRIMARY KEY,
        [MaintenanceId] INT NOT NULL,
        [Action] NVARCHAR(50) NOT NULL, -- INSERT, UPDATE, DELETE
        [OldValues] NVARCHAR(MAX),
        [NewValues] NVARCHAR(MAX),
        [ChangedBy] NVARCHAR(100),
        [ChangedDate] DATETIME DEFAULT GETDATE()
    );
    PRINT 'Table MaintenanceAudit créée pour l''audit.';
END
GO

-- Trigger pour logger les modifications de maintenance dans la table d'audit
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[trg_MaintenanceAudit]') AND type = 'TR')
    DROP TRIGGER [dbo].[trg_MaintenanceAudit];
GO

CREATE TRIGGER [dbo].[trg_MaintenanceAudit]
ON [dbo].[Maintenance]
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @Action NVARCHAR(50);
    DECLARE @UserId NVARCHAR(100) = SYSTEM_USER;
    
    IF EXISTS (SELECT * FROM inserted) AND EXISTS (SELECT * FROM deleted)
    BEGIN
        SET @Action = 'UPDATE';
        
        INSERT INTO MaintenanceAudit (MaintenanceId, Action, OldValues, NewValues, ChangedBy)
        SELECT 
            i.Id,
            @Action,
            (SELECT * FROM deleted d WHERE d.Id = i.Id FOR JSON AUTO),
            (SELECT * FROM inserted i2 WHERE i2.Id = i.Id FOR JSON AUTO),
            @UserId
        FROM inserted i;
    END
    ELSE IF EXISTS (SELECT * FROM inserted)
    BEGIN
        SET @Action = 'INSERT';
        
        INSERT INTO MaintenanceAudit (MaintenanceId, Action, NewValues, ChangedBy)
        SELECT 
            Id,
            @Action,
            (SELECT * FROM inserted i WHERE i.Id = inserted.Id FOR JSON AUTO),
            @UserId
        FROM inserted;
    END
    ELSE IF EXISTS (SELECT * FROM deleted)
    BEGIN
        SET @Action = 'DELETE';
        
        INSERT INTO MaintenanceAudit (MaintenanceId, Action, OldValues, ChangedBy)
        SELECT 
            Id,
            @Action,
            (SELECT * FROM deleted d WHERE d.Id = deleted.Id FOR JSON AUTO),
            @UserId
        FROM deleted;
    END
END
GO

-- 3. Trigger pour valider les dates de maintenance
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[trg_ValidateMaintenanceDates]') AND type = 'TR')
    DROP TRIGGER [dbo].[trg_ValidateMaintenanceDates];
GO

CREATE TRIGGER [dbo].[trg_ValidateMaintenanceDates]
ON [dbo].[Maintenance]
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Vérifier que DateFin n'est pas antérieure à DateMaintenance
    IF EXISTS (
        SELECT 1 FROM inserted 
        WHERE DateFin IS NOT NULL 
        AND DateFin < DateMaintenance
    )
    BEGIN
        RAISERROR('La date de fin ne peut pas être antérieure à la date de début de maintenance.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END
    
    -- Vérifier que DateMaintenance n'est pas trop ancienne (plus de 10 ans)
    IF EXISTS (
        SELECT 1 FROM inserted 
        WHERE DateMaintenance < DATEADD(YEAR, -10, GETDATE())
    )
    BEGIN
        RAISERROR('La date de maintenance ne peut pas être antérieure à 10 ans.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END
END
GO

-- 4. Table pour stocker le coût total des maintenances par équipement
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[EquipementMaintenanceCost]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[EquipementMaintenanceCost] (
        [EquipementId] INT PRIMARY KEY,
        [TotalCost] DECIMAL(18,2) DEFAULT 0,
        [LastUpdated] DATETIME DEFAULT GETDATE(),
        CONSTRAINT [FK_EquipementMaintenanceCost_Equipement] 
            FOREIGN KEY ([EquipementId]) REFERENCES [dbo].[Equipement]([Id]) ON DELETE CASCADE
    );
    PRINT 'Table EquipementMaintenanceCost créée pour le suivi des coûts.';
END
GO

-- Trigger pour calculer automatiquement le coût total des maintenances par équipement
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[trg_UpdateEquipementMaintenanceCost]') AND type = 'TR')
    DROP TRIGGER [dbo].[trg_UpdateEquipementMaintenanceCost];
GO

CREATE TRIGGER [dbo].[trg_UpdateEquipementMaintenanceCost]
ON [dbo].[Maintenance]
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Mettre à jour les coûts pour les équipements affectés
    MERGE EquipementMaintenanceCost AS target
    USING (
        SELECT EquipementId, SUM(ISNULL(Cout, 0)) AS TotalCost
        FROM (
            SELECT EquipementId, Cout FROM inserted
            UNION ALL
            SELECT EquipementId, -ISNULL(Cout, 0) FROM deleted
        ) AS changes
        GROUP BY EquipementId
    ) AS source ON target.EquipementId = source.EquipementId
    WHEN MATCHED THEN
        UPDATE SET 
            TotalCost = (SELECT SUM(ISNULL(Cout, 0)) FROM Maintenance WHERE EquipementId = source.EquipementId),
            LastUpdated = GETDATE()
    WHEN NOT MATCHED THEN
        INSERT (EquipementId, TotalCost, LastUpdated)
        VALUES (source.EquipementId, 
                (SELECT SUM(ISNULL(Cout, 0)) FROM Maintenance WHERE EquipementId = source.EquipementId),
                GETDATE());
    
    -- Mettre à jour tous les équipements affectés pour être sûr
    UPDATE emc
    SET emc.TotalCost = (
        SELECT SUM(ISNULL(Cout, 0)) 
        FROM Maintenance m 
        WHERE m.EquipementId = emc.EquipementId
    ),
    emc.LastUpdated = GETDATE()
    FROM EquipementMaintenanceCost emc
    WHERE emc.EquipementId IN (
        SELECT EquipementId FROM inserted
        UNION
        SELECT EquipementId FROM deleted
    );
END
GO

PRINT 'Triggers créés avec succès!';
GO

-- ============================================================================
-- RÉSUMÉ FINAL
-- ============================================================================

PRINT '';
PRINT '============================================================================';
PRINT 'SCRIPT SQL COMPLET EXÉCUTÉ AVEC SUCCÈS!';
PRINT '============================================================================';
PRINT 'Base de données: MaintenanceDB';
PRINT 'Tables créées: User, Equipement, Technicien, Maintenance, MaintenanceAudit, EquipementMaintenanceCost';
PRINT 'Procédures stockées créées: 5';
PRINT 'Triggers créés: 4';
PRINT '';
PRINT 'Utilisateurs par défaut créés:';
PRINT '  - admin / admin123 (Rôle: Admin)';
PRINT '  - user / user123 (Rôle: User)';
PRINT '';
PRINT 'Utilisateur SQL créé: maint_app';
PRINT 'Permissions: Lecture et écriture sur la base de données';
PRINT '============================================================================';
GO
