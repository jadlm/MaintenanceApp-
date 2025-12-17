-- Script de test pour vérifier la connexion et les utilisateurs
-- Exécutez ce script pour diagnostiquer les problèmes de connexion

USE MaintenanceDB;
GO

PRINT '========================================';
PRINT 'DIAGNOSTIC DE CONNEXION';
PRINT '========================================';
PRINT '';

-- 1. Vérifier que la base de données existe
IF EXISTS (SELECT * FROM sys.databases WHERE name = 'MaintenanceDB')
BEGIN
    PRINT '✓ Base de données MaintenanceDB existe';
END
ELSE
BEGIN
    PRINT '✗ ERREUR: Base de données MaintenanceDB n''existe pas';
    PRINT '   → Exécutez CreateDatabase.sql';
    RETURN;
END
GO

-- 2. Vérifier que la table User existe
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[User]') AND type in (N'U'))
BEGIN
    PRINT '✓ Table User existe';
END
ELSE
BEGIN
    PRINT '✗ ERREUR: Table User n''existe pas';
    PRINT '   → Exécutez CreateDatabase.sql';
    RETURN;
END
GO

-- 3. Vérifier les utilisateurs existants
PRINT '';
PRINT 'Utilisateurs dans la base de données:';
PRINT '----------------------------------------';

DECLARE @UserCount INT;
SELECT @UserCount = COUNT(*) FROM [dbo].[User];
PRINT 'Nombre total d''utilisateurs: ' + CAST(@UserCount AS VARCHAR(10));

IF @UserCount = 0
BEGIN
    PRINT '';
    PRINT '✗ AUCUN UTILISATEUR TROUVÉ!';
    PRINT '   → Exécutez CreateUsers.sql pour créer les utilisateurs';
END
ELSE
BEGIN
    SELECT 
        Username,
        Email,
        Role,
        IsActive,
        LEN(PasswordHash) AS HashLength,
        CASE 
            WHEN LEN(PasswordHash) = 44 THEN '✓ Longueur correcte (Base64)'
            ELSE '✗ Longueur incorrecte'
        END AS HashStatus
    FROM [dbo].[User];
END
GO

-- 4. Vérifier spécifiquement l'utilisateur admin
PRINT '';
PRINT 'Vérification de l''utilisateur admin:';
PRINT '----------------------------------------';

IF EXISTS (SELECT * FROM [dbo].[User] WHERE Username = 'admin')
BEGIN
    DECLARE @AdminHash NVARCHAR(500);
    SELECT @AdminHash = PasswordHash FROM [dbo].[User] WHERE Username = 'admin';
    
    PRINT '✓ Utilisateur admin existe';
    PRINT 'Hash stocké: ' + @AdminHash;
    PRINT 'Longueur du hash: ' + CAST(LEN(@AdminHash) AS VARCHAR(10));
    
    -- Hash attendu pour admin123
    DECLARE @ExpectedHash NVARCHAR(500) = 'jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=';
    
    IF @AdminHash = @ExpectedHash
    BEGIN
        PRINT '✓ Hash CORRECT pour admin123';
    END
    ELSE
    BEGIN
        PRINT '✗ Hash INCORRECT!';
        PRINT 'Hash attendu: ' + @ExpectedHash;
        PRINT '→ Exécutez CreateUsers.sql pour corriger';
    END
END
ELSE
BEGIN
    PRINT '✗ Utilisateur admin N''EXISTE PAS';
    PRINT '   → Exécutez CreateUsers.sql';
END
GO

-- 5. Vérifier spécifiquement l'utilisateur user
PRINT '';
PRINT 'Vérification de l''utilisateur user:';
PRINT '----------------------------------------';

IF EXISTS (SELECT * FROM [dbo].[User] WHERE Username = 'user')
BEGIN
    DECLARE @UserHash NVARCHAR(500);
    SELECT @UserHash = PasswordHash FROM [dbo].[User] WHERE Username = 'user';
    
    PRINT '✓ Utilisateur user existe';
    PRINT 'Hash stocké: ' + @UserHash;
    PRINT 'Longueur du hash: ' + CAST(LEN(@UserHash) AS VARCHAR(10));
    
    -- Hash attendu pour user123
    DECLARE @ExpectedUserHash NVARCHAR(500) = 'CgQblkLKpKMbrDVn4Lbm/ZEAeH2yq0M9lvbdF4q/zpA=';
    
    IF @UserHash = @ExpectedUserHash
    BEGIN
        PRINT '✓ Hash CORRECT pour user123';
    END
    ELSE
    BEGIN
        PRINT '✗ Hash INCORRECT!';
        PRINT 'Hash attendu: ' + @ExpectedUserHash;
        PRINT '→ Exécutez CreateUsers.sql pour corriger';
    END
END
ELSE
BEGIN
    PRINT '✗ Utilisateur user N''EXISTE PAS';
    PRINT '   → Exécutez CreateUsers.sql';
END
GO

PRINT '';
PRINT '========================================';
PRINT 'FIN DU DIAGNOSTIC';
PRINT '========================================';
PRINT '';
PRINT 'Si des erreurs sont détectées, exécutez:';
PRINT '  1. CreateDatabase.sql (si la base n''existe pas)';
PRINT '  2. CreateUsers.sql (pour créer/corriger les utilisateurs)';
PRINT '';
GO
