-- Procédures stockées pour MaintenanceApp

USE MaintenanceDB;
GO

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

PRINT 'Procédures stockées créées avec succès!';
GO
