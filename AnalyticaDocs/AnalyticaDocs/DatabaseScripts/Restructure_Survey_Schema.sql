-- =============================================
-- Survey Schema Restructuring
-- Created: November 3, 2025
-- Purpose: Consolidate survey data into single Surveys table
--          SurveyAssignments becomes assignment linking table only
-- =============================================

USE VLAccess;
GO

PRINT '=============================================';
PRINT 'Survey Schema Restructuring';
PRINT '=============================================';
PRINT '';

-- =============================================
-- STEP 1: Create Backup Tables
-- =============================================
PRINT 'STEP 1: Creating backup tables...';

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Surveys_Backup_' + FORMAT(GETDATE(), 'yyyyMMdd'))
BEGIN
    DECLARE @BackupTableName NVARCHAR(128) = 'Surveys_Backup_' + FORMAT(GETDATE(), 'yyyyMMdd');
    DECLARE @SQL NVARCHAR(MAX) = 'SELECT * INTO ' + @BackupTableName + ' FROM Surveys';
    EXEC sp_executesql @SQL;
    PRINT '✓ Backup created: ' + @BackupTableName;
END

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'SurveyAssignments_Backup_' + FORMAT(GETDATE(), 'yyyyMMdd'))
BEGIN
    DECLARE @BackupTableName2 NVARCHAR(128) = 'SurveyAssignments_Backup_' + FORMAT(GETDATE(), 'yyyyMMdd');
    DECLARE @SQL2 NVARCHAR(MAX) = 'SELECT * INTO ' + @BackupTableName2 + ' FROM SurveyAssignments';
    EXEC sp_executesql @SQL2;
    PRINT '✓ Backup created: ' + @BackupTableName2;
END
GO

-- =============================================
-- STEP 2: Add New Columns to Surveys Table
-- =============================================
PRINT '';
PRINT 'STEP 2: Adding new columns to Surveys table...';

-- Add ImplementationType column
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Surveys' AND COLUMN_NAME = 'ImplementationType')
BEGIN
    ALTER TABLE [dbo].[Surveys]
    ADD [ImplementationType] NVARCHAR(100) NULL;
    PRINT '✓ Added ImplementationType column';
END

-- Add ImplementationDescription column
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Surveys' AND COLUMN_NAME = 'ImplementationDescription')
BEGIN
    ALTER TABLE [dbo].[Surveys]
    ADD [ImplementationDescription] NVARCHAR(2000) NULL;
    PRINT '✓ Added ImplementationDescription column';
END

-- Add DateOfSurvey column
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Surveys' AND COLUMN_NAME = 'DateOfSurvey')
BEGIN
    ALTER TABLE [dbo].[Surveys]
    ADD [DateOfSurvey] DATETIME NULL;
    PRINT '✓ Added DateOfSurvey column';
END

-- Add SurveyTeamName column
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Surveys' AND COLUMN_NAME = 'SurveyTeamName')
BEGIN
    ALTER TABLE [dbo].[Surveys]
    ADD [SurveyTeamName] NVARCHAR(200) NULL;
    PRINT '✓ Added SurveyTeamName column';
END

-- Add SurveyTeamContact column
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Surveys' AND COLUMN_NAME = 'SurveyTeamContact')
BEGIN
    ALTER TABLE [dbo].[Surveys]
    ADD [SurveyTeamContact] NVARCHAR(50) NULL;
    PRINT '✓ Added SurveyTeamContact column';
END

-- Add ImplementationAgencyName column
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Surveys' AND COLUMN_NAME = 'ImplementationAgencyName')
BEGIN
    ALTER TABLE [dbo].[Surveys]
    ADD [ImplementationAgencyName] NVARCHAR(200) NULL;
    PRINT '✓ Added ImplementationAgencyName column';
END

-- Add LocationSiteName column
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Surveys' AND COLUMN_NAME = 'LocationSiteName')
BEGIN
    ALTER TABLE [dbo].[Surveys]
    ADD [LocationSiteName] NVARCHAR(200) NULL;
    PRINT '✓ Added LocationSiteName column';
END

-- Add CityDistrict column
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Surveys' AND COLUMN_NAME = 'CityDistrict')
BEGIN
    ALTER TABLE [dbo].[Surveys]
    ADD [CityDistrict] NVARCHAR(100) NULL;
    PRINT '✓ Added CityDistrict column';
