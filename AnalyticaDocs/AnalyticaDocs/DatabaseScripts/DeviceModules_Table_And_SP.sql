-- =============================================
-- Device Modules Table and Stored Procedures
-- Database: VLAccess
-- Created: October 22, 2025
-- =============================================

USE [VLAccess]
GO

-- =============================================
-- Create DeviceModules Table
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DeviceModules]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[DeviceModules](
        [Id] [int] IDENTITY(1,1) NOT NULL,
        [ModuleName] [nvarchar](100) NOT NULL,
        [Description] [nvarchar](500) NULL,
        [IsActive] [bit] NOT NULL DEFAULT(1),
        [CreatedDate] [datetime] NULL DEFAULT(GETDATE()),
        [CreatedBy] [nvarchar](100) NULL,
        [ModifiedDate] [datetime] NULL,
        [ModifiedBy] [nvarchar](100) NULL,
        CONSTRAINT [PK_DeviceModules] PRIMARY KEY CLUSTERED ([Id] ASC)
    )
    
    PRINT 'Table DeviceModules created successfully'
END
ELSE
BEGIN
    PRINT 'Table DeviceModules already exists'
END
GO

-- =============================================
-- Create Stored Procedure: SpDeviceModules
-- Parameters:
--   @SpType: 1=GetAll, 2=GetById, 3=GetActive, 4=Insert, 5=Update, 6=Delete
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SpDeviceModules]') AND type in (N'P', N'PC'))
BEGIN
    DROP PROCEDURE [dbo].[SpDeviceModules]
    PRINT 'Existing SpDeviceModules procedure dropped'
END
GO

CREATE PROCEDURE [dbo].[SpDeviceModules]
    @SpType INT,
    @Id INT = NULL,
    @ModuleName NVARCHAR(100) = NULL,
    @Description NVARCHAR(500) = NULL,
    @IsActive BIT = 1,
    @CreatedBy NVARCHAR(100) = NULL,
    @ModifiedBy NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Get All Modules
    IF @SpType = 1
    BEGIN
        SELECT 
            Id,
            ModuleName,
            Description,
            IsActive,
            CreatedDate,
            CreatedBy,
            ModifiedDate,
            ModifiedBy
        FROM DeviceModules
        ORDER BY CreatedDate DESC
    END
    
    -- Get Module By Id
    ELSE IF @SpType = 2
    BEGIN
        SELECT 
            Id,
            ModuleName,
            Description,
            IsActive,
            CreatedDate,
            CreatedBy,
            ModifiedDate,
            ModifiedBy
        FROM DeviceModules
        WHERE Id = @Id
    END
    
    -- Get Active Modules Only
    ELSE IF @SpType = 3
    BEGIN
        SELECT 
            Id,
            ModuleName,
            Description,
            IsActive,
            CreatedDate,
            CreatedBy,
            ModifiedDate,
            ModifiedBy
        FROM DeviceModules
        WHERE IsActive = 1
        ORDER BY ModuleName ASC
    END
    
    -- Insert New Module
    ELSE IF @SpType = 4
    BEGIN
        INSERT INTO DeviceModules (ModuleName, Description, IsActive, CreatedDate, CreatedBy)
        VALUES (@ModuleName, @Description, @IsActive, GETDATE(), @CreatedBy)
        
        SELECT SCOPE_IDENTITY() AS NewId
    END
    
    -- Update Existing Module
    ELSE IF @SpType = 5
    BEGIN
        UPDATE DeviceModules
        SET 
            ModuleName = @ModuleName,
            Description = @Description,
            IsActive = @IsActive,
            ModifiedDate = GETDATE(),
            ModifiedBy = @ModifiedBy
        WHERE Id = @Id
        
        SELECT @@ROWCOUNT AS RowsAffected
    END
    
    -- Delete Module (Soft Delete - Set IsActive to 0)
    ELSE IF @SpType = 6
    BEGIN
        UPDATE DeviceModules
        SET 
            IsActive = 0,
            ModifiedDate = GETDATE(),
            ModifiedBy = @ModifiedBy
        WHERE Id = @Id
        
        SELECT @@ROWCOUNT AS RowsAffected
    END
    
    -- Hard Delete (Optional - Use with caution)
    ELSE IF @SpType = 7
    BEGIN
        DELETE FROM DeviceModules
        WHERE Id = @Id
        
        SELECT @@ROWCOUNT AS RowsAffected
    END
END
GO

PRINT 'Stored Procedure SpDeviceModules created successfully'
GO

-- =============================================
-- Insert Sample Data (Optional)
-- =============================================
IF NOT EXISTS (SELECT * FROM DeviceModules)
BEGIN
    INSERT INTO DeviceModules (ModuleName, Description, IsActive, CreatedDate, CreatedBy)
    VALUES 
        ('Camera', 'Camera device modules including ALPR, Bullet, Dome, PTZ, Thermal, and FRS cameras', 1, GETDATE(), 'System'),
        ('Network Switch', 'Network switch modules including Multi SFP, 4 Port SFP, 2 Port SFP, and 24 Port switches', 1, GETDATE(), 'System'),
        ('UPS', 'Uninterruptible Power Supply modules including Online, Offline, and Line Interactive UPS', 1, GETDATE(), 'System'),
        ('Rack', 'Rack infrastructure modules for Indoor and Outdoor installations', 1, GETDATE(), 'System'),
        ('Patch Panel', 'Patch panel modules including Copper and Fiber Patch Panel LIU', 1, GETDATE(), 'System'),
        ('Transceiver', 'Transceiver modules for network connectivity', 1, GETDATE(), 'System'),
        ('Cable', 'Cable infrastructure modules', 1, GETDATE(), 'System'),
        ('Announcement', 'Announcement system modules', 1, GETDATE(), 'System'),
        ('Implementation Type', 'Implementation type modules for project categorization', 1, GETDATE(), 'System'),
        ('Pole Infrastructure', 'Pole infrastructure modules for outdoor installations', 1, GETDATE(), 'System'),
        ('General Info', 'General information modules for survey data', 1, GETDATE(), 'System'),
        ('Traffic Availability', 'Traffic availability monitoring modules', 1, GETDATE(), 'System'),
        ('Sub Location', 'Sub-location modules for detailed site mapping', 1, GETDATE(), 'System')
    
    PRINT 'Sample data inserted successfully'
END
ELSE
BEGIN
    PRINT 'Sample data already exists'
END
GO

-- =============================================
-- Verify Installation
-- =============================================
PRINT '============================================='
PRINT 'Installation Summary:'
PRINT '============================================='
SELECT COUNT(*) AS TotalModules FROM DeviceModules
SELECT COUNT(*) AS ActiveModules FROM DeviceModules WHERE IsActive = 1
PRINT '============================================='
PRINT 'Installation completed successfully!'
PRINT '============================================='
GO
