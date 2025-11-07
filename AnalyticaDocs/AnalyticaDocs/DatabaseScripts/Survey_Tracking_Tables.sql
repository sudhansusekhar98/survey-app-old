-- =============================================
-- Survey Tracking System Database Schema
-- =============================================

USE VLAccess;
GO

-- =============================================
-- Table: Surveys (Master Survey Record)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Surveys]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Surveys] (
        [Id] INT IDENTITY(1,1) PRIMARY KEY,
        [SurveyNumber] NVARCHAR(50) NOT NULL UNIQUE,
        [CreatedBy] NVARCHAR(100) NOT NULL,
        [CreatedDate] DATETIME NOT NULL DEFAULT GETDATE(),
        [LastModifiedDate] DATETIME NULL,
        [Status] NVARCHAR(20) NOT NULL DEFAULT 'Pending', -- Pending, Completed
        [CompletedDate] DATETIME NULL,
        [TotalSteps] INT NOT NULL DEFAULT 14,
        [CompletedSteps] INT NOT NULL DEFAULT 0,
        [IsActive] BIT NOT NULL DEFAULT 1,
        CONSTRAINT CK_Survey_Status CHECK ([Status] IN ('Pending', 'Completed'))
    );
    
    CREATE INDEX IX_Surveys_CreatedBy ON [dbo].[Surveys]([CreatedBy]);
    CREATE INDEX IX_Surveys_Status ON [dbo].[Surveys]([Status]);
    CREATE INDEX IX_Surveys_CreatedDate ON [dbo].[Surveys]([CreatedDate]);
    
    PRINT 'Table Surveys created successfully';
END
GO

-- =============================================
-- Table: SurveySteps (Track Individual Form Submissions)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SurveySteps]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[SurveySteps] (
        [Id] INT IDENTITY(1,1) PRIMARY KEY,
        [SurveyId] INT NOT NULL,
        [StepNumber] INT NOT NULL,
        [StepName] NVARCHAR(100) NOT NULL,
        [FormData] NVARCHAR(MAX) NULL, -- JSON data of the form
        [SubmittedDate] DATETIME NOT NULL DEFAULT GETDATE(),
        [IsCompleted] BIT NOT NULL DEFAULT 1,
        CONSTRAINT FK_SurveySteps_Surveys FOREIGN KEY ([SurveyId]) 
            REFERENCES [dbo].[Surveys]([Id]) ON DELETE CASCADE,
        CONSTRAINT UQ_SurveySteps_SurveyStep UNIQUE ([SurveyId], [StepNumber])
    );
    
    CREATE INDEX IX_SurveySteps_SurveyId ON [dbo].[SurveySteps]([SurveyId]);
    
    PRINT 'Table SurveySteps created successfully';
END
GO

-- =============================================
-- Table: SurveyData_ImplementationType
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SurveyData_ImplementationType]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[SurveyData_ImplementationType] (
        [Id] INT IDENTITY(1,1) PRIMARY KEY,
        [SurveyId] INT NOT NULL,
        [ImplementationType] NVARCHAR(100) NULL,
        [Description] NVARCHAR(2000) NULL,
        [CreatedDate] DATETIME NOT NULL DEFAULT GETDATE(),
        [CreatedBy] NVARCHAR(50) NOT NULL,
        CONSTRAINT FK_ImplementationType_Surveys FOREIGN KEY ([SurveyId]) 
            REFERENCES [dbo].[Surveys]([Id]) ON DELETE CASCADE
    );
    PRINT 'Table SurveyData_ImplementationType created successfully';
END
GO

-- =============================================
-- Table: SurveyData_GeneralInfo
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SurveyData_GeneralInfo]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[SurveyData_GeneralInfo] (
        [Id] INT IDENTITY(1,1) PRIMARY KEY,
        [SurveyId] INT NOT NULL,
        [DateOfSurvey] DATETIME NULL,
        [SurveyTeamName] NVARCHAR(200) NULL,
        [SurveyTeamContact] NVARCHAR(50) NULL,
        [ImplementationAgencyName] NVARCHAR(200) NULL,
        [LocationSiteName] NVARCHAR(200) NULL,
        [CityDistrict] NVARCHAR(100) NULL,
        [ZoneSectorWardNumber] NVARCHAR(100) NULL,
        [ScopeOfWork] NVARCHAR(MAX) NULL,
        [Latitude] NVARCHAR(50) NULL,
        [Longitude] NVARCHAR(50) NULL,
        [MapMarking] NVARCHAR(MAX) NULL,
        [CreatedDate] DATETIME NOT NULL DEFAULT GETDATE(),
        [CreatedBy] NVARCHAR(50) NOT NULL,
        CONSTRAINT FK_GeneralInfo_Surveys FOREIGN KEY ([SurveyId]) 
            REFERENCES [dbo].[Surveys]([Id]) ON DELETE CASCADE
    );
    PRINT 'Table SurveyData_GeneralInfo created successfully';
END
GO