END

-- Add ZoneSectorWardNumber column
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Surveys' AND COLUMN_NAME = 'ZoneSectorWardNumber')
BEGIN
    ALTER TABLE [dbo].[Surveys]
    ADD [ZoneSectorWardNumber] NVARCHAR(100) NULL;
    PRINT '✓ Added ZoneSectorWardNumber column';
END

-- Add ScopeOfWork column
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Surveys' AND COLUMN_NAME = 'ScopeOfWork')
BEGIN
    ALTER TABLE [dbo].[Surveys]
    ADD [ScopeOfWork] NVARCHAR(MAX) NULL;
    PRINT '✓ Added ScopeOfWork column';
END

-- Add Latitude column
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Surveys' AND COLUMN_NAME = 'Latitude')
BEGIN
    ALTER TABLE [dbo].[Surveys]
    ADD [Latitude] NVARCHAR(50) NULL;
    PRINT '✓ Added Latitude column';
END

-- Add Longitude column
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Surveys' AND COLUMN_NAME = 'Longitude')
BEGIN
    ALTER TABLE [dbo].[Surveys]
    ADD [Longitude] NVARCHAR(50) NULL;
    PRINT '✓ Added Longitude column';
END

-- Add MapMarking column
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Surveys' AND COLUMN_NAME = 'MapMarking')
BEGIN
    ALTER TABLE [dbo].[Surveys]
    ADD [MapMarking] NVARCHAR(MAX) NULL;
    PRINT '✓ Added MapMarking column';
END

-- Add ProjectName column
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Surveys' AND COLUMN_NAME = 'ProjectName')
BEGIN
    ALTER TABLE [dbo].[Surveys]
    ADD [ProjectName] NVARCHAR(300) NULL;
    PRINT '✓ Added ProjectName column';
END

-- Add ClientContactName column
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Surveys' AND COLUMN_NAME = 'ClientContactName')
BEGIN
    ALTER TABLE [dbo].[Surveys]
    ADD [ClientContactName] NVARCHAR(200) NULL;
    PRINT '✓ Added ClientContactName column';
END

-- Add ClientContactNumber column
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Surveys' AND COLUMN_NAME = 'ClientContactNumber')
BEGIN
    ALTER TABLE [dbo].[Surveys]
    ADD [ClientContactNumber] NVARCHAR(20) NULL;
    PRINT '✓ Added ClientContactNumber column';
END

-- Add ClientEmail column
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Surveys' AND COLUMN_NAME = 'ClientEmail')
BEGIN
    ALTER TABLE [dbo].[Surveys]
    ADD [ClientEmail] NVARCHAR(100) NULL;
    PRINT '✓ Added ClientEmail column';
END

-- Add ProjectReferenceNumber column
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Surveys' AND COLUMN_NAME = 'ProjectReferenceNumber')
BEGIN
    ALTER TABLE [dbo].[Surveys]
    ADD [ProjectReferenceNumber] NVARCHAR(100) NULL;
    PRINT '✓ Added ProjectReferenceNumber column';
END

-- Add LastModifiedBy column
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Surveys' AND COLUMN_NAME = 'LastModifiedBy')
BEGIN
    ALTER TABLE [dbo].[Surveys]
    ADD [LastModifiedBy] NVARCHAR(100) NULL;
    PRINT '✓ Added LastModifiedBy column';
END

-- Add AssignedToCount column (denormalized for performance)
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Surveys' AND COLUMN_NAME = 'AssignedToCount')
BEGIN
    ALTER TABLE [dbo].[Surveys]
    ADD [AssignedToCount] INT NOT NULL DEFAULT 0;
    PRINT '✓ Added AssignedToCount column';
END
GO

-- =============================================
-- STEP 3: Migrate Data from Related Tables
-- =============================================
PRINT '';
PRINT 'STEP 3: Migrating data from SurveyData tables...';

-- Migrate Implementation Type data
UPDATE s
SET 
    s.ImplementationType = sit.ImplementationType,
    s.ImplementationDescription = sit.Description
FROM Surveys s
INNER JOIN SurveyData_ImplementationType sit ON s.Id = sit.SurveyId
WHERE s.ImplementationType IS NULL;

PRINT '✓ Migrated ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' records from SurveyData_ImplementationType';

