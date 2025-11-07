-- =============================================
-- Sublocation and Enhanced Survey System Database Schema
-- =============================================

USE VLAccess;
GO

-- =============================================
-- Table: SurveySublocations (Master Sublocation Record)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SurveySublocations]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[SurveySublocations] (
        [Id] INT IDENTITY(1,1) PRIMARY KEY,
        [SurveyId] INT NOT NULL,
        [SublocationNumber] NVARCHAR(50) NOT NULL, -- e.g., "SL001", "SL002"
        [SublocationName] NVARCHAR(200) NOT NULL,
        [Description] NVARCHAR(MAX) NULL,
        [LocationDetails] NVARCHAR(MAX) NULL, -- JSON for location-specific data
        [Status] NVARCHAR(20) NOT NULL DEFAULT 'Active', -- Active, Completed, Inactive
        [CreatedBy] NVARCHAR(100) NOT NULL,
        [CreatedDate] DATETIME NOT NULL DEFAULT GETDATE(),
        [LastModifiedDate] DATETIME NULL,
        [CompletedDate] DATETIME NULL,
        [TotalDevices] INT NOT NULL DEFAULT 0,
        [CompletedDevices] INT NOT NULL DEFAULT 0,
        [IsActive] BIT NOT NULL DEFAULT 1,
        CONSTRAINT FK_SurveySublocations_Surveys FOREIGN KEY ([SurveyId]) 
            REFERENCES [dbo].[Surveys]([Id]) ON DELETE CASCADE,
        CONSTRAINT UQ_SurveySublocations_Number UNIQUE ([SurveyId], [SublocationNumber])
    );
    
    CREATE INDEX IX_SurveySublocations_SurveyId ON [dbo].[SurveySublocations]([SurveyId]);
    CREATE INDEX IX_SurveySublocations_Status ON [dbo].[SurveySublocations]([Status]);
    
    PRINT 'Table SurveySublocations created successfully';
END
GO

-- =============================================
-- Table: SurveyDeviceData (Individual Device Records per Sublocation)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SurveyDeviceData]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[SurveyDeviceData] (
        [Id] INT IDENTITY(1,1) PRIMARY KEY,
        [SurveyId] INT NOT NULL,
        [SublocationId] INT NOT NULL,
        [DeviceModuleId] INT NOT NULL, -- Reference to DeviceModules table
        [DeviceId] INT NOT NULL, -- Reference to Devices table
        [DeviceName] NVARCHAR(200) NOT NULL,
        [DeviceCategory] NVARCHAR(100) NOT NULL,
        [FormData] NVARCHAR(MAX) NULL, -- JSON data for device-specific form
        [Status] NVARCHAR(20) NOT NULL DEFAULT 'Pending', -- Pending, Completed
        [CompletedDate] DATETIME NULL,
        [CreatedBy] NVARCHAR(100) NOT NULL,
        [CreatedDate] DATETIME NOT NULL DEFAULT GETDATE(),
        [LastModifiedDate] DATETIME NULL,
        [IsActive] BIT NOT NULL DEFAULT 1,
        CONSTRAINT FK_SurveyDeviceData_Surveys FOREIGN KEY ([SurveyId]) 
            REFERENCES [dbo].[Surveys]([Id]) ON DELETE CASCADE,
        CONSTRAINT FK_SurveyDeviceData_Sublocations FOREIGN KEY ([SublocationId]) 
            REFERENCES [dbo].[SurveySublocations]([Id]) ON DELETE CASCADE,
        CONSTRAINT FK_SurveyDeviceData_DeviceModules FOREIGN KEY ([DeviceModuleId]) 
            REFERENCES [dbo].[DeviceModules]([Id]),
        CONSTRAINT FK_SurveyDeviceData_Devices FOREIGN KEY ([DeviceId]) 
            REFERENCES [dbo].[Devices]([Id])
    );
    
    CREATE INDEX IX_SurveyDeviceData_SurveyId ON [dbo].[SurveyDeviceData]([SurveyId]);
    CREATE INDEX IX_SurveyDeviceData_SublocationId ON [dbo].[SurveyDeviceData]([SublocationId]);
    CREATE INDEX IX_SurveyDeviceData_Status ON [dbo].[SurveyDeviceData]([Status]);
    
    PRINT 'Table SurveyDeviceData created successfully';
END
GO

