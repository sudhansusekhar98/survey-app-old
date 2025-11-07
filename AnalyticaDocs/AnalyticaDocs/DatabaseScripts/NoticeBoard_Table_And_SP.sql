-- =============================================
-- Notice Board System
-- Description: System for admins to post notices visible to all users
-- Author: System
-- Date: 2025-10-23
-- =============================================

USE [VLAccess]
GO

-- =============================================
-- 1. Create NoticeBoard Table
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[NoticeBoard]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[NoticeBoard](
        [NoticeID] [int] IDENTITY(1,1) NOT NULL,
        [Title] [nvarchar](200) NOT NULL,
        [Description] [nvarchar](1000) NULL,
        [NoticeType] [nvarchar](50) NOT NULL DEFAULT 'info', -- info, warning, success, primary, danger
        [Priority] [int] NOT NULL DEFAULT 0, -- 0=Normal, 1=Medium, 2=High
        [IsActive] [bit] NOT NULL DEFAULT 1,
        [CreatedBy] [nvarchar](100) NOT NULL,
        [CreatedByUserID] [int] NOT NULL,
        [CreatedDate] [datetime] NOT NULL DEFAULT GETDATE(),
        [LastModifiedBy] [nvarchar](100) NULL,
        [LastModifiedDate] [datetime] NULL,
        [ExpiryDate] [datetime] NULL, -- Optional expiry date for the notice
        CONSTRAINT [PK_NoticeBoard] PRIMARY KEY CLUSTERED ([NoticeID] ASC)
    )
    
    PRINT 'NoticeBoard table created successfully'
END
ELSE
BEGIN
    PRINT 'NoticeBoard table already exists'
END
GO

-- =============================================
-- 2. Create Index for Performance
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_NoticeBoard_IsActive_CreatedDate' AND object_id = OBJECT_ID('NoticeBoard'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_NoticeBoard_IsActive_CreatedDate]
    ON [dbo].[NoticeBoard] ([IsActive], [CreatedDate] DESC)
    PRINT 'Index IX_NoticeBoard_IsActive_CreatedDate created'
END
GO

-- =============================================
-- 3. SP_GetActiveNotices - Get all active notices
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SP_GetActiveNotices]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[SP_GetActiveNotices]
GO

CREATE PROCEDURE [dbo].[SP_GetActiveNotices]
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        NoticeID,
        Title,
        Description,
        NoticeType,
        Priority,
        IsActive,
        CreatedBy,
        CreatedByUserID,
        CreatedDate,
        LastModifiedBy,
        LastModifiedDate,
        ExpiryDate
    FROM [dbo].[NoticeBoard]
    WHERE IsActive = 1
        AND (ExpiryDate IS NULL OR ExpiryDate > GETDATE())
    ORDER BY Priority DESC, CreatedDate DESC
END
GO

PRINT 'SP_GetActiveNotices created successfully'
GO

-- =============================================
-- 4. SP_GetAllNotices - Get all notices (for admin view)
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SP_GetAllNotices]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[SP_GetAllNotices]
GO

CREATE PROCEDURE [dbo].[SP_GetAllNotices]
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        NoticeID,
        Title,
        Description,
        NoticeType,
        Priority,
        IsActive,
        CreatedBy,
        CreatedByUserID,
        CreatedDate,
        LastModifiedBy,
        LastModifiedDate,
        ExpiryDate
    FROM [dbo].[NoticeBoard]
    ORDER BY CreatedDate DESC
END
GO

PRINT 'SP_GetAllNotices created successfully'
GO

-- =============================================
-- 5. SP_GetNoticeByID - Get specific notice
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SP_GetNoticeByID]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[SP_GetNoticeByID]
GO

CREATE PROCEDURE [dbo].[SP_GetNoticeByID]
    @NoticeID INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        NoticeID,
        Title,
        Description,
        NoticeType,
        Priority,
        IsActive,
        CreatedBy,
        CreatedByUserID,
        CreatedDate,
        LastModifiedBy,
        LastModifiedDate,
        ExpiryDate
    FROM [dbo].[NoticeBoard]
    WHERE NoticeID = @NoticeID
END
GO

PRINT 'SP_GetNoticeByID created successfully'
GO

-- =============================================
-- 6. SP_InsertNotice - Insert new notice
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SP_InsertNotice]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[SP_InsertNotice]
GO

CREATE PROCEDURE [dbo].[SP_InsertNotice]
    @Title NVARCHAR(200),
    @Description NVARCHAR(1000),
    @NoticeType NVARCHAR(50),
    @Priority INT,
    @CreatedBy NVARCHAR(100),
    @CreatedByUserID INT,
    @ExpiryDate DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO [dbo].[NoticeBoard]
    (
        Title,
        Description,
        NoticeType,
        Priority,
        IsActive,
        CreatedBy,
        CreatedByUserID,
        CreatedDate,
        ExpiryDate
    )
    VALUES
    (
        @Title,
        @Description,
        @NoticeType,
        @Priority,
        1,
        @CreatedBy,
        @CreatedByUserID,
        GETDATE(),
        @ExpiryDate
    )
    
    SELECT SCOPE_IDENTITY() AS NoticeID
