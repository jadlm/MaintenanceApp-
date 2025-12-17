-- Script de correction des hash de mots de passe
-- Exécutez ce script si vous avez déjà créé les utilisateurs avec les anciens hash

USE MaintenanceDB;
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

-- Créer les utilisateurs avec les bons hash (SHA256 en Base64)
-- admin123 -> jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=
-- user123  -> CgQblkLKpKMbrDVn4Lbm/ZEAeH2yq0M9lvbdF4q/zpA=

INSERT INTO [dbo].[User] (Username, PasswordHash, Email, Role, IsActive, CreatedAt)
VALUES 
    ('admin', 'jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=', 'admin@maintenanceapp.com', 'Admin', 1, GETDATE()),
    ('user', 'CgQblkLKpKMbrDVn4Lbm/ZEAeH2yq0M9lvbdF4q/zpA=', 'user@maintenanceapp.com', 'User', 1, GETDATE());
GO

PRINT 'Utilisateurs créés avec les hash corrects:';
PRINT '  - admin / admin123 (Admin)';
PRINT '  - user / user123 (User)';
GO