-- =============================================
-- Update Surveys Table to Support Enhanced Workflow
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('[dbo].[Surveys]') AND name = 'TotalSublocations')
BEGIN
    ALTER TABLE [dbo].[Surveys] ADD [TotalSublocations] INT NOT NULL DEFAULT 0;
    PRINT 'Added TotalSublocations column to Surveys table';
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('[dbo].[Surveys]') AND name = 'CompletedSublocations')
BEGIN
    ALTER TABLE [dbo].[Surveys] ADD [CompletedSublocations] INT NOT NULL DEFAULT 0;
    PRINT 'Added CompletedSublocations column to Surveys table';
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('[dbo].[Surveys]') AND name = 'WorkflowStage')
BEGIN
    ALTER TABLE [dbo].[Surveys] ADD [WorkflowStage] NVARCHAR(50) NOT NULL DEFAULT 'Foundation'; 
    -- Foundation, DeviceSelection, SublocationEntry, Completed
    PRINT 'Added WorkflowStage column to Surveys table';
END
GO

-- =============================================
-- Table: SurveyWorkflowSteps (Track the 14-section workflow)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SurveyWorkflowSteps]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[SurveyWorkflowSteps] (
        [Id] INT IDENTITY(1,1) PRIMARY KEY,
        [SurveyId] INT NOT NULL,
        [StepNumber] INT NOT NULL,
        [StepName] NVARCHAR(100) NOT NULL,
        [StepCategory] NVARCHAR(50) NOT NULL, -- Foundation, Device, Sublocation, Final
        [SublocationId] INT NULL, -- For sublocation-specific steps
        [FormData] NVARCHAR(MAX) NULL, -- JSON data
        [Status] NVARCHAR(20) NOT NULL DEFAULT 'Pending', -- Pending, Completed, Skipped
        [CompletedDate] DATETIME NULL,
        [CreatedDate] DATETIME NOT NULL DEFAULT GETDATE(),
        [IsRequired] BIT NOT NULL DEFAULT 1,
        [IsActive] BIT NOT NULL DEFAULT 1,
        CONSTRAINT FK_SurveyWorkflowSteps_Surveys FOREIGN KEY ([SurveyId]) 
            REFERENCES [dbo].[Surveys]([Id]) ON DELETE CASCADE,
        CONSTRAINT FK_SurveyWorkflowSteps_Sublocations FOREIGN KEY ([SublocationId]) 
            REFERENCES [dbo].[SurveySublocations]([Id]) ON DELETE CASCADE,
        CONSTRAINT UQ_SurveyWorkflowSteps UNIQUE ([SurveyId], [StepNumber], [SublocationId])
    );
    
    CREATE INDEX IX_SurveyWorkflowSteps_SurveyId ON [dbo].[SurveyWorkflowSteps]([SurveyId]);
    CREATE INDEX IX_SurveyWorkflowSteps_Status ON [dbo].[SurveyWorkflowSteps]([Status]);
    
    PRINT 'Table SurveyWorkflowSteps created successfully';
END
GO

-- =============================================
-- Stored Procedure: Create Sublocation
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SpCreateSublocation]') AND type in (N'P'))
    DROP PROCEDURE [dbo].[SpCreateSublocation];
GO

CREATE PROCEDURE [dbo].[SpCreateSublocation]
    @SurveyId INT,
    @SublocationName NVARCHAR(200),
    @Description NVARCHAR(MAX) = NULL,
    @LocationDetails NVARCHAR(MAX) = NULL,
    @CreatedBy NVARCHAR(100),
    @SublocationId INT OUTPUT,
    @SublocationNumber NVARCHAR(50) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Generate sublocation number
    DECLARE @Sequence INT;
    SELECT @Sequence = ISNULL(MAX(CAST(RIGHT(SublocationNumber, 3) AS INT)), 0) + 1
    FROM SurveySublocations
    WHERE SurveyId = @SurveyId;
    
    SET @SublocationNumber = 'SL' + RIGHT('000' + CAST(@Sequence AS VARCHAR(3)), 3);
    
    -- Insert new sublocation
    INSERT INTO SurveySublocations (
        SurveyId, SublocationNumber, SublocationName, Description, 
        LocationDetails, CreatedBy, Status
    ) VALUES (
        @SurveyId, @SublocationNumber, @SublocationName, @Description,
        @LocationDetails, @CreatedBy, 'Active'
    );
    
    SET @SublocationId = SCOPE_IDENTITY();
    
    -- Update survey sublocation count
    UPDATE Surveys
    SET TotalSublocations = TotalSublocations + 1,
        LastModifiedDate = GETDATE()
    WHERE Id = @SurveyId;
    
    SELECT @SublocationId AS SublocationId, @SublocationNumber AS SublocationNumber;
END
GO

