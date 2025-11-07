-- =============================================
-- Devices Table and Stored Procedures
-- Database: VLAccess
-- Created: October 22, 2025
-- =============================================

USE [VLAccess]
GO

-- =============================================
-- Create Devices Table (Linked to DeviceModules)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Devices]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Devices](
        [Id] [int] IDENTITY(1,1) NOT NULL,
        [DeviceModuleId] [int] NOT NULL,
        [DeviceName] [nvarchar](200) NOT NULL,
        [DeviceCode] [nvarchar](50) NULL,
        [Description] [nvarchar](500) NULL,
        [Specifications] [nvarchar](1000) NULL,
        [IsActive] [bit] NOT NULL DEFAULT(1),
        [DisplayOrder] [int] NULL DEFAULT(0),
        [CreatedDate] [datetime] NULL DEFAULT(GETDATE()),
        [CreatedBy] [nvarchar](100) NULL,
        [ModifiedDate] [datetime] NULL,
        [ModifiedBy] [nvarchar](100) NULL,
        CONSTRAINT [PK_Devices] PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [FK_Devices_DeviceModules] FOREIGN KEY([DeviceModuleId])
            REFERENCES [dbo].[DeviceModules] ([Id])
            ON UPDATE CASCADE
            ON DELETE CASCADE
    )
    
    -- Create index for better performance
    CREATE NONCLUSTERED INDEX [IX_Devices_DeviceModuleId] 
    ON [dbo].[Devices] ([DeviceModuleId])
    
    CREATE NONCLUSTERED INDEX [IX_Devices_IsActive] 
    ON [dbo].[Devices] ([IsActive])
    
    PRINT 'Table Devices created successfully'
END
ELSE
BEGIN
    PRINT 'Table Devices already exists'
END
GO

-- =============================================
-- Create Stored Procedure: SpDevices
-- Parameters:
--   @SpType: 1=GetAll, 2=GetById, 3=GetByModuleId, 4=GetActive, 5=GetActiveByModuleId, 6=Insert, 7=Update, 8=Delete
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SpDevices]') AND type in (N'P', N'PC'))
BEGIN
    DROP PROCEDURE [dbo].[SpDevices]
    PRINT 'Existing SpDevices procedure dropped'
END
GO

