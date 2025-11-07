-- Survey Draft System Database Tables
-- This script creates the required tables for the draft save functionality

-- Survey Drafts Table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='SurveyDrafts' AND xtype='U')
BEGIN
    CREATE TABLE [dbo].[SurveyDrafts] (
        [Id] INT IDENTITY(1,1) PRIMARY KEY,
        [SurveyId] INT NOT NULL,
        [PageName] NVARCHAR(100) NOT NULL,
        [DataJson] NVARCHAR(MAX) NOT NULL,
        [UserId] NVARCHAR(50) NOT NULL,
        [LastUpdated] DATETIME2 NOT NULL DEFAULT GETDATE(),
        [IsFinalized] BIT NOT NULL DEFAULT 0,
        
        -- Indexes
        INDEX IX_SurveyDrafts_Survey NONCLUSTERED ([SurveyId]),
        INDEX IX_SurveyDrafts_User NONCLUSTERED ([UserId]),
        INDEX IX_SurveyDrafts_Page NONCLUSTERED ([PageName]),
        INDEX IX_SurveyDrafts_Composite NONCLUSTERED ([SurveyId], [PageName], [UserId])
    );
    
    PRINT 'SurveyDrafts table created successfully.';
END
ELSE
    PRINT 'SurveyDrafts table already exists.';

-- Survey Images Table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='SurveyImages' AND xtype='U')
BEGIN
    CREATE TABLE [dbo].[SurveyImages] (
        [Id] INT IDENTITY(1,1) PRIMARY KEY,
        [SurveyId] INT NOT NULL,
        [PageName] NVARCHAR(100) NOT NULL,
        [FilePath] NVARCHAR(500) NOT NULL,
        [OriginalFileName] NVARCHAR(200) NOT NULL,
        [ContentType] NVARCHAR(100) NOT NULL DEFAULT '',
        [FileSize] BIGINT NOT NULL DEFAULT 0,
        [UploadedBy] NVARCHAR(50) NOT NULL,
        [UploadedAt] DATETIME2 NOT NULL DEFAULT GETDATE(),
        [IsActive] BIT NOT NULL DEFAULT 1,
        
        -- Indexes
        INDEX IX_SurveyImages_Survey NONCLUSTERED ([SurveyId]),
        INDEX IX_SurveyImages_Page NONCLUSTERED ([PageName]),
        INDEX IX_SurveyImages_Active NONCLUSTERED ([IsActive]),
        INDEX IX_SurveyImages_Composite NONCLUSTERED ([SurveyId], [PageName], [IsActive])
    );
    
    PRINT 'SurveyImages table created successfully.';
END
ELSE
    PRINT 'SurveyImages table already exists.';

-- Survey Audit Logs Table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='SurveyAuditLogs' AND xtype='U')
BEGIN
    CREATE TABLE [dbo].[SurveyAuditLogs] (
        [Id] INT IDENTITY(1,1) PRIMARY KEY,
        [SurveyId] INT NOT NULL,
        [Action] NVARCHAR(100) NOT NULL,
        [Description] NVARCHAR(500) NOT NULL DEFAULT '',
        [UserId] NVARCHAR(50) NOT NULL,
        [Timestamp] DATETIME2 NOT NULL DEFAULT GETDATE(),
        [IpAddress] NVARCHAR(100) NOT NULL DEFAULT '',
        [UserAgent] NVARCHAR(500) NOT NULL DEFAULT '',
        
        -- Indexes
        INDEX IX_SurveyAuditLogs_Survey NONCLUSTERED ([SurveyId]),
        INDEX IX_SurveyAuditLogs_User NONCLUSTERED ([UserId]),
        INDEX IX_SurveyAuditLogs_Timestamp NONCLUSTERED ([Timestamp] DESC),
        INDEX IX_SurveyAuditLogs_Action NONCLUSTERED ([Action])
    );
    
    PRINT 'SurveyAuditLogs table created successfully.';
END
ELSE
    PRINT 'SurveyAuditLogs table already exists.';

-- Survey Completion Status Table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='SurveyCompletionStatus' AND xtype='U')
BEGIN
    CREATE TABLE [dbo].[SurveyCompletionStatus] (
        [Id] INT IDENTITY(1,1) PRIMARY KEY,
        [SurveyId] INT NOT NULL,
        [PageName] NVARCHAR(100) NOT NULL,
        [IsCompleted] BIT NOT NULL DEFAULT 0,
        [CompletedAt] DATETIME2 NULL,
        [CompletedBy] NVARCHAR(50) NOT NULL DEFAULT '',
        [Order] INT NOT NULL DEFAULT 0,
        
        -- Indexes
        INDEX IX_SurveyCompletionStatus_Survey NONCLUSTERED ([SurveyId]),
        INDEX IX_SurveyCompletionStatus_Page NONCLUSTERED ([PageName]),
        INDEX IX_SurveyCompletionStatus_Completed NONCLUSTERED ([IsCompleted]),
        INDEX IX_SurveyCompletionStatus_Order NONCLUSTERED ([Order]),
        
        -- Unique constraint to prevent duplicate page entries per survey
        CONSTRAINT UQ_SurveyCompletionStatus_Survey_Page UNIQUE ([SurveyId], [PageName])
    );
    
    PRINT 'SurveyCompletionStatus table created successfully.';
END
ELSE
    PRINT 'SurveyCompletionStatus table already exists.';

-- Add foreign key constraints if the referenced tables exist
IF EXISTS (SELECT * FROM sysobjects WHERE name='Surveys' AND xtype='U')
BEGIN
    -- Add foreign key constraints for SurveyDrafts
    IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_SurveyDrafts_Surveys')
    BEGIN
        ALTER TABLE [dbo].[SurveyDrafts]
        ADD CONSTRAINT [FK_SurveyDrafts_Surveys] 
        FOREIGN KEY ([SurveyId]) REFERENCES [dbo].[Surveys]([Id]) ON DELETE CASCADE;
        
        PRINT 'Foreign key constraint FK_SurveyDrafts_Surveys added.';
    END

    -- Add foreign key constraints for SurveyImages
    IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_SurveyImages_Surveys')
    BEGIN
        ALTER TABLE [dbo].[SurveyImages]
        ADD CONSTRAINT [FK_SurveyImages_Surveys] 
        FOREIGN KEY ([SurveyId]) REFERENCES [dbo].[Surveys]([Id]) ON DELETE CASCADE;
        
        PRINT 'Foreign key constraint FK_SurveyImages_Surveys added.';
    END

    -- Add foreign key constraints for SurveyAuditLogs
    IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_SurveyAuditLogs_Surveys')
    BEGIN
        ALTER TABLE [dbo].[SurveyAuditLogs]
        ADD CONSTRAINT [FK_SurveyAuditLogs_Surveys] 
        FOREIGN KEY ([SurveyId]) REFERENCES [dbo].[Surveys]([Id]) ON DELETE CASCADE;
        
        PRINT 'Foreign key constraint FK_SurveyAuditLogs_Surveys added.';
    END

    -- Add foreign key constraints for SurveyCompletionStatus
    IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_SurveyCompletionStatus_Surveys')
    BEGIN
        ALTER TABLE [dbo].[SurveyCompletionStatus]
        ADD CONSTRAINT [FK_SurveyCompletionStatus_Surveys] 
        FOREIGN KEY ([SurveyId]) REFERENCES [dbo].[Surveys]([Id]) ON DELETE CASCADE;
        
        PRINT 'Foreign key constraint FK_SurveyCompletionStatus_Surveys added.';
    END
END
ELSE
    PRINT 'Surveys table not found. Foreign key constraints will need to be added manually.';

-- Create stored procedures for common operations

-- Stored procedure to get survey drafts
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SpGetSurveyDrafts')
    DROP PROCEDURE [dbo].[SpGetSurveyDrafts];
GO

CREATE PROCEDURE [dbo].[SpGetSurveyDrafts]
    @SurveyId INT,
    @UserId NVARCHAR(50) = NULL,
    @PageName NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        Id, SurveyId, PageName, DataJson, UserId, LastUpdated, IsFinalized
    FROM SurveyDrafts
    WHERE SurveyId = @SurveyId
        AND (@UserId IS NULL OR UserId = @UserId)
        AND (@PageName IS NULL OR PageName = @PageName)
        AND IsFinalized = 0
    ORDER BY PageName, LastUpdated DESC;
END
GO

-- Stored procedure to get survey images
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SpGetSurveyImages')
    DROP PROCEDURE [dbo].[SpGetSurveyImages];
GO

CREATE PROCEDURE [dbo].[SpGetSurveyImages]
    @SurveyId INT,
    @PageName NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        Id, SurveyId, PageName, FilePath, OriginalFileName, 
        ContentType, FileSize, UploadedBy, UploadedAt, IsActive
    FROM SurveyImages
    WHERE SurveyId = @SurveyId
        AND (@PageName IS NULL OR PageName = @PageName)
        AND IsActive = 1
    ORDER BY PageName, UploadedAt DESC;
END
GO

-- Stored procedure to get completion status
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SpGetSurveyCompletionStatus')
    DROP PROCEDURE [dbo].[SpGetSurveyCompletionStatus];
GO

CREATE PROCEDURE [dbo].[SpGetSurveyCompletionStatus]
    @SurveyId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        Id, SurveyId, PageName, IsCompleted, CompletedAt, CompletedBy, [Order]
    FROM SurveyCompletionStatus
    WHERE SurveyId = @SurveyId
    ORDER BY [Order], PageName;
END
GO

-- Stored procedure to get audit logs
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SpGetSurveyAuditLogs')
    DROP PROCEDURE [dbo].[SpGetSurveyAuditLogs];
GO

CREATE PROCEDURE [dbo].[SpGetSurveyAuditLogs]
    @SurveyId INT,
    @UserId NVARCHAR(50) = NULL,
    @Action NVARCHAR(100) = NULL,
    @StartDate DATETIME2 = NULL,
    @EndDate DATETIME2 = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        Id, SurveyId, Action, Description, UserId, Timestamp, IpAddress, UserAgent
    FROM SurveyAuditLogs
    WHERE SurveyId = @SurveyId
        AND (@UserId IS NULL OR UserId = @UserId)
        AND (@Action IS NULL OR Action = @Action)
        AND (@StartDate IS NULL OR Timestamp >= @StartDate)
        AND (@EndDate IS NULL OR Timestamp <= @EndDate)
    ORDER BY Timestamp DESC;
END
GO

PRINT 'Survey Draft System database setup completed successfully!';
PRINT '';
PRINT 'Tables created:';
PRINT '- SurveyDrafts (for saving draft data)';
PRINT '- SurveyImages (for image uploads)';
PRINT '- SurveyAuditLogs (for audit logging)';
PRINT '- SurveyCompletionStatus (for tracking page completion)';
PRINT '';
PRINT 'Stored procedures created:';
PRINT '- SpGetSurveyDrafts';
PRINT '- SpGetSurveyImages';
PRINT '- SpGetSurveyCompletionStatus';
PRINT '- SpGetSurveyAuditLogs';