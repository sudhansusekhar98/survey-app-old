# Devices Database Setup and Integration

## Overview
This document describes the Devices table setup and integration with DeviceModules. The Devices table contains all individual devices that belong to each Device Module, with a foreign key relationship.

## Database Structure

### Devices Table Schema
| Column | Type | Nullable | Default | Description |
|--------|------|----------|---------|-------------|
| Id | int | No | IDENTITY | Primary key |
| DeviceModuleId | int | No | - | Foreign key to DeviceModules table |
| DeviceName | nvarchar(200) | No | - | Name of the device |
| DeviceCode | nvarchar(50) | Yes | NULL | Device code/SKU |
| Description | nvarchar(500) | Yes | NULL | Device description |
| Specifications | nvarchar(1000) | Yes | NULL | Technical specifications |
| IsActive | bit | No | 1 | Active status |
| DisplayOrder | int | Yes | 0 | Sort order for display |
| CreatedDate | datetime | Yes | GETDATE() | Creation timestamp |
| CreatedBy | nvarchar(100) | Yes | NULL | User who created |
| ModifiedDate | datetime | Yes | NULL | Last modification timestamp |
| ModifiedBy | nvarchar(100) | Yes | NULL | User who last modified |

### Foreign Key Relationship
```sql
CONSTRAINT [FK_Devices_DeviceModules] FOREIGN KEY([DeviceModuleId])
    REFERENCES [dbo].[DeviceModules] ([Id])
    ON UPDATE CASCADE
    ON DELETE CASCADE
```

### Indexes
- **Primary Key:** `PK_Devices` on `Id`
- **Index:** `IX_Devices_DeviceModuleId` on `DeviceModuleId` (for better join performance)
- **Index:** `IX_Devices_IsActive` on `IsActive` (for filtering active devices)

## Installed Devices (38 Total)

### Camera Module (6 devices)
1. ALPR Camera (`CAM-ALPR`)
2. Bullet Camera (`CAM-BULLET`)
3. Dome Camera (`CAM-DOME`)
4. PTZ Camera (`CAM-PTZ`)
5. Thermal Camera (`CAM-THERMAL`)
6. FRS - Facial Recognition System (`CAM-FRS`)

### Network Switch Module (4 devices)
1. Multi SFP (`SW-MULTI-SFP`)
2. 4 Port SFP (`SW-4PORT-SFP`)
3. 2 Port SFP (`SW-2PORT-SFP`)
4. 24 Port Switch (`SW-24PORT`)

### Transceiver Module (3 devices)
1. SFP (`TRANS-SFP`)
2. SFP+ (`TRANS-SFP-PLUS`)
3. GBIC (`TRANS-GBIC`)

### Patch Panel Module (2 devices)
1. Copper Patch Panel (`PP-COPPER`)
2. Fiber Patch Panel LIU (`PP-FIBER-LIU`)

### Rack Module (2 devices)
1. Indoor Rack (`RACK-INDOOR`)
2. Outdoor Rack (`RACK-OUTDOOR`)

### UPS Module (3 devices)
1. Online UPS (`UPS-ONLINE`)
2. Offline UPS (`UPS-OFFLINE`)
3. Line Interactive UPS (`UPS-LINE-INTERACTIVE`)

### Cable Module (4 devices)
1. Fiber Optic Cable (`CABLE-FIBER`)
2. Cat6 Cable (`CABLE-CAT6`)
3. Cat5e Cable (`CABLE-CAT5E`)
4. Coaxial Cable (`CABLE-COAX`)

### Traffic Availability Module (3 devices)
1. High Traffic (`TRAFFIC-HIGH`)
2. Medium Traffic (`TRAFFIC-MEDIUM`)
3. Low Traffic (`TRAFFIC-LOW`)

### Announcement Module (3 devices)
1. Speaker System (`ANN-SPEAKER`)
2. Amplifier (`ANN-AMPLIFIER`)
3. Microphone (`ANN-MICROPHONE`)

