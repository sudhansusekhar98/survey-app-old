-- =============================================
-- Add Project Fields to General Info Tables
-- Created: October 25, 2025
-- Purpose: Add project name and client contact fields to support project surveys
-- =============================================

USE VLAccess;
GO

-- =============================================
-- Update SurveyData_GeneralInfo Table
-- =============================================
PRINT '=============================================';
PRINT 'Adding Project Fields to SurveyData_GeneralInfo Table';
PRINT '=============================================';

-- Add ProjectName column
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'SurveyData_GeneralInfo' AND COLUMN_NAME = 'ProjectName')
BEGIN
    ALTER TABLE [dbo].[SurveyData_GeneralInfo]
    ADD [ProjectName] NVARCHAR(300) NULL;
    PRINT '✓ Added ProjectName column';
END
ELSE
    PRINT '⚠ ProjectName column already exists';

-- Add ClientContactName column
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'SurveyData_GeneralInfo' AND COLUMN_NAME = 'ClientContactName')
BEGIN
    ALTER TABLE [dbo].[SurveyData_GeneralInfo]
    ADD [ClientContactName] NVARCHAR(200) NULL;
    PRINT '✓ Added ClientContactName column';
END
ELSE
    PRINT '⚠ ClientContactName column already exists';

-- Add ClientContactNumber column
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'SurveyData_GeneralInfo' AND COLUMN_NAME = 'ClientContactNumber')
BEGIN
    ALTER TABLE [dbo].[SurveyData_GeneralInfo]
    ADD [ClientContactNumber] NVARCHAR(20) NULL;
    PRINT '✓ Added ClientContactNumber column';
END
ELSE
    PRINT '⚠ ClientContactNumber column already exists';

-- Add ClientEmail column
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'SurveyData_GeneralInfo' AND COLUMN_NAME = 'ClientEmail')
BEGIN
    ALTER TABLE [dbo].[SurveyData_GeneralInfo]
    ADD [ClientEmail] NVARCHAR(100) NULL;
    PRINT '✓ Added ClientEmail column';
END
ELSE
    PRINT '⚠ ClientEmail column already exists';

-- Add ProjectReferenceNumber column
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'SurveyData_GeneralInfo' AND COLUMN_NAME = 'ProjectReferenceNumber')
BEGIN
    ALTER TABLE [dbo].[SurveyData_GeneralInfo]
    ADD [ProjectReferenceNumber] NVARCHAR(100) NULL;
    PRINT '✓ Added ProjectReferenceNumber column';
END
ELSE
    PRINT '⚠ ProjectReferenceNumber column already exists';

-- =============================================
-- Update SpSaveSurveyGeneralInfo Stored Procedure
-- =============================================
PRINT '';
PRINT 'Updating SpSaveSurveyGeneralInfo Stored Procedure';
PRINT '=============================================';

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SpSaveSurveyGeneralInfo]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[SpSaveSurveyGeneralInfo];
GO

CREATE PROCEDURE [dbo].[SpSaveSurveyGeneralInfo]
    @AssignmentId INT,
    @DateOfSurvey DATETIME,
    @ProjectName NVARCHAR(300) = NULL,
    @ClientContactName NVARCHAR(200) = NULL,
    @ClientContactNumber NVARCHAR(20) = NULL,
    @ClientEmail NVARCHAR(100) = NULL,
    @ProjectReferenceNumber NVARCHAR(100) = NULL,
    @SurveyTeamName NVARCHAR(200),
    @SurveyTeamContact NVARCHAR(50),
    @ImplementationAgencyName NVARCHAR(200),
    @LocationSiteName NVARCHAR(200),
    @CityDistrict NVARCHAR(100),
    @ZoneSectorWardNumber NVARCHAR(100),
    @ScopeOfWork NVARCHAR(MAX),
    @Latitude NVARCHAR(50),
    @Longitude NVARCHAR(50),
    @MapMarking NVARCHAR(MAX),
    @CreatedBy NVARCHAR(50),
    @Success BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        DECLARE @SurveyId INT;
        
        -- Get SurveyId from Assignment
        SELECT @SurveyId = SurveyId 
        FROM SurveyAssignments 
        WHERE Id = @AssignmentId;
        
        IF @SurveyId IS NULL
        BEGIN
            SET @Success = 0;
            ROLLBACK TRANSACTION;
            RETURN;
        END
        
        -- Check if record exists
        IF EXISTS (SELECT 1 FROM SurveyData_GeneralInfo WHERE SurveyId = @SurveyId)
        BEGIN
            -- Update existing record
            UPDATE SurveyData_GeneralInfo
            SET DateOfSurvey = @DateOfSurvey,
                ProjectName = @ProjectName,
                ClientContactName = @ClientContactName,
                ClientContactNumber = @ClientContactNumber,
                ClientEmail = @ClientEmail,
                ProjectReferenceNumber = @ProjectReferenceNumber,
                SurveyTeamName = @SurveyTeamName,
                SurveyTeamContact = @SurveyTeamContact,
                ImplementationAgencyName = @ImplementationAgencyName,
                LocationSiteName = @LocationSiteName,
                CityDistrict = @CityDistrict,
                ZoneSectorWardNumber = @ZoneSectorWardNumber,
                ScopeOfWork = @ScopeOfWork,
                Latitude = @Latitude,
                Longitude = @Longitude,
                MapMarking = @MapMarking
            WHERE SurveyId = @SurveyId;
        END
        ELSE
        BEGIN
            -- Insert new record
            INSERT INTO SurveyData_GeneralInfo 
            (SurveyId, DateOfSurvey, ProjectName, ClientContactName, ClientContactNumber, 
             ClientEmail, ProjectReferenceNumber, SurveyTeamName, SurveyTeamContact, 
             ImplementationAgencyName, LocationSiteName, CityDistrict, ZoneSectorWardNumber, 
             ScopeOfWork, Latitude, Longitude, MapMarking, CreatedBy, CreatedDate)
            VALUES 
            (@SurveyId, @DateOfSurvey, @ProjectName, @ClientContactName, @ClientContactNumber,
             @ClientEmail, @ProjectReferenceNumber, @SurveyTeamName, @SurveyTeamContact,
             @ImplementationAgencyName, @LocationSiteName, @CityDistrict, @ZoneSectorWardNumber,
             @ScopeOfWork, @Latitude, @Longitude, @MapMarking, @CreatedBy, GETDATE());
        END
        
        -- Update Survey CompletedSteps
        UPDATE Surveys
        SET CompletedSteps = 2
        WHERE Id = @SurveyId AND CompletedSteps < 2;
        
        SET @Success = 1;
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        
        SET @Success = 0;
        
        THROW;
    END CATCH