-- Migrate General Info data
UPDATE s
SET 
    s.DateOfSurvey = gi.DateOfSurvey,
    s.SurveyTeamName = gi.SurveyTeamName,
    s.SurveyTeamContact = gi.SurveyTeamContact,
    s.ImplementationAgencyName = gi.ImplementationAgencyName,
    s.LocationSiteName = gi.LocationSiteName,
    s.CityDistrict = gi.CityDistrict,
    s.ZoneSectorWardNumber = gi.ZoneSectorWardNumber,
    s.ScopeOfWork = gi.ScopeOfWork,
    s.Latitude = gi.Latitude,
    s.Longitude = gi.Longitude,
    s.MapMarking = gi.MapMarking,
    s.ProjectName = gi.ProjectName,
    s.ClientContactName = gi.ClientContactName,
    s.ClientContactNumber = gi.ClientContactNumber,
    s.ClientEmail = gi.ClientEmail,
    s.ProjectReferenceNumber = gi.ProjectReferenceNumber
FROM Surveys s
INNER JOIN SurveyData_GeneralInfo gi ON s.Id = gi.SurveyId
WHERE s.DateOfSurvey IS NULL;

PRINT '✓ Migrated ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' records from SurveyData_GeneralInfo';

-- Update AssignedToCount based on existing assignments
UPDATE s
SET s.AssignedToCount = (
    SELECT COUNT(DISTINCT stm.UserId)
    FROM SurveyAssignments sa
    INNER JOIN SurveyTeamMembers stm ON sa.Id = stm.AssignmentId
    WHERE sa.SurveyId = s.Id AND sa.IsActive = 'Y' AND stm.IsActive = 'Y'
)
FROM Surveys s;

PRINT '✓ Updated AssignedToCount for all surveys';
GO

-- =============================================
-- STEP 4: Update SurveyAssignments Table
-- =============================================
PRINT '';
PRINT 'STEP 4: SurveyAssignments is now a pure linking table';
PRINT '       (No structural changes needed - it already references Surveys.Id)';
GO

-- =============================================
-- STEP 5: Create/Update Stored Procedures
-- =============================================
PRINT '';
PRINT 'STEP 5: Updating stored procedures...';
GO

-- =============================================
-- Updated SpCreateOrGetSurvey - Always creates new survey
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SpCreateOrGetSurvey]') AND type in (N'P'))
    DROP PROCEDURE [dbo].[SpCreateOrGetSurvey];
GO

CREATE PROCEDURE [dbo].[SpCreateOrGetSurvey]
    @CreatedBy NVARCHAR(100),
    @ForceNew BIT = 0, -- If 1, always create new survey
    @SurveyId INT OUTPUT,
    @SurveyNumber NVARCHAR(50) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    -- If ForceNew is 0, check if user has a pending survey
    IF @ForceNew = 0
    BEGIN
        SELECT TOP 1 
            @SurveyId = Id,
            @SurveyNumber = SurveyNumber
        FROM Surveys
        WHERE CreatedBy = @CreatedBy 
            AND Status = 'Pending'
            AND IsActive = 1
        ORDER BY CreatedDate DESC;
    END
    
    -- If no pending survey or ForceNew is true, create a new one
    IF @SurveyId IS NULL
    BEGIN
        -- Generate unique survey number
        DECLARE @Year VARCHAR(4) = CAST(YEAR(GETDATE()) AS VARCHAR(4));
        DECLARE @Month VARCHAR(2) = RIGHT('0' + CAST(MONTH(GETDATE()) AS VARCHAR(2)), 2);
        DECLARE @Sequence INT;
        
        SELECT @Sequence = ISNULL(MAX(CAST(RIGHT(SurveyNumber, 4) AS INT)), 0) + 1
        FROM Surveys
        WHERE SurveyNumber LIKE 'SRV' + @Year + @Month + '%';
        
        SET @SurveyNumber = 'SRV' + @Year + @Month + RIGHT('0000' + CAST(@Sequence AS VARCHAR(4)), 4);
        
        -- Insert new survey
        INSERT INTO Surveys (
            SurveyNumber, 
            CreatedBy, 
            Status, 
            TotalSteps, 
            CompletedSteps,
            AssignedToCount
        )
        VALUES (
            @SurveyNumber, 
            @CreatedBy, 
            'Pending', 
            14, 
            0,
            0
        );
        
        SET @SurveyId = SCOPE_IDENTITY();
    END
    
    SELECT @SurveyId AS SurveyId, @SurveyNumber AS SurveyNumber;
