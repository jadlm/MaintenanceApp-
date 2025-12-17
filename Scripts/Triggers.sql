-- Triggers pour MaintenanceApp

USE MaintenanceDB;
GO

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

-- 2. Trigger pour logger les modifications de maintenance dans une table d'audit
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
END
GO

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

-- 4. Trigger pour calculer automatiquement le coût total des maintenances par équipement
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[EquipementMaintenanceCost]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[EquipementMaintenanceCost] (
        [EquipementId] INT PRIMARY KEY,
        [TotalCost] DECIMAL(18,2) DEFAULT 0,
        [LastUpdated] DATETIME DEFAULT GETDATE(),
        CONSTRAINT [FK_EquipementMaintenanceCost_Equipement] 
            FOREIGN KEY ([EquipementId]) REFERENCES [dbo].[Equipement]([Id]) ON DELETE CASCADE
    );
END
GO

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