END
GO

PRINT '✓ SpSaveSurveyGeneralInfo procedure updated with project fields';

-- =============================================
-- Update SpGetSurveyDetails Stored Procedure (if exists)
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SpGetSurveyDetails]') AND type in (N'P'))
BEGIN
    PRINT '';
    PRINT 'Updating SpGetSurveyDetails to include project fields';
    PRINT '=============================================';
    
    DROP PROCEDURE [dbo].[SpGetSurveyDetails];
    
    EXEC('
    CREATE PROCEDURE [dbo].[SpGetSurveyDetails]
        @SurveyId INT
    AS
    BEGIN
        SET NOCOUNT ON;
        
        -- Get survey basic info
        SELECT 
            s.Id,
            s.SurveyNumber,
            s.CreatedBy,
            s.CreatedDate,
            s.Status,
            s.CompletedSteps,
            s.TotalSteps
        FROM Surveys s
        WHERE s.Id = @SurveyId AND s.IsActive = 1;
        
        -- Get general info with project fields
        SELECT 
            gi.DateOfSurvey,
            gi.ProjectName,
            gi.ClientContactName,
            gi.ClientContactNumber,
            gi.ClientEmail,
            gi.ProjectReferenceNumber,
            gi.SurveyTeamName,
            gi.SurveyTeamContact,
            gi.ImplementationAgencyName,
            gi.LocationSiteName,
            gi.CityDistrict,
            gi.ZoneSectorWardNumber,
            gi.ScopeOfWork,
            gi.Latitude,
            gi.Longitude,
            gi.MapMarking
        FROM SurveyData_GeneralInfo gi
        WHERE gi.SurveyId = @SurveyId;
    END');
    
    PRINT '✓ SpGetSurveyDetails procedure updated';
END

-- =============================================
-- Verify Changes
-- =============================================
PRINT '';
PRINT 'Verifying Changes';
PRINT '=============================================';

-- Check table structure
SELECT 
    COLUMN_NAME,
    DATA_TYPE,
    CHARACTER_MAXIMUM_LENGTH,
    IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'SurveyData_GeneralInfo'
    AND COLUMN_NAME IN ('ProjectName', 'ClientContactName', 'ClientContactNumber', 'ClientEmail', 'ProjectReferenceNumber')
ORDER BY ORDINAL_POSITION;

-- Check procedure exists
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SpSaveSurveyGeneralInfo]') AND type in (N'P'))
    PRINT '✓ SpSaveSurveyGeneralInfo procedure verified';
ELSE
    PRINT '✗ SpSaveSurveyGeneralInfo procedure not found';

-- =============================================
-- Summary
-- =============================================
PRINT '';
PRINT '=============================================';
PRINT 'Project Fields Migration Complete!';
PRINT '=============================================';
PRINT 'Added Fields:';
PRINT '✓ ProjectName (NVARCHAR(300)) - Required';
PRINT '✓ ClientContactName (NVARCHAR(200)) - Required';
PRINT '✓ ClientContactNumber (NVARCHAR(20)) - Required';
PRINT '✓ ClientEmail (NVARCHAR(100)) - Optional';
PRINT '✓ ProjectReferenceNumber (NVARCHAR(100)) - Optional';
PRINT '';
PRINT 'Updated Procedures:';
PRINT '✓ SpSaveSurveyGeneralInfo - Now handles project fields';
PRINT '✓ SpGetSurveyDetails - Returns project information';
PRINT '';
PRINT 'Next Steps:';
PRINT '1. Update application views to include project fields';
PRINT '2. Update repository methods to handle new fields';
PRINT '3. Test the complete workflow with project information';
PRINT '=============================================';