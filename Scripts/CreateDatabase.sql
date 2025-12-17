-- Script de création de la base de données MaintenanceDB
-- Exécutez ce script dans SQL Server Management Studio ou via sqlcmd

USE master;
GO

-- Créer la base de données si elle n'existe pas
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'MaintenanceDB')
BEGIN
    CREATE DATABASE MaintenanceDB;
END
GO

USE MaintenanceDB;
GO

-- Table User (pour l'authentification)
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
    
    CREATE INDEX [IX_User_Username] ON [dbo].[User]([Username]);
    CREATE INDEX [IX_User_Email] ON [dbo].[User]([Email]);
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
    
    CREATE INDEX [IX_Equipement_Code] ON [dbo].[Equipement]([Code]);
    CREATE INDEX [IX_Equipement_Statut] ON [dbo].[Equipement]([Statut]);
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
    
    CREATE INDEX [IX_Technicien_Matricule] ON [dbo].[Technicien]([Matricule]);
    CREATE INDEX [IX_Technicien_Statut] ON [dbo].[Technicien]([Statut]);
END
GO

-- Table Maintenance avec contraintes renforcées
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
    
    CREATE INDEX [IX_Maintenance_EquipementId] ON [dbo].[Maintenance]([EquipementId]);
    CREATE INDEX [IX_Maintenance_TechnicienId] ON [dbo].[Maintenance]([TechnicienId]);
    CREATE INDEX [IX_Maintenance_DateMaintenance] ON [dbo].[Maintenance]([DateMaintenance]);
    CREATE INDEX [IX_Maintenance_Statut] ON [dbo].[Maintenance]([Statut]);
END
GO

-- Créer l'utilisateur SQL et accorder les permissions
IF NOT EXISTS (SELECT * FROM sys.server_principals WHERE name = 'maint_app')
BEGIN
    CREATE LOGIN maint_app WITH PASSWORD = 'MotDePasseFort#2025';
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
END
GO

-- Accorder les permissions au groupe BUILTIN\Users (tous les utilisateurs Windows)
-- Cela permet l'authentification Windows pour tous les utilisateurs Windows
IF EXISTS (SELECT * FROM sys.server_principals WHERE name = 'BUILTIN\Users')
BEGIN
    IF NOT EXISTS (SELECT * FROM sys.database_principals WHERE name = 'BUILTIN\Users')
    BEGIN
        CREATE USER [BUILTIN\Users] FROM LOGIN [BUILTIN\Users];
        ALTER ROLE db_datareader ADD MEMBER [BUILTIN\Users];
        ALTER ROLE db_datawriter ADD MEMBER [BUILTIN\Users];
    END
END
GO

-- Note : Pour accorder des permissions à un utilisateur Windows spécifique, utilisez :
-- CREATE USER [DOMAINE\NomUtilisateur] FROM LOGIN [DOMAINE\NomUtilisateur];
-- ALTER ROLE db_datareader ADD MEMBER [DOMAINE\NomUtilisateur];
-- ALTER ROLE db_datawriter ADD MEMBER [DOMAINE\NomUtilisateur];
GO

-- Insérer quelques données d'exemple
IF NOT EXISTS (SELECT * FROM [dbo].[Equipement])
BEGIN
    INSERT INTO [dbo].[Equipement] (Code, Nom, Marque, Modele, DateAchat, Statut) VALUES
    ('EQ001', 'Ordinateur Portable Dell', 'Dell', 'Latitude 5520', '2023-01-15', 'Actif'),
    ('EQ002', 'Imprimante HP', 'HP', 'LaserJet Pro M404dn', '2023-03-20', 'Actif'),
    ('EQ003', 'Serveur IBM', 'IBM', 'System x3650', '2022-11-10', 'En maintenance');
END
GO

IF NOT EXISTS (SELECT * FROM [dbo].[Technicien])
BEGIN
    INSERT INTO [dbo].[Technicien] (Matricule, Nom, Prenom, Email, Telephone, Specialite, Statut) VALUES
    ('TECH001', 'Dupont', 'Jean', 'jean.dupont@example.com', '+33 6 12 34 56 78', 'Informatique', 'Actif'),
    ('TECH002', 'Martin', 'Marie', 'marie.martin@example.com', '+33 6 98 76 54 32', 'Électronique', 'Actif'),
    ('TECH003', 'Bernard', 'Pierre', 'pierre.bernard@example.com', '+33 6 11 22 33 44', 'Mécanique', 'Actif');
END
GO

IF NOT EXISTS (SELECT * FROM [dbo].[Maintenance])
BEGIN
    INSERT INTO [dbo].[Maintenance] (EquipementId, TechnicienId, TypeMaintenance, DateMaintenance, Description, Cout, Statut) VALUES
    (1, 1, 'Préventive', '2024-01-15 10:00:00', 'Nettoyage et vérification générale de l''équipement', 50.00, 'Terminée'),
    (2, 2, 'Corrective', '2024-02-01 14:30:00', 'Remplacement du tambour de l''imprimante', 120.00, 'En cours'),
    (3, 3, 'Prédictive', '2024-02-10 09:00:00', 'Analyse des performances du serveur', 200.00, 'Planifiée');
END
GO

-- Créer un utilisateur admin par défaut (mot de passe: admin123)
-- Hash SHA256 en Base64 pour 'admin123': jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=
IF NOT EXISTS (SELECT * FROM [dbo].[User] WHERE Username = 'admin')
BEGIN
    INSERT INTO [dbo].[User] (Username, PasswordHash, Email, Role, IsActive, CreatedAt)
    VALUES ('admin', 'jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=', 'admin@maintenanceapp.com', 'Admin', 1, GETDATE());
END
GO

-- Créer un utilisateur standard par défaut (mot de passe: user123)
-- Hash SHA256 en Base64 pour 'user123': CgQblkLKpKMbrDVn4Lbm/ZEAeH2yq0M9lvbdF4q/zpA=
IF NOT EXISTS (SELECT * FROM [dbo].[User] WHERE Username = 'user')
BEGIN
    INSERT INTO [dbo].[User] (Username, PasswordHash, Email, Role, IsActive, CreatedAt)
    VALUES ('user', 'CgQblkLKpKMbrDVn4Lbm/ZEAeH2yq0M9lvbdF4q/zpA=', 'user@maintenanceapp.com', 'User', 1, GETDATE());
END
GO

-- Accorder les permissions pour exécuter les procédures stockées
GRANT EXECUTE ON SCHEMA::dbo TO maint_app;
IF EXISTS (SELECT * FROM sys.database_principals WHERE name = 'BUILTIN\Users')
BEGIN
    GRANT EXECUTE ON SCHEMA::dbo TO [BUILTIN\Users];
END
GO

PRINT 'Base de données MaintenanceDB créée avec succès!';
PRINT 'Utilisateurs par défaut créés:';
PRINT '  - admin / admin123 (Admin)';
PRINT '  - user / user123 (User)';
GO

