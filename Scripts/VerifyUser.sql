-- Script pour vérifier manuellement l'utilisateur admin
-- Exécutez ce script pour voir exactement ce qui est stocké

USE MaintenanceDB;
GO

PRINT 'Vérification de l''utilisateur admin:';
PRINT '========================================';
GO

SELECT 
    Id,
    Username,
    Email,
    Role,
    IsActive,
    PasswordHash,
    LEN(PasswordHash) AS HashLength,
    CreatedAt
FROM [dbo].[User] 
WHERE Username = 'admin';
GO

PRINT '';
PRINT 'Hash attendu pour admin123:';
PRINT 'jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=';
PRINT '';
PRINT 'Vérifiez que le hash stocké correspond exactement au hash attendu.';
GO