CREATE PROCEDURE [dbo].[SpDevices]
    @SpType INT,
    @Id INT = NULL,
    @DeviceModuleId INT = NULL,
    @DeviceName NVARCHAR(200) = NULL,
    @DeviceCode NVARCHAR(50) = NULL,
    @Description NVARCHAR(500) = NULL,
    @Specifications NVARCHAR(1000) = NULL,
    @IsActive BIT = 1,
    @DisplayOrder INT = 0,
    @CreatedBy NVARCHAR(100) = NULL,
    @ModifiedBy NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Get All Devices
    IF @SpType = 1
    BEGIN
        SELECT 
            d.Id,
            d.DeviceModuleId,
            d.DeviceName,
            d.DeviceCode,
            d.Description,
            d.Specifications,
            d.IsActive,
            d.DisplayOrder,
            d.CreatedDate,
            d.CreatedBy,
            d.ModifiedDate,
            d.ModifiedBy,
            dm.ModuleName AS DeviceModuleName
        FROM Devices d
        INNER JOIN DeviceModules dm ON d.DeviceModuleId = dm.Id
        ORDER BY dm.ModuleName, d.DisplayOrder, d.DeviceName
    END
    
    -- Get Device By Id
    ELSE IF @SpType = 2
    BEGIN
        SELECT 
            d.Id,
            d.DeviceModuleId,
            d.DeviceName,
            d.DeviceCode,
            d.Description,
            d.Specifications,
            d.IsActive,
            d.DisplayOrder,
            d.CreatedDate,
            d.CreatedBy,
            d.ModifiedDate,
            d.ModifiedBy,
            dm.ModuleName AS DeviceModuleName
        FROM Devices d
        INNER JOIN DeviceModules dm ON d.DeviceModuleId = dm.Id
        WHERE d.Id = @Id
    END
    
    -- Get Devices By Module Id
    ELSE IF @SpType = 3
    BEGIN
        SELECT 
            d.Id,
            d.DeviceModuleId,
            d.DeviceName,
            d.DeviceCode,
            d.Description,
            d.Specifications,
            d.IsActive,
            d.DisplayOrder,
            d.CreatedDate,
            d.CreatedBy,
            d.ModifiedDate,
            d.ModifiedBy,
            dm.ModuleName AS DeviceModuleName
        FROM Devices d
        INNER JOIN DeviceModules dm ON d.DeviceModuleId = dm.Id
        WHERE d.DeviceModuleId = @DeviceModuleId
        ORDER BY d.DisplayOrder, d.DeviceName
    END
    
    -- Get Active Devices Only
    ELSE IF @SpType = 4
    BEGIN
        SELECT 
            d.Id,
            d.DeviceModuleId,
            d.DeviceName,
            d.DeviceCode,
            d.Description,
            d.Specifications,
            d.IsActive,
            d.DisplayOrder,
            d.CreatedDate,
            d.CreatedBy,
            d.ModifiedDate,
            d.ModifiedBy,
            dm.ModuleName AS DeviceModuleName
        FROM Devices d
        INNER JOIN DeviceModules dm ON d.DeviceModuleId = dm.Id
        WHERE d.IsActive = 1
        ORDER BY dm.ModuleName, d.DisplayOrder, d.DeviceName
    END
    
    -- Get Active Devices By Module Id
    ELSE IF @SpType = 5
    BEGIN
        SELECT 
            d.Id,
            d.DeviceModuleId,
            d.DeviceName,
            d.DeviceCode,
            d.Description,
            d.Specifications,
            d.IsActive,
            d.DisplayOrder,
            d.CreatedDate,
            d.CreatedBy,
            d.ModifiedDate,
            d.ModifiedBy,
            dm.ModuleName AS DeviceModuleName
        FROM Devices d
        INNER JOIN DeviceModules dm ON d.DeviceModuleId = dm.Id
        WHERE d.DeviceModuleId = @DeviceModuleId 
            AND d.IsActive = 1
        ORDER BY d.DisplayOrder, d.DeviceName
    END
    
    -- Insert New Device
    ELSE IF @SpType = 6
    BEGIN
        INSERT INTO Devices (
            DeviceModuleId, 
            DeviceName, 
            DeviceCode, 
            Description, 
            Specifications, 
            IsActive, 
            DisplayOrder,
            CreatedDate, 
            CreatedBy
        )
        VALUES (
            @DeviceModuleId, 
            @DeviceName, 
            @DeviceCode, 
            @Description, 
            @Specifications, 
            @IsActive, 
            @DisplayOrder,
            GETDATE(), 
            @CreatedBy
        )
        
        SELECT SCOPE_IDENTITY() AS NewId
    END
    
    -- Update Existing Device
    ELSE IF @SpType = 7
    BEGIN
        UPDATE Devices
        SET 
            DeviceModuleId = @DeviceModuleId,
            DeviceName = @DeviceName,
            DeviceCode = @DeviceCode,
            Description = @Description,
            Specifications = @Specifications,
            IsActive = @IsActive,
            DisplayOrder = @DisplayOrder,
            ModifiedDate = GETDATE(),
            ModifiedBy = @ModifiedBy
        WHERE Id = @Id
        
        SELECT @@ROWCOUNT AS RowsAffected
    END
    
    -- Delete Device (Soft Delete - Set IsActive to 0)
    ELSE IF @SpType = 8
    BEGIN
        UPDATE Devices
        SET 
            IsActive = 0,
            ModifiedDate = GETDATE(),
            ModifiedBy = @ModifiedBy
        WHERE Id = @Id
        
        SELECT @@ROWCOUNT AS RowsAffected
    END
    
    -- Hard Delete (Optional - Use with caution)
    ELSE IF @SpType = 9
    BEGIN
        DELETE FROM Devices
        WHERE Id = @Id
        
        SELECT @@ROWCOUNT AS RowsAffected
    END
