-- Script pour créer/mettre à jour les utilisateurs avec les hash corrects
-- Exécutez ce script dans SQL Server Management Studio

USE MaintenanceDB;
GO

-- Vérifier que la table User existe
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[User]') AND type in (N'U'))
BEGIN
    PRINT 'ERREUR: La table User n''existe pas. Exécutez d''abord CreateDatabase.sql';
    RETURN;
END
GO

-- Supprimer les anciens utilisateurs s'ils existent
IF EXISTS (SELECT * FROM [dbo].[User] WHERE Username = 'admin')
BEGIN
    DELETE FROM [dbo].[User] WHERE Username = 'admin';
    PRINT 'Ancien utilisateur admin supprimé';
END
GO

IF EXISTS (SELECT * FROM [dbo].[User] WHERE Username = 'user')
BEGIN
    DELETE FROM [dbo].[User] WHERE Username = 'user';
    PRINT 'Ancien utilisateur user supprimé';
END
GO

-- Créer les utilisateurs avec les hash corrects (SHA256 en Base64)
-- Ces hash sont générés par AuthService.HashPassword() qui utilise SHA256 + Base64

-- admin123 -> Hash SHA256 en Base64
INSERT INTO [dbo].[User] (Username, PasswordHash, Email, Role, IsActive, CreatedAt)
VALUES ('admin', 'jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=', 'admin@maintenanceapp.com', 'Admin', 1, GETDATE());
PRINT 'Utilisateur admin créé (mot de passe: admin123)';
GO

-- user123 -> Hash SHA256 en Base64  
INSERT INTO [dbo].[User] (Username, PasswordHash, Email, Role, IsActive, CreatedAt)
VALUES ('user', 'CgQblkLKpKMbrDVn4Lbm/ZEAeH2yq0M9lvbdF4q/zpA=', 'user@maintenanceapp.com', 'User', 1, GETDATE());
PRINT 'Utilisateur user créé (mot de passe: user123)';
GO

-- Vérifier les utilisateurs créés
SELECT Username, Email, Role, IsActive, CreatedAt 
FROM [dbo].[User] 
WHERE Username IN ('admin', 'user');
GO

PRINT '';
PRINT '========================================';
PRINT 'Utilisateurs créés avec succès!';
PRINT '========================================';
PRINT 'Identifiants de connexion:';
PRINT '  - admin / admin123 (Rôle: Admin)';
PRINT '  - user / user123 (Rôle: User)';
PRINT '========================================';
GO