-- =============================================
-- Stored Procedure: Complete Sublocation
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SpCompleteSublocation]') AND type in (N'P'))
    DROP PROCEDURE [dbo].[SpCompleteSublocation];
GO

CREATE PROCEDURE [dbo].[SpCompleteSublocation]
    @SublocationId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @SurveyId INT;
    
    -- Mark sublocation as completed
    UPDATE SurveySublocations
    SET Status = 'Completed',
        CompletedDate = GETDATE(),
        LastModifiedDate = GETDATE()
    WHERE Id = @SublocationId;
    
    -- Get survey ID
    SELECT @SurveyId = SurveyId FROM SurveySublocations WHERE Id = @SublocationId;
    
    -- Update survey completed sublocations count
    UPDATE Surveys
    SET CompletedSublocations = CompletedSublocations + 1,
        LastModifiedDate = GETDATE()
    WHERE Id = @SurveyId;
    
    -- Check if all sublocations are completed
    DECLARE @TotalSublocations INT, @CompletedSublocations INT;
    SELECT @TotalSublocations = TotalSublocations, @CompletedSublocations = CompletedSublocations
    FROM Surveys WHERE Id = @SurveyId;
    
    -- If all sublocations completed, move to final stage
    IF @CompletedSublocations >= @TotalSublocations AND @TotalSublocations > 0
    BEGIN
        UPDATE Surveys
        SET WorkflowStage = 'ReadyForCompletion'
        WHERE Id = @SurveyId;
    END
END
GO

-- =============================================
-- Stored Procedure: Initialize Survey Workflow Steps
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SpInitializeSurveyWorkflow]') AND type in (N'P'))
    DROP PROCEDURE [dbo].[SpInitializeSurveyWorkflow];
GO

CREATE PROCEDURE [dbo].[SpInitializeSurveyWorkflow]
    @SurveyId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Insert foundation steps (already completed when survey is created)
    INSERT INTO SurveyWorkflowSteps (SurveyId, StepNumber, StepName, StepCategory, Status, CompletedDate)
    VALUES 
        (@SurveyId, 1, 'Implementation Type', 'Foundation', 'Completed', GETDATE()),
        (@SurveyId, 2, 'General Information', 'Foundation', 'Completed', GETDATE());
    
    -- Insert device selection step
    INSERT INTO SurveyWorkflowSteps (SurveyId, StepNumber, StepName, StepCategory, Status)
    VALUES (@SurveyId, 3, 'Device Module Selection', 'Device', 'Pending');
    
    -- Sublocation steps will be added dynamically as sublocations are created
    -- Final steps will be added when user chooses to complete the survey
    
    PRINT 'Survey workflow initialized for Survey ID: ' + CAST(@SurveyId AS VARCHAR(10));
END
GO

-- =============================================
-- Update existing stored procedures
-- =============================================

-- Update SpCreateOrGetSurvey to initialize workflow
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SpCreateOrGetSurvey]') AND type in (N'P'))
    DROP PROCEDURE [dbo].[SpCreateOrGetSurvey];
GO

CREATE PROCEDURE [dbo].[SpCreateOrGetSurvey]
    @CreatedBy NVARCHAR(100),
    @SurveyId INT OUTPUT,
    @SurveyNumber NVARCHAR(50) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Check if user has a pending survey
    SELECT TOP 1 
        @SurveyId = Id,
        @SurveyNumber = SurveyNumber
    FROM Surveys
    WHERE CreatedBy = @CreatedBy 
        AND Status = 'Pending'
        AND IsActive = 1
    ORDER BY CreatedDate DESC;
    
    -- If no pending survey, create a new one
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
        INSERT INTO Surveys (SurveyNumber, CreatedBy, Status, TotalSteps, CompletedSteps, WorkflowStage)
        VALUES (@SurveyNumber, @CreatedBy, 'Pending', 14, 0, 'Foundation');
        
        SET @SurveyId = SCOPE_IDENTITY();
        
        -- Initialize workflow steps
        EXEC SpInitializeSurveyWorkflow @SurveyId;
    END
    
    SELECT @SurveyId AS SurveyId, @SurveyNumber AS SurveyNumber;
END
GO

PRINT 'Enhanced Survey System with Sublocations created successfully!';
PRINT 'New Tables: SurveySublocations, SurveyDeviceData, SurveyWorkflowSteps';
PRINT 'Enhanced Tables: Surveys (added TotalSublocations, CompletedSublocations, WorkflowStage)';
PRINT 'New Stored Procedures: SpCreateSublocation, SpCompleteSublocation, SpInitializeSurveyWorkflow';
PRINT 'Updated Stored Procedures: SpCreateOrGetSurvey';