### Implementation Type Module (4 devices)
1. New Installation (`IMPL-NEW`)
2. Upgrade (`IMPL-UPGRADE`)
3. Replacement (`IMPL-REPLACE`)
4. Maintenance (`IMPL-MAINT`)

### Pole Infrastructure Module (4 devices)
1. Steel Pole (`POLE-STEEL`)
2. Concrete Pole (`POLE-CONCRETE`)
3. Wooden Pole (`POLE-WOOD`)
4. Gantry (`POLE-GANTRY`)

## Files Created

### 1. SQL Script
**File:** `DatabaseScripts/Devices_Table_And_SP.sql` (500+ lines)
- Creates `Devices` table with foreign key to `DeviceModules`
- Creates `SpDevices` stored procedure with 9 operation types
- Inserts 38 sample devices linked to their respective modules
- Creates indexes for performance optimization

### 2. Device Model
**File:** `Models/DeviceModulesModel/DeviceModel.cs`
- `DeviceModel` - Main device entity
- `DeviceSelectItem` - For dropdown selections
- `DeviceManagementViewModel` - For Index page
- `DeviceListItem` - For table display
- `DeviceCRUDViewModel` - For Create/Edit forms
- `DeviceModuleSelectItem` - Module dropdown (reusable)

### 3. Repository Interface
**File:** `Repo/IDevices.cs`
- Defines 9 methods for device operations
- GetAllDevices, GetDeviceById, GetDevicesByModuleId
- GetActiveDevices, GetActiveDevicesByModuleId
- GetDevicesForDropdown (for AJAX)
- AddDevice, UpdateDevice, DeleteDevice

### 4. Repository Implementation
**File:** `Repo/DevicesRepo.cs` (360+ lines)
- Implements IDevices interface
- Uses ADO.NET with stored procedures
- Includes helper method `MapDeviceFromReader`
- Proper null handling for all nullable fields

### 5. Controller
**File:** `Controllers/DevicesController.cs` (310+ lines)
- Complete CRUD operations for devices
- Index with optional module filtering
- AJAX endpoint: `GetDevicesByModule(int moduleId)`
- Create, Edit, Delete, Details actions
- Session-based audit tracking

### 6. Updated Files
- `Repo/IDeviceModules.cs` - Added `GetModulesForDropdown()` method
- `Repo/DeviceModulesRepo.cs` - Implemented `GetModulesForDropdown()`
- `Program.cs` - Added `builder.Services.AddScoped<IDevices, DevicesRepo>();`

## Stored Procedure Operations

**SpDevices** accepts these @SpType values:

| SpType | Operation | Description |
|--------|-----------|-------------|
| 1 | Get All | Returns all devices with module names |
| 2 | Get By Id | Returns single device by Id |
| 3 | Get By Module Id | Returns all devices for a specific module |
| 4 | Get Active | Returns only active devices |
| 5 | Get Active By Module Id | Returns active devices for a specific module |
| 6 | Insert | Creates new device |
| 7 | Update | Updates existing device |
| 8 | Soft Delete | Sets IsActive = 0 |
| 9 | Hard Delete | Permanently removes device |

## API Endpoints

### Web Actions
- `GET /Devices` - List all devices
- `GET /Devices?moduleId=1` - List devices filtered by module
- `GET /Devices/Create` - Show create form
- `POST /Devices/Create` - Submit new device
- `GET /Devices/Edit/5` - Show edit form
- `POST /Devices/Edit/5` - Update device
- `GET /Devices/Delete/5` - Show delete confirmation
- `POST /Devices/Delete/5` - Confirm deletion
- `GET /Devices/Details/5` - Show device details

### AJAX Endpoint
- `GET /Devices/GetDevicesByModule?moduleId=1` - Returns JSON list of devices for dropdown

**Response Format:**
```json
{
  "success": true,
  "data": [
    {
      "id": 1,
      "deviceName": "ALPR Camera",
      "deviceCode": "CAM-ALPR",
      "deviceModuleId": 1
    }
  ]
}
```

## Usage Examples

