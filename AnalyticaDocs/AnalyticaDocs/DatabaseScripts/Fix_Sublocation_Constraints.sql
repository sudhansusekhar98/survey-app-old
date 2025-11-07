-- =============================================
-- Fix Foreign Key Constraints for Sublocation System
-- =============================================

USE VLAccess;
GO

-- =============================================
-- Table: SurveyDeviceData (Fixed - no cascade conflicts)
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
            REFERENCES [dbo].[Surveys]([Id]) ON DELETE NO ACTION,
        CONSTRAINT FK_SurveyDeviceData_Sublocations FOREIGN KEY ([SublocationId]) 
            REFERENCES [dbo].[SurveySublocations]([Id]) ON DELETE NO ACTION,
        CONSTRAINT FK_SurveyDeviceData_DeviceModules FOREIGN KEY ([DeviceModuleId]) 
            REFERENCES [dbo].[DeviceModules]([Id]) ON DELETE NO ACTION,
        CONSTRAINT FK_SurveyDeviceData_Devices FOREIGN KEY ([DeviceId]) 
            REFERENCES [dbo].[Devices]([Id]) ON DELETE NO ACTION
    );
    
    CREATE INDEX IX_SurveyDeviceData_SurveyId ON [dbo].[SurveyDeviceData]([SurveyId]);
    CREATE INDEX IX_SurveyDeviceData_SublocationId ON [dbo].[SurveyDeviceData]([SublocationId]);
    CREATE INDEX IX_SurveyDeviceData_Status ON [dbo].[SurveyDeviceData]([Status]);
    
    PRINT 'Table SurveyDeviceData created successfully';
END
GO

-- =============================================
-- Table: SurveyWorkflowSteps (Fixed - no cascade conflicts)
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
            REFERENCES [dbo].[Surveys]([Id]) ON DELETE NO ACTION,
        CONSTRAINT FK_SurveyWorkflowSteps_Sublocations FOREIGN KEY ([SublocationId]) 
            REFERENCES [dbo].[SurveySublocations]([Id]) ON DELETE NO ACTION
    );
    
    CREATE INDEX IX_SurveyWorkflowSteps_SurveyId ON [dbo].[SurveyWorkflowSteps]([SurveyId]);
    CREATE INDEX IX_SurveyWorkflowSteps_Status ON [dbo].[SurveyWorkflowSteps]([Status]);
    
    PRINT 'Table SurveyWorkflowSteps created successfully';
END
GO

PRINT 'Fixed foreign key constraints for sublocation system!';