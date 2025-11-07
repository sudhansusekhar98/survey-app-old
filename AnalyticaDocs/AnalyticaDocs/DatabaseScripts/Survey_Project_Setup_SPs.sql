-- =============================================
-- Stored Procedures for Survey Project Setup
-- (Implementation Type and General Info)
-- =============================================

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
        WHERE AssignmentId = @AssignmentId;
        
        IF @SurveyId IS NULL
        BEGIN
            SET @Success = 0;
            ROLLBACK TRANSACTION;
            RETURN;
        END
        
        -- Check if record exists
        IF EXISTS (SELECT 1 FROM SurveyData_ImplementationType WHERE SurveyId = @SurveyId)
        BEGIN
            -- Update existing record
            UPDATE SurveyData_ImplementationType
            SET ImplementationTypeDeviceId = @ImplementationTypeDeviceId,
                ModifiedDate = GETDATE()
            WHERE SurveyId = @SurveyId;
        END
        ELSE
        BEGIN
            -- Insert new record
            INSERT INTO SurveyData_ImplementationType (SurveyId, ImplementationTypeDeviceId, CreatedDate)
            VALUES (@SurveyId, @ImplementationTypeDeviceId, GETDATE());
        END
        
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
-- SP: Save General Information for Survey Assignment
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SpSaveSurveyGeneralInfo]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[SpSaveSurveyGeneralInfo]
GO

CREATE PROCEDURE [dbo].[SpSaveSurveyGeneralInfo]
    @AssignmentId INT,
    @ProjectName NVARCHAR(200),
    @SiteName NVARCHAR(200),
    @Location NVARCHAR(500),
    @GPSCoordinates NVARCHAR(50) = NULL,
    @ClientName NVARCHAR(100) = NULL,
    @ContactPerson NVARCHAR(100) = NULL,
    @ContactNumber NVARCHAR(20) = NULL,
    @Remarks NVARCHAR(1000) = NULL,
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
        WHERE AssignmentId = @AssignmentId;
        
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
            SET ProjectName = @ProjectName,
                SiteName = @SiteName,
                Location = @Location,
                GPSCoordinates = @GPSCoordinates,
                ClientName = @ClientName,
                ContactPerson = @ContactPerson,
                ContactNumber = @ContactNumber,
                Remarks = @Remarks,
                ModifiedDate = GETDATE()
            WHERE SurveyId = @SurveyId;
        END
        ELSE
        BEGIN
            -- Insert new record
            INSERT INTO SurveyData_GeneralInfo (
                SurveyId, ProjectName, SiteName, Location, GPSCoordinates, 
                ClientName, ContactPerson, ContactNumber, Remarks, CreatedDate
            )
            VALUES (
                @SurveyId, @ProjectName, @SiteName, @Location, @GPSCoordinates,
                @ClientName, @ContactPerson, @ContactNumber, @Remarks, GETDATE()
            );
        END
        
        -- Update Survey status to indicate setup is complete
        UPDATE Surveys
        SET Status = 'Assigned',
            ModifiedDate = GETDATE()
        WHERE Id = @SurveyId;
        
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
-- Add ImplementationTypeDeviceId column to SurveyData_ImplementationType if not exists
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[SurveyData_ImplementationType]') AND name = 'ImplementationTypeDeviceId')
BEGIN
    ALTER TABLE [dbo].[SurveyData_ImplementationType]
    ADD [ImplementationTypeDeviceId] INT NULL;
    
    -- Add foreign key to Devices table
    ALTER TABLE [dbo].[SurveyData_ImplementationType]
    ADD CONSTRAINT FK_ImplementationType_Devices 
    FOREIGN KEY ([ImplementationTypeDeviceId]) 
    REFERENCES [dbo].[Devices]([DeviceId]);
    
    PRINT 'Column ImplementationTypeDeviceId added to SurveyData_ImplementationType';
END
ELSE
BEGIN
    PRINT 'Column ImplementationTypeDeviceId already exists';
END
GO

-- =============================================
-- Update DeviceModules SP to support GetByCode operation
-- =============================================
-- This assumes SpDeviceModules exists. If not, you need to create it.
-- Adding SpType = 7 for GetByCode operation

PRINT 'Survey Project Setup Stored Procedures created successfully';
PRINT 'Please ensure SpDeviceModules supports SpType=7 (Get by ModuleCode)';
PRINT 'Please ensure SpDevices supports SpType=2 (Get devices by ModuleId)';
GO
