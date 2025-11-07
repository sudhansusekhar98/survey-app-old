-- ============================================
-- Verification Script for Implementation Type Setup
-- ============================================

-- Check if Implementation Type module exists
PRINT '1. Checking DeviceModules for "Implementation Type"...'
SELECT 
    Id,
    ModuleName,
    Description,
    IsActive,
    CreatedDate
FROM DeviceModules 
WHERE ModuleName LIKE '%Implementation%'

IF NOT EXISTS (SELECT 1 FROM DeviceModules WHERE ModuleName = 'Implementation Type')
BEGIN
    PRINT 'ERROR: Implementation Type module NOT found in DeviceModules table!'
    PRINT 'Please run DeviceModules_Table_And_SP.sql script first'
END
ELSE
BEGIN
    PRINT 'SUCCESS: Implementation Type module found'
    
    -- Get the module ID
    DECLARE @ModuleId INT
    SELECT @ModuleId = Id FROM DeviceModules WHERE ModuleName = 'Implementation Type'
    
    -- Check if devices exist for this module
    PRINT ''
    PRINT '2. Checking Devices for Implementation Type module...'
    SELECT 
        d.Id,
        d.DeviceName,
        d.DeviceCode,
        d.Description,
        d.IsActive,
        d.DisplayOrder
    FROM Devices d
    WHERE d.DeviceModuleId = @ModuleId
    ORDER BY d.DisplayOrder
    
    DECLARE @DeviceCount INT
    SELECT @DeviceCount = COUNT(*) FROM Devices WHERE DeviceModuleId = @ModuleId
    
    IF @DeviceCount = 0
    BEGIN
        PRINT ''
        PRINT 'ERROR: No devices found for Implementation Type module!'
        PRINT 'Please run Devices_Table_And_SP.sql script'
    END
    ELSE
    BEGIN
        PRINT ''
        PRINT 'SUCCESS: Found ' + CAST(@DeviceCount AS NVARCHAR(10)) + ' devices for Implementation Type'
        
        -- Verify active devices
        DECLARE @ActiveCount INT
        SELECT @ActiveCount = COUNT(*) FROM Devices WHERE DeviceModuleId = @ModuleId AND IsActive = 1
        PRINT 'Active devices: ' + CAST(@ActiveCount AS NVARCHAR(10))
    END
END

-- Additional diagnostic information
PRINT ''
PRINT '3. All DeviceModules in database:'
SELECT 
    Id,
    ModuleName,
    IsActive,
    (SELECT COUNT(*) FROM Devices WHERE DeviceModuleId = DeviceModules.Id) AS DeviceCount
FROM DeviceModules
ORDER BY ModuleName