END
GO

PRINT 'Stored Procedure SpDevices created successfully'
GO

-- =============================================
-- Insert Sample Data - All Devices from Models
-- =============================================

DECLARE @CameraModuleId INT, @NetworkSwitchModuleId INT, @TransceiverModuleId INT, 
        @PatchPanelModuleId INT, @RackModuleId INT, @UPSModuleId INT,
        @TrafficModuleId INT, @CableModuleId INT, @AnnouncementModuleId INT,
        @ImplementationModuleId INT, @PoleModuleId INT, @GeneralInfoModuleId INT,
        @SubLocationModuleId INT

-- Get Module IDs
SELECT @CameraModuleId = Id FROM DeviceModules WHERE ModuleName = 'Camera'
SELECT @NetworkSwitchModuleId = Id FROM DeviceModules WHERE ModuleName = 'Network Switch'
SELECT @TransceiverModuleId = Id FROM DeviceModules WHERE ModuleName = 'Transceiver'
SELECT @PatchPanelModuleId = Id FROM DeviceModules WHERE ModuleName = 'Patch Panel'
SELECT @RackModuleId = Id FROM DeviceModules WHERE ModuleName = 'Rack'
SELECT @UPSModuleId = Id FROM DeviceModules WHERE ModuleName = 'UPS'
SELECT @TrafficModuleId = Id FROM DeviceModules WHERE ModuleName = 'Traffic Availability'
SELECT @CableModuleId = Id FROM DeviceModules WHERE ModuleName = 'Cable'
SELECT @AnnouncementModuleId = Id FROM DeviceModules WHERE ModuleName = 'Announcement'
SELECT @ImplementationModuleId = Id FROM DeviceModules WHERE ModuleName = 'Implementation Type'
SELECT @PoleModuleId = Id FROM DeviceModules WHERE ModuleName = 'Pole Infrastructure'
SELECT @GeneralInfoModuleId = Id FROM DeviceModules WHERE ModuleName = 'General Info'
SELECT @SubLocationModuleId = Id FROM DeviceModules WHERE ModuleName = 'Sub Location'