END
GO

PRINT '✓ Updated SpCreateOrGetSurvey';
GO

-- =============================================
-- Updated SpGetDashboardStats - Use consolidated Surveys table
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SpGetDashboardStats]') AND type in (N'P'))
    DROP PROCEDURE [dbo].[SpGetDashboardStats];
GO

CREATE PROCEDURE [dbo].[SpGetDashboardStats]
    @UserId NVARCHAR(100),
    @UserRole NVARCHAR(20) -- '100' = Super Admin, '101' = Admin
AS
BEGIN
    SET NOCOUNT ON;
    
    IF @UserRole IN ('100', '101') -- Super Admin or Admin can see all surveys
    BEGIN
        SELECT 
            (SELECT COUNT(*) FROM Surveys WHERE Status = 'Completed' AND IsActive = 1) AS TotalCompleted,
            (SELECT COUNT(*) FROM Surveys WHERE Status = 'Pending' AND IsActive = 1) AS TotalPending,
            (SELECT COUNT(*) FROM Surveys WHERE IsActive = 1) AS TotalSurveys,
            (SELECT COUNT(DISTINCT CreatedBy) FROM Surveys WHERE IsActive = 1) AS TotalUsers;
            
        -- Recent surveys with all details
        SELECT TOP 10
            Id,
            SurveyNumber,
            CreatedBy,
            CreatedDate,
            Status,
            CompletedSteps,
            TotalSteps,
            CAST((CompletedSteps * 100.0 / TotalSteps) AS DECIMAL(5,2)) AS ProgressPercentage,
            ImplementationType,
            LocationSiteName,
            CityDistrict,
            AssignedToCount,
            LastModifiedDate
        FROM Surveys
        WHERE IsActive = 1
        ORDER BY CreatedDate DESC;
    END
    ELSE -- Regular user can only see their own surveys and assigned surveys
    BEGIN
        SELECT 
            (SELECT COUNT(*) 
             FROM Surveys s
             WHERE (s.CreatedBy = @UserId OR EXISTS (
                 SELECT 1 FROM SurveyAssignments sa
                 INNER JOIN SurveyTeamMembers stm ON sa.Id = stm.AssignmentId
                 WHERE sa.SurveyId = s.Id AND stm.UserId = @UserId 
                 AND sa.IsActive = 'Y' AND stm.IsActive = 'Y'
             ))
             AND s.Status = 'Completed' AND s.IsActive = 1) AS TotalCompleted,
            (SELECT COUNT(*) 
             FROM Surveys s
             WHERE (s.CreatedBy = @UserId OR EXISTS (
                 SELECT 1 FROM SurveyAssignments sa
                 INNER JOIN SurveyTeamMembers stm ON sa.Id = stm.AssignmentId
                 WHERE sa.SurveyId = s.Id AND stm.UserId = @UserId 
                 AND sa.IsActive = 'Y' AND stm.IsActive = 'Y'
             ))
             AND s.Status = 'Pending' AND s.IsActive = 1) AS TotalPending,
            (SELECT COUNT(*) 
             FROM Surveys s
             WHERE (s.CreatedBy = @UserId OR EXISTS (
                 SELECT 1 FROM SurveyAssignments sa
                 INNER JOIN SurveyTeamMembers stm ON sa.Id = stm.AssignmentId
                 WHERE sa.SurveyId = s.Id AND stm.UserId = @UserId 
                 AND sa.IsActive = 'Y' AND stm.IsActive = 'Y'
             ))
             AND s.IsActive = 1) AS TotalSurveys,
            1 AS TotalUsers;
            
        -- User's surveys (created by them or assigned to them)
        SELECT TOP 10
            s.Id,
            s.SurveyNumber,
            s.CreatedBy,
            s.CreatedDate,
            s.Status,
            s.CompletedSteps,
            s.TotalSteps,
            CAST((s.CompletedSteps * 100.0 / s.TotalSteps) AS DECIMAL(5,2)) AS ProgressPercentage,
            s.ImplementationType,
            s.LocationSiteName,
            s.CityDistrict,
            s.AssignedToCount,
            s.LastModifiedDate
        FROM Surveys s
        WHERE s.IsActive = 1
            AND (
                s.CreatedBy = @UserId 
                OR EXISTS (
                    SELECT 1 FROM SurveyAssignments sa
                    INNER JOIN SurveyTeamMembers stm ON sa.Id = stm.AssignmentId
                    WHERE sa.SurveyId = s.Id AND stm.UserId = @UserId 
                    AND sa.IsActive = 'Y' AND stm.IsActive = 'Y'
                )
            )
        ORDER BY s.CreatedDate DESC;
    END