END
GO

PRINT 'SP_InsertNotice created successfully'
GO

-- =============================================
-- 7. SP_UpdateNotice - Update existing notice
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SP_UpdateNotice]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[SP_UpdateNotice]
GO

CREATE PROCEDURE [dbo].[SP_UpdateNotice]
    @NoticeID INT,
    @Title NVARCHAR(200),
    @Description NVARCHAR(1000),
    @NoticeType NVARCHAR(50),
    @Priority INT,
    @IsActive BIT,
    @LastModifiedBy NVARCHAR(100),
    @ExpiryDate DATETIME = NULL,
    @UpdaterUserID INT
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Check if user is the creator of the notice
    DECLARE @CreatedByUserID INT
    SELECT @CreatedByUserID = CreatedByUserID FROM [dbo].[NoticeBoard] WHERE NoticeID = @NoticeID
    
    IF @CreatedByUserID = @UpdaterUserID
    BEGIN
        UPDATE [dbo].[NoticeBoard]
        SET 
            Title = @Title,
            Description = @Description,
            NoticeType = @NoticeType,
            Priority = @Priority,
            IsActive = @IsActive,
            LastModifiedBy = @LastModifiedBy,
            LastModifiedDate = GETDATE(),
            ExpiryDate = @ExpiryDate
        WHERE NoticeID = @NoticeID
        
        SELECT 1 AS Success, 'Notice updated successfully' AS Message
    END
    ELSE
    BEGIN
        SELECT 0 AS Success, 'You can only update notices created by you' AS Message
    END
END
GO

PRINT 'SP_UpdateNotice created successfully'
GO

-- =============================================
-- 8. SP_DeleteNotice - Delete notice (only by creator)
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SP_DeleteNotice]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[SP_DeleteNotice]
GO

CREATE PROCEDURE [dbo].[SP_DeleteNotice]
    @NoticeID INT,
    @DeleterUserID INT
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Check if user is the creator of the notice
    DECLARE @CreatedByUserID INT
    SELECT @CreatedByUserID = CreatedByUserID FROM [dbo].[NoticeBoard] WHERE NoticeID = @NoticeID
    
    IF @CreatedByUserID = @DeleterUserID
    BEGIN
        DELETE FROM [dbo].[NoticeBoard]
        WHERE NoticeID = @NoticeID
        
        SELECT 1 AS Success, 'Notice deleted successfully' AS Message
    END
    ELSE
    BEGIN
        SELECT 0 AS Success, 'You can only delete notices created by you' AS Message
    END
END
GO

PRINT 'SP_DeleteNotice created successfully'
GO

-- =============================================
-- 9. SP_GetRecentNotices - Get recent notices for dashboard
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SP_GetRecentNotices]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[SP_GetRecentNotices]
GO

CREATE PROCEDURE [dbo].[SP_GetRecentNotices]
    @TopCount INT = 5
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT TOP (@TopCount)
        NoticeID,
        Title,
        Description,
        NoticeType,
        Priority,
        CreatedBy,
        CreatedDate
    FROM [dbo].[NoticeBoard]
    WHERE IsActive = 1
        AND (ExpiryDate IS NULL OR ExpiryDate > GETDATE())
    ORDER BY Priority DESC, CreatedDate DESC
END
GO

PRINT 'SP_GetRecentNotices created successfully'
GO

-- =============================================
-- 10. Insert Sample Data
-- =============================================
PRINT 'Inserting sample notices...'

-- Check if sample data already exists
IF NOT EXISTS (SELECT 1 FROM [dbo].[NoticeBoard])
BEGIN
    INSERT INTO [dbo].[NoticeBoard] (Title, Description, NoticeType, Priority, CreatedBy, CreatedByUserID, CreatedDate)
    VALUES 
    ('Survey On Omfed-BBSR postponed', 'The survey scheduled for Omfed-BBSR has been postponed to next week. Please check the updated schedule.', 'warning', 2, 'Admin', 1, DATEADD(HOUR, -2, GETDATE())),
    ('ARD-Khurda prepared', 'The ARD-Khurda survey preparation has been completed. Team can proceed with the survey.', 'success', 1, 'Admin', 1, DATEADD(HOUR, -5, GETDATE())),
    ('New survey template available', 'A new survey template for industrial assessments is now available in the system.', 'info', 0, 'Admin', 1, DATEADD(DAY, -1, GETDATE())),
    ('Team meeting scheduled', 'Team meeting scheduled for tomorrow at 10:00 AM to discuss project progress.', 'primary', 1, 'Admin', 1, DATEADD(DAY, -2, GETDATE()))
    
    PRINT 'Sample notices inserted successfully'
END
ELSE
BEGIN
    PRINT 'Sample data already exists, skipping insert'
END
GO

PRINT '========================================='
PRINT 'Notice Board System Setup Complete!'
PRINT '========================================='
PRINT 'Tables Created: NoticeBoard'
PRINT 'Stored Procedures Created: 8'
PRINT '========================================='