IF NOT EXISTS (SELECT * FROM Devices)
BEGIN
    -- Camera Devices (From CameraModel.cs - DeviceType enum)
    INSERT INTO Devices (DeviceModuleId, DeviceName, DeviceCode, Description, IsActive, DisplayOrder, CreatedBy)
    VALUES 
        (@CameraModuleId, 'ALPR Camera', 'CAM-ALPR', 'Automatic License Plate Recognition Camera', 1, 1, 'System'),
        (@CameraModuleId, 'Bullet Camera', 'CAM-BULLET', 'Bullet type surveillance camera', 1, 2, 'System'),
        (@CameraModuleId, 'Dome Camera', 'CAM-DOME', 'Dome type surveillance camera', 1, 3, 'System'),
        (@CameraModuleId, 'PTZ Camera', 'CAM-PTZ', 'Pan-Tilt-Zoom surveillance camera', 1, 4, 'System'),
        (@CameraModuleId, 'Thermal Camera', 'CAM-THERMAL', 'Thermal imaging camera', 1, 5, 'System'),
        (@CameraModuleId, 'FRS - Facial Recognition System', 'CAM-FRS', 'Facial Recognition System camera', 1, 6, 'System')
    
    -- Network Switch Devices (From NetworkSwitchModel.cs - NetworkSwitchType enum)
    INSERT INTO Devices (DeviceModuleId, DeviceName, DeviceCode, Description, IsActive, DisplayOrder, CreatedBy)
    VALUES 
        (@NetworkSwitchModuleId, 'Multi SFP', 'SW-MULTI-SFP', 'Multi-port SFP network switch', 1, 1, 'System'),
        (@NetworkSwitchModuleId, '4 Port SFP', 'SW-4PORT-SFP', '4-port SFP network switch', 1, 2, 'System'),
        (@NetworkSwitchModuleId, '2 Port SFP', 'SW-2PORT-SFP', '2-port SFP network switch', 1, 3, 'System'),
        (@NetworkSwitchModuleId, '24 Port Switch', 'SW-24PORT', '24-port network switch', 1, 4, 'System')
    
    -- Transceiver Devices (From TransceiverModel.cs - TransceiverType enum)
    INSERT INTO Devices (DeviceModuleId, DeviceName, DeviceCode, Description, IsActive, DisplayOrder, CreatedBy)
    VALUES 
        (@TransceiverModuleId, 'SFP', 'TRANS-SFP', 'Small Form-factor Pluggable transceiver', 1, 1, 'System'),
        (@TransceiverModuleId, 'SFP+', 'TRANS-SFP-PLUS', 'Enhanced Small Form-factor Pluggable transceiver', 1, 2, 'System'),
        (@TransceiverModuleId, 'GBIC', 'TRANS-GBIC', 'Gigabit Interface Converter', 1, 3, 'System')
    
    -- Patch Panel Devices (From PatchPanelModel.cs - PatchPanelType enum)
    INSERT INTO Devices (DeviceModuleId, DeviceName, DeviceCode, Description, IsActive, DisplayOrder, CreatedBy)
    VALUES 
        (@PatchPanelModuleId, 'Copper Patch Panel', 'PP-COPPER', 'Copper cable patch panel', 1, 1, 'System'),
        (@PatchPanelModuleId, 'Fiber Patch Panel LIU', 'PP-FIBER-LIU', 'Fiber optic patch panel with LIU', 1, 2, 'System')
    
    -- Rack Devices (From RackModel.cs - RackLocation enum)
    INSERT INTO Devices (DeviceModuleId, DeviceName, DeviceCode, Description, IsActive, DisplayOrder, CreatedBy)
    VALUES 
        (@RackModuleId, 'Indoor Rack', 'RACK-INDOOR', 'Indoor equipment rack', 1, 1, 'System'),
        (@RackModuleId, 'Outdoor Rack', 'RACK-OUTDOOR', 'Outdoor equipment rack', 1, 2, 'System')
    
    -- UPS Devices (From UPSModel.cs - UPSType enum)
    INSERT INTO Devices (DeviceModuleId, DeviceName, DeviceCode, Description, IsActive, DisplayOrder, CreatedBy)
    VALUES 
        (@UPSModuleId, 'Online UPS', 'UPS-ONLINE', 'Online/Double-conversion UPS', 1, 1, 'System'),
        (@UPSModuleId, 'Offline UPS', 'UPS-OFFLINE', 'Offline/Standby UPS', 1, 2, 'System'),
        (@UPSModuleId, 'Line Interactive UPS', 'UPS-LINE-INTERACTIVE', 'Line-interactive UPS', 1, 3, 'System')
    
    -- Cable Devices (From CableModel.cs - CableType enum)
    INSERT INTO Devices (DeviceModuleId, DeviceName, DeviceCode, Description, IsActive, DisplayOrder, CreatedBy)
    VALUES 
        (@CableModuleId, 'Fiber Optic Cable', 'CABLE-FIBER', 'Fiber optic communication cable', 1, 1, 'System'),
        (@CableModuleId, 'Cat6 Cable', 'CABLE-CAT6', 'Category 6 Ethernet cable', 1, 2, 'System'),
        (@CableModuleId, 'Cat5e Cable', 'CABLE-CAT5E', 'Category 5e Ethernet cable', 1, 3, 'System'),
        (@CableModuleId, 'Coaxial Cable', 'CABLE-COAX', 'Coaxial communication cable', 1, 4, 'System')
    
    -- Traffic Availability (From TrafficAvailabilityModel.cs - TrafficType enum)
    INSERT INTO Devices (DeviceModuleId, DeviceName, DeviceCode, Description, IsActive, DisplayOrder, CreatedBy)
    VALUES 
        (@TrafficModuleId, 'High Traffic', 'TRAFFIC-HIGH', 'High traffic volume area', 1, 1, 'System'),
        (@TrafficModuleId, 'Medium Traffic', 'TRAFFIC-MEDIUM', 'Medium traffic volume area', 1, 2, 'System'),
        (@TrafficModuleId, 'Low Traffic', 'TRAFFIC-LOW', 'Low traffic volume area', 1, 3, 'System')
    
    -- Announcement Devices (From AnnouncementsModel.cs - AnnouncementType enum)
    INSERT INTO Devices (DeviceModuleId, DeviceName, DeviceCode, Description, IsActive, DisplayOrder, CreatedBy)
    VALUES 
        (@AnnouncementModuleId, 'Speaker System', 'ANN-SPEAKER', 'Public address speaker system', 1, 1, 'System'),
        (@AnnouncementModuleId, 'Amplifier', 'ANN-AMPLIFIER', 'Audio amplifier system', 1, 2, 'System'),
        (@AnnouncementModuleId, 'Microphone', 'ANN-MICROPHONE', 'Announcement microphone', 1, 3, 'System')
    
    -- Implementation Type (From ImplementationTypeModel.cs - ImplementationType enum)
    INSERT INTO Devices (DeviceModuleId, DeviceName, DeviceCode, Description, IsActive, DisplayOrder, CreatedBy)
    VALUES 
        (@ImplementationModuleId, 'New Installation', 'IMPL-NEW', 'Fresh installation of new equipment', 1, 1, 'System'),
        (@ImplementationModuleId, 'Upgrade', 'IMPL-UPGRADE', 'Upgrade of existing equipment', 1, 2, 'System'),
        (@ImplementationModuleId, 'Replacement', 'IMPL-REPLACE', 'Replacement of old equipment', 1, 3, 'System'),
        (@ImplementationModuleId, 'Maintenance', 'IMPL-MAINT', 'Maintenance work', 1, 4, 'System')
    
    -- Pole Infrastructure (From PoleInfrastructureModel.cs - PoleType enum)
    INSERT INTO Devices (DeviceModuleId, DeviceName, DeviceCode, Description, IsActive, DisplayOrder, CreatedBy)
    VALUES 
        (@PoleModuleId, 'Steel Pole', 'POLE-STEEL', 'Steel infrastructure pole', 1, 1, 'System'),
        (@PoleModuleId, 'Concrete Pole', 'POLE-CONCRETE', 'Concrete infrastructure pole', 1, 2, 'System'),
        (@PoleModuleId, 'Wooden Pole', 'POLE-WOOD', 'Wooden infrastructure pole', 1, 3, 'System'),
        (@PoleModuleId, 'Gantry', 'POLE-GANTRY', 'Overhead gantry structure', 1, 4, 'System')
    
    PRINT 'Sample devices inserted successfully'
END
ELSE
BEGIN
    PRINT 'Sample devices already exist'
END
GO

-- =============================================
-- Verify Installation
-- =============================================
PRINT '============================================='
PRINT 'Installation Summary:'
PRINT '============================================='

SELECT 
    dm.ModuleName,
    COUNT(d.Id) AS DeviceCount
FROM DeviceModules dm
LEFT JOIN Devices d ON dm.Id = d.DeviceModuleId
GROUP BY dm.ModuleName
ORDER BY dm.ModuleName

PRINT '============================================='
SELECT COUNT(*) AS TotalDevices FROM Devices
SELECT COUNT(*) AS ActiveDevices FROM Devices WHERE IsActive = 1
PRINT '============================================='
PRINT 'Installation completed successfully!'
PRINT '============================================='
GO