END
GO

PRINT '✓ Updated SpGetDashboardStats';
GO

-- =============================================
-- New SP: Save Implementation Type to Surveys table
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SpSaveSurveyImplementationType]') AND type in (N'P'))
    DROP PROCEDURE [dbo].[SpSaveSurveyImplementationType];
GO

CREATE PROCEDURE [dbo].[SpSaveSurveyImplementationType]
    @SurveyId INT,
    @ImplementationType NVARCHAR(100),
    @Description NVARCHAR(2000) = NULL,
    @ModifiedBy NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Update Surveys table
        UPDATE Surveys
        SET 
            ImplementationType = @ImplementationType,
            ImplementationDescription = @Description,
            LastModifiedDate = GETDATE(),
            LastModifiedBy = @ModifiedBy
        WHERE Id = @SurveyId;
        
        -- Also update legacy table for backward compatibility (if exists)
        IF OBJECT_ID('SurveyData_ImplementationType', 'U') IS NOT NULL
        BEGIN
            IF EXISTS (SELECT 1 FROM SurveyData_ImplementationType WHERE SurveyId = @SurveyId)
            BEGIN
                UPDATE SurveyData_ImplementationType
                SET 
                    ImplementationType = @ImplementationType,
                    Description = @Description
                WHERE SurveyId = @SurveyId;
            END
            ELSE
            BEGIN
                INSERT INTO SurveyData_ImplementationType (SurveyId, ImplementationType, Description, CreatedBy, CreatedDate)
                VALUES (@SurveyId, @ImplementationType, @Description, @ModifiedBy, GETDATE());
            END
        END
        
        -- Update survey step
        EXEC SpUpdateSurveyStep @SurveyId, 1, 'Implementation Type', NULL;
        
        COMMIT TRANSACTION;
        
        SELECT 1 AS Success, 'Implementation type saved successfully' AS Message;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
            
        SELECT 0 AS Success, ERROR_MESSAGE() AS Message;
    END CATCH
END
GO

PRINT '✓ Created SpSaveSurveyImplementationType';
GO

-- =============================================
-- New SP: Save General Info to Surveys table
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SpSaveSurveyGeneralInfo]') AND type in (N'P'))
    DROP PROCEDURE [dbo].[SpSaveSurveyGeneralInfo];
GO