### Get Devices for Dropdown (AJAX)
```javascript
$('#deviceModuleId').change(function() {
    var moduleId = $(this).val();
    $.get('/Devices/GetDevicesByModule', { moduleId: moduleId }, function(response) {
        if (response.success) {
            var deviceSelect = $('#deviceId');
            deviceSelect.empty();
            deviceSelect.append('<option value="">Select Device</option>');
            $.each(response.data, function(i, device) {
                deviceSelect.append($('<option>', {
                    value: device.id,
                    text: device.deviceName + (device.deviceCode ? ' (' + device.deviceCode + ')' : '')
                }));
            });
        }
    });
});
```

### Repository Usage in Controller
```csharp
// Get all devices for a module
var devices = _devicesRepo.GetDevicesByModuleId(moduleId);

// Get active devices for dropdown
var deviceList = _devicesRepo.GetDevicesForDropdown(moduleId);

// Add new device
var device = new DeviceModel 
{
    DeviceModuleId = 1,
    DeviceName = "New Device",
    DeviceCode = "DEV-001",
    IsActive = true,
    DisplayOrder = 1,
    CreatedBy = "admin@example.com"
};
bool success = _devicesRepo.AddDevice(device);

// Update device
device.DeviceName = "Updated Name";
device.ModifiedBy = "admin@example.com";
_devicesRepo.UpdateDevice(device);

// Delete device (soft delete)
_devicesRepo.DeleteDevice(deviceId, "admin@example.com");
```

## Testing

### Verify Database Setup
```sql
-- Check device count by module
SELECT 
    dm.ModuleName,
    COUNT(d.Id) AS DeviceCount
FROM DeviceModules dm
LEFT JOIN Devices d ON dm.Id = d.DeviceModuleId
GROUP BY dm.ModuleName
ORDER BY dm.ModuleName

-- Check specific module devices
SELECT * FROM Devices WHERE DeviceModuleId = 1 -- Camera devices

-- Test stored procedure
EXEC SpDevices @SpType = 3, @DeviceModuleId = 1 -- Get Camera devices
```

### Test AJAX Endpoint
```bash
curl http://localhost:5016/Devices/GetDevicesByModule?moduleId=1
```

### Manual Testing Checklist
- [ ] Database table created successfully
- [ ] Stored procedure created successfully  
- [ ] 38 devices inserted across 13 modules
- [ ] Foreign key constraint working
- [ ] Application builds without errors
- [ ] Can view list of devices
- [ ] Can filter devices by module
- [ ] AJAX endpoint returns correct devices for selected module
- [ ] Can create new device
- [ ] Can edit existing device
- [ ] Can delete device (soft delete)
- [ ] Audit fields populate correctly

## Integration with Survey Forms

The Devices table is now ready to be used in:

1. **Dynamic Device Selection** - Survey forms can load devices based on selected module
2. **Survey Responses** - Link survey responses to specific devices
3. **Reporting** - Generate reports showing device usage across surveys
4. **Inventory Management** - Track device installations and status

### Example: Dynamic Form Integration
```csharp
// In SurveyResponse controller
public IActionResult Create()
{
    var viewModel = new SurveyResponseViewModel
    {
        AvailableModules = _deviceModulesRepo.GetModulesForDropdown(),
        AvailableDevices = new List<DeviceSelectItem>() // Empty initially
    };
    return View(viewModel);
}

// AJAX handler
[HttpGet]
public JsonResult GetDevicesByModule(int moduleId)
{
    var devices = _devicesRepo.GetDevicesForDropdown(moduleId);
    return Json(new { success = true, data = devices });
}
```

## Next Steps

1. ✅ Devices table and stored procedures created
2. ✅ Repository pattern implemented
3. ✅ Controller with CRUD operations created
4. ✅ AJAX endpoint for dynamic device loading
5. 🔄 Create views for Devices CRUD (optional)
6. 🔄 Integrate with Survey Response forms
7. 🔄 Add device selection to existing survey modules

## Maintenance

- **Adding New Devices:** Use the Admin panel or SQL INSERT statements
- **Backup:** Regularly backup Devices table along with DeviceModules
- **Performance:** Indexes are in place for optimal query performance
- **Audit Trail:** All create/modify operations track user and timestamp
