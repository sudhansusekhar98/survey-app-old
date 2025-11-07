-- =============================================
-- Quick Fix: Create Missing Stored Procedures
-- Run this script in your SurveyBD database
-- =============================================

-- Make sure you're in the correct database
-- Change 'SurveyBD' to your actual database name if different
USE VLAccess
GO

-- =============================================
-- SP: Save Implementation Type for Survey Assignment
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SpSaveSurveyImplementationType]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[SpSaveSurveyImplementationType]
GO

CREATE PROCEDURE [dbo].[SpSaveSurveyImplementationType]
    @AssignmentId INT,
    @ImplementationTypeDeviceId INT,
    @CreatedBy NVARCHAR(50),
    @Success BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        DECLARE @SurveyId INT;
        DECLARE @ImplementationTypeName NVARCHAR(100);
        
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
        
        -- Get Implementation Type Name from Devices
        SELECT @ImplementationTypeName = DeviceName
        FROM Devices
        WHERE Id = @ImplementationTypeDeviceId;
        
        -- Check if record exists
        IF EXISTS (SELECT 1 FROM SurveyData_ImplementationType WHERE SurveyId = @SurveyId)
        BEGIN
            -- Update existing record
            UPDATE SurveyData_ImplementationType
            SET ImplementationType = @ImplementationTypeName
            WHERE SurveyId = @SurveyId;
        END
        ELSE
        BEGIN
            -- Insert new record
            INSERT INTO SurveyData_ImplementationType (SurveyId, ImplementationType, CreatedBy, CreatedDate)
            VALUES (@SurveyId, @ImplementationTypeName, @CreatedBy, GETDATE());
        END
        
        -- Update Survey CompletedSteps
        UPDATE Surveys
        SET CompletedSteps = 1
        WHERE Id = @SurveyId AND CompletedSteps < 1;
        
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

-- =============================================
-- SP: Save General Info for Survey
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SpSaveSurveyGeneralInfo]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[SpSaveSurveyGeneralInfo]
GO

CREATE PROCEDURE [dbo].[SpSaveSurveyGeneralInfo]
    @AssignmentId INT,
    @DateOfSurvey DATETIME,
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
            (SurveyId, DateOfSurvey, SurveyTeamName, SurveyTeamContact, ImplementationAgencyName,
             LocationSiteName, CityDistrict, ZoneSectorWardNumber, ScopeOfWork, Latitude, Longitude,
             MapMarking, CreatedBy, CreatedDate)
            VALUES 
            (@SurveyId, @DateOfSurvey, @SurveyTeamName, @SurveyTeamContact, @ImplementationAgencyName,
             @LocationSiteName, @CityDistrict, @ZoneSectorWardNumber, @ScopeOfWork, @Latitude, @Longitude,
             @MapMarking, @CreatedBy, GETDATE());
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

PRINT 'Stored procedures created successfully!'
PRINT 'Created: SpSaveSurveyImplementationType'
PRINT 'Created: SpSaveSurveyGeneralInfo'