CREATE PROCEDURE [dbo].[SpSaveSurveyGeneralInfo]
    @SurveyId INT,
    @DateOfSurvey DATETIME,
    @SurveyTeamName NVARCHAR(200),
    @SurveyTeamContact NVARCHAR(50),
    @ImplementationAgencyName NVARCHAR(200),
    @LocationSiteName NVARCHAR(200),
    @CityDistrict NVARCHAR(100),
    @ZoneSectorWardNumber NVARCHAR(100),
    @ScopeOfWork NVARCHAR(MAX),
    @Latitude NVARCHAR(50) = NULL,
    @Longitude NVARCHAR(50) = NULL,
    @MapMarking NVARCHAR(MAX) = NULL,
    @ProjectName NVARCHAR(300) = NULL,
    @ClientContactName NVARCHAR(200) = NULL,
    @ClientContactNumber NVARCHAR(20) = NULL,
    @ClientEmail NVARCHAR(100) = NULL,
    @ProjectReferenceNumber NVARCHAR(100) = NULL,
    @ModifiedBy NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Update Surveys table
        UPDATE Surveys
        SET 
            DateOfSurvey = @DateOfSurvey,
            SurveyTeamName = @SurveyTeamName,
            SurveyTeamContact = @SurveyTeamContact,
            ImplementationAgencyName = @ImplementationAgencyName,
            LocationSiteName = @LocationSiteName,
            CityDistrict = @CityDistrict,
            ZoneSectorWardNumber = @ZoneSectorWardNumber,
            ScopeOfWork = @ScopeOfWork,
            Latitude = @Latitude,
            Longitude = @Longitude,
            MapMarking = @MapMarking,
            ProjectName = @ProjectName,
            ClientContactName = @ClientContactName,
            ClientContactNumber = @ClientContactNumber,
            ClientEmail = @ClientEmail,
            ProjectReferenceNumber = @ProjectReferenceNumber,
            LastModifiedDate = GETDATE(),
            LastModifiedBy = @ModifiedBy
        WHERE Id = @SurveyId;
        
        -- Also update legacy table for backward compatibility (if exists)
        IF OBJECT_ID('SurveyData_GeneralInfo', 'U') IS NOT NULL
        BEGIN
            IF EXISTS (SELECT 1 FROM SurveyData_GeneralInfo WHERE SurveyId = @SurveyId)
            BEGIN
                UPDATE SurveyData_GeneralInfo
                SET 
                    DateOfSurvey = @DateOfSurvey,
                    SurveyTeamName = @SurveyTeamName,
                    SurveyTeamContact = @SurveyTeamContact,
                    ImplementationAgencyName = @ImplementationAgencyName,
                    LocationSiteName = @LocationSiteName,
                    CityDistrict = @CityDistrict,
                    ZoneSectorWardNumber = @ZoneSectorWardNumber,
                    ScopeOfWork = @ScopeOfWork,
                    Latitude = @Latitude,
                    Longitude = @Longitude,
                    MapMarking = @MapMarking,
                    ProjectName = @ProjectName,
                    ClientContactName = @ClientContactName,
                    ClientContactNumber = @ClientContactNumber,
                    ClientEmail = @ClientEmail,
                    ProjectReferenceNumber = @ProjectReferenceNumber
                WHERE SurveyId = @SurveyId;
            END
            ELSE
            BEGIN
                INSERT INTO SurveyData_GeneralInfo (
                    SurveyId, DateOfSurvey, SurveyTeamName, SurveyTeamContact,
                    ImplementationAgencyName, LocationSiteName, CityDistrict,
                    ZoneSectorWardNumber, ScopeOfWork, Latitude, Longitude,
                    MapMarking, ProjectName, ClientContactName, ClientContactNumber,
                    ClientEmail, ProjectReferenceNumber, CreatedBy, CreatedDate
                )
                VALUES (
                    @SurveyId, @DateOfSurvey, @SurveyTeamName, @SurveyTeamContact,
                    @ImplementationAgencyName, @LocationSiteName, @CityDistrict,
                    @ZoneSectorWardNumber, @ScopeOfWork, @Latitude, @Longitude,
                    @MapMarking, @ProjectName, @ClientContactName, @ClientContactNumber,
                    @ClientEmail, @ProjectReferenceNumber, @ModifiedBy, GETDATE()
                );
            END
        END
        
        -- Update survey step
        EXEC SpUpdateSurveyStep @SurveyId, 2, 'General Info', NULL;
        
        COMMIT TRANSACTION;
        
        SELECT 1 AS Success, 'General info saved successfully' AS Message;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
            
        SELECT 0 AS Success, ERROR_MESSAGE() AS Message;
    END CATCH
END
GO

PRINT '✓ Created SpSaveSurveyGeneralInfo';
GO

-- =============================================
-- Updated SpCreateSurveyAssignment - Update AssignedToCount
-- =============================================
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'SpCreateSurveyAssignment')
    DROP PROCEDURE SpCreateSurveyAssignment;
GO

CREATE PROCEDURE SpCreateSurveyAssignment
    @SurveyId INT,
    @AssignedBy VARCHAR(50),
    @DueDate DATETIME = NULL,
    @Priority VARCHAR(20) = 'Medium',
    @Notes NVARCHAR(500) = NULL,
    @TeamMembers NVARCHAR(MAX), -- JSON array: [{"UserId":"1","UserName":"John","UserRole":"Admin"}]
    @AssignmentId INT OUTPUT,
    @Success BIT OUTPUT,
    @Message NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Validate survey exists and is active
        IF NOT EXISTS (SELECT 1 FROM Surveys WHERE Id = @SurveyId AND IsActive = 1)
        BEGIN
            SET @Success = 0;
            SET @Message = 'Survey not found or inactive';
            ROLLBACK TRANSACTION;
            RETURN;
        END
        
        -- Create assignment
        INSERT INTO SurveyAssignments (SurveyId, AssignedBy, DueDate, Priority, Notes, Status, IsActive)
        VALUES (@SurveyId, @AssignedBy, @DueDate, @Priority, @Notes, 'Assigned', 'Y');
        
        SET @AssignmentId = SCOPE_IDENTITY();
        
        -- Parse and insert team members from JSON
        IF @TeamMembers IS NOT NULL AND LEN(@TeamMembers) > 2
        BEGIN
            INSERT INTO SurveyTeamMembers (AssignmentId, UserId, UserName, UserRole, AssignedDate, IsActive)
            SELECT 
                @AssignmentId,
                JSON_VALUE(value, '$.UserId'),
                JSON_VALUE(value, '$.UserName'),
                JSON_VALUE(value, '$.UserRole'),
                GETDATE(),
                'Y'
            FROM OPENJSON(@TeamMembers);
        END
        
        -- Update AssignedToCount in Surveys table
        UPDATE Surveys
        SET 
            AssignedToCount = (
                SELECT COUNT(DISTINCT stm.UserId)
                FROM SurveyAssignments sa
                INNER JOIN SurveyTeamMembers stm ON sa.Id = stm.AssignmentId
                WHERE sa.SurveyId = @SurveyId AND sa.IsActive = 'Y' AND stm.IsActive = 'Y'
            ),
            LastModifiedDate = GETDATE(),
            LastModifiedBy = @AssignedBy
        WHERE Id = @SurveyId;
        
        SET @Success = 1;
        SET @Message = 'Survey assigned successfully to team';
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        
        SET @Success = 0;
        SET @Message = ERROR_MESSAGE();
    END CATCH
END
GO

PRINT '✓ Updated SpCreateSurveyAssignment';
GO

-- =============================================
-- STEP 6: Verification
-- =============================================
PRINT '';
PRINT 'STEP 6: Verifying restructured schema...';

-- Check new columns
SELECT 
    COLUMN_NAME,
    DATA_TYPE,
    IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Surveys'
    AND COLUMN_NAME IN (
        'ImplementationType', 'DateOfSurvey', 'LocationSiteName', 
        'AssignedToCount', 'LastModifiedBy', 'ProjectName'
    );

-- Check data migration
DECLARE @SurveysWithData INT;
SELECT @SurveysWithData = COUNT(*) 
FROM Surveys 
WHERE ImplementationType IS NOT NULL OR LocationSiteName IS NOT NULL;

PRINT '';
PRINT '✓ Schema restructuring completed!';
PRINT '✓ ' + CAST(@SurveysWithData AS VARCHAR(10)) + ' surveys have migrated data';
GO

-- =============================================
-- STEP 7: Documentation
-- =============================================
PRINT '';
PRINT '=============================================';
PRINT 'RESTRUCTURING COMPLETED SUCCESSFULLY!';
PRINT '=============================================';
PRINT '';
PRINT 'Key Changes:';
PRINT '1. Surveys table now contains ALL survey data';
PRINT '2. SurveyAssignments is now a linking table only';
PRINT '3. Creator can modify and resume their surveys';
PRINT '4. Assigned team members can also access and modify';
PRINT '5. Admin/Super Admin have access to all surveys';
PRINT '';
PRINT 'New Stored Procedures:';
PRINT '- SpSaveSurveyImplementationType';
PRINT '- SpSaveSurveyGeneralInfo';
PRINT '';
PRINT 'Updated Stored Procedures:';
PRINT '- SpCreateOrGetSurvey (supports ForceNew parameter)';
PRINT '- SpGetDashboardStats (uses consolidated Surveys table)';
PRINT '- SpCreateSurveyAssignment (updates AssignedToCount)';
PRINT '';
PRINT 'Access Rules:';
PRINT '- Survey Creator: Full access to modify and resume';
PRINT '- Assigned Team Members: Access through SurveyAssignments';
PRINT '- Admin (101): Access to all surveys';
PRINT '- Super Admin (100): Full access to all surveys';
PRINT '';
PRINT '=============================================';
GO