-- =============================================
-- Stored Procedure: Create or Get Survey
-- =============================================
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
        INSERT INTO Surveys (SurveyNumber, CreatedBy, Status, TotalSteps, CompletedSteps)
        VALUES (@SurveyNumber, @CreatedBy, 'Pending', 14, 0);
        
        SET @SurveyId = SCOPE_IDENTITY();
    END
    
    SELECT @SurveyId AS SurveyId, @SurveyNumber AS SurveyNumber;
END
GO

-- =============================================
-- Stored Procedure: Update Survey Step
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SpUpdateSurveyStep]') AND type in (N'P'))
    DROP PROCEDURE [dbo].[SpUpdateSurveyStep];
GO

CREATE PROCEDURE [dbo].[SpUpdateSurveyStep]
    @SurveyId INT,
    @StepNumber INT,
    @StepName NVARCHAR(100),
    @FormData NVARCHAR(MAX) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Update or insert survey step
    IF EXISTS (SELECT 1 FROM SurveySteps WHERE SurveyId = @SurveyId AND StepNumber = @StepNumber)
    BEGIN
        UPDATE SurveySteps
        SET FormData = @FormData,
            SubmittedDate = GETDATE(),
            IsCompleted = 1
        WHERE SurveyId = @SurveyId AND StepNumber = @StepNumber;
    END
    ELSE
    BEGIN
        INSERT INTO SurveySteps (SurveyId, StepNumber, StepName, FormData, IsCompleted)
        VALUES (@SurveyId, @StepNumber, @StepName, @FormData, 1);
    END
    
    -- Update completed steps count
    DECLARE @CompletedSteps INT;
    SELECT @CompletedSteps = COUNT(*) 
    FROM SurveySteps 
    WHERE SurveyId = @SurveyId AND IsCompleted = 1;
    
    UPDATE Surveys
    SET CompletedSteps = @CompletedSteps,
        LastModifiedDate = GETDATE()
    WHERE Id = @SurveyId;
    
    -- If all steps completed, mark survey as completed
    IF @CompletedSteps >= 14
    BEGIN
        UPDATE Surveys
        SET Status = 'Completed',
            CompletedDate = GETDATE()
        WHERE Id = @SurveyId;
    END
END
GO

-- =============================================
-- Stored Procedure: Get Dashboard Statistics
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SpGetDashboardStats]') AND type in (N'P'))
    DROP PROCEDURE [dbo].[SpGetDashboardStats];
GO

CREATE PROCEDURE [dbo].[SpGetDashboardStats]
    @UserId NVARCHAR(100),
    @UserRole NVARCHAR(20) -- 'Admin' or 'User'
AS
BEGIN
    SET NOCOUNT ON;
    
    IF @UserRole = '101' -- Admin can see all surveys
    BEGIN
        SELECT 
            (SELECT COUNT(*) FROM Surveys WHERE Status = 'Completed' AND IsActive = 1) AS TotalCompleted,
            (SELECT COUNT(*) FROM Surveys WHERE Status = 'Pending' AND IsActive = 1) AS TotalPending,
            (SELECT COUNT(*) FROM Surveys WHERE IsActive = 1) AS TotalSurveys,
            (SELECT COUNT(DISTINCT CreatedBy) FROM Surveys WHERE IsActive = 1) AS TotalUsers;
            
        -- Recent surveys
        SELECT TOP 10
            Id,
            SurveyNumber,
            CreatedBy,
            CreatedDate,
            Status,
            CompletedSteps,
            TotalSteps,
            CAST((CompletedSteps * 100.0 / TotalSteps) AS DECIMAL(5,2)) AS ProgressPercentage
        FROM Surveys
        WHERE IsActive = 1
        ORDER BY CreatedDate DESC;
    END
    ELSE -- Regular user can only see their own surveys
    BEGIN
        SELECT 
            (SELECT COUNT(*) FROM Surveys WHERE CreatedBy = @UserId AND Status = 'Completed' AND IsActive = 1) AS TotalCompleted,
            (SELECT COUNT(*) FROM Surveys WHERE CreatedBy = @UserId AND Status = 'Pending' AND IsActive = 1) AS TotalPending,
            (SELECT COUNT(*) FROM Surveys WHERE CreatedBy = @UserId AND IsActive = 1) AS TotalSurveys,
            1 AS TotalUsers;
            
        -- User's surveys
        SELECT TOP 10
            Id,
            SurveyNumber,
            CreatedBy,
            CreatedDate,
            Status,
            CompletedSteps,
            TotalSteps,
            CAST((CompletedSteps * 100.0 / TotalSteps) AS DECIMAL(5,2)) AS ProgressPercentage
        FROM Surveys
        WHERE CreatedBy = @UserId AND IsActive = 1
        ORDER BY CreatedDate DESC;
    END
END
GO

PRINT 'Survey Tracking System created successfully!';
PRINT 'Tables: Surveys, SurveySteps, SurveyData_ImplementationType, SurveyData_GeneralInfo';
PRINT 'Stored Procedures: SpCreateOrGetSurvey, SpUpdateSurveyStep, SpGetDashboardStats';
