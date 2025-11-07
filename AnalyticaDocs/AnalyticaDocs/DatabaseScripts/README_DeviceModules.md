# Device Modules Database Setup

## Overview
This document describes the database setup for the Device Modules feature in the Survey Application.

## Files Created

### 1. SQL Script
**File:** `DeviceModules_Table_And_SP.sql`
- Creates `DeviceModules` table
- Creates `SpDeviceModules` stored procedure
- Inserts sample data with 13 device module types

### 2. Repository Interface
**File:** `Repo/IDeviceModules.cs`
- Defines contract for Device Modules data operations
- Methods: GetAllModules, GetModuleById, GetActiveModules, AddModule, UpdateModule, DeleteModule

### 3. Repository Implementation
**File:** `Repo/DeviceModulesRepo.cs`
- Implements IDeviceModules interface
- Uses ADO.NET with stored procedures
- Handles database connections and data mapping

### 4. Controller Updates
**File:** `Controllers/DeviceModulesController.cs`
- Updated to use dependency injection for IDeviceModules
- Removed mock data methods
- All CRUD operations now connected to database

### 5. Dependency Injection
**File:** `Program.cs`
- Added: `builder.Services.AddScoped<IDeviceModules, DeviceModulesRepo>();`

## Installation Steps

### Step 1: Run SQL Script
1. Open SQL Server Management Studio (SSMS)
2. Connect to your SQL Server instance
3. Open `DeviceModules_Table_And_SP.sql`
4. Ensure you're connected to the `VLAccess` database
5. Execute the script (F5)

The script will:
- Create the `DeviceModules` table if it doesn't exist
- Create the `SpDeviceModules` stored procedure
- Insert sample data for 13 device modules
- Display installation summary

### Step 2: Verify Database Objects

```sql
-- Verify table exists
SELECT * FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_NAME = 'DeviceModules'

-- Verify stored procedure exists
SELECT * FROM INFORMATION_SCHEMA.ROUTINES 
WHERE ROUTINE_NAME = 'SpDeviceModules'

-- Check sample data
SELECT * FROM DeviceModules
```

### Step 3: Test Application
1. Run the application: `dotnet run`
2. Login as Super Admin (Role 101)
3. Navigate to Admin > Device Modules
4. Test CRUD operations:
   - View list of modules
   - Create new module
   - Edit existing module
   - View module details
   - Delete module (soft delete)

## Database Schema

### DeviceModules Table
| Column | Type | Nullable | Default | Description |
|--------|------|----------|---------|-------------|
| Id | int | No | IDENTITY | Primary key |
| ModuleName | nvarchar(100) | No | - | Name of the device module |
| Description | nvarchar(500) | Yes | NULL | Module description |
| IsActive | bit | No | 1 | Active status |
| CreatedDate | datetime | Yes | GETDATE() | Creation timestamp |
| CreatedBy | nvarchar(100) | Yes | NULL | User who created |
| ModifiedDate | datetime | Yes | NULL | Last modification timestamp |
| ModifiedBy | nvarchar(100) | Yes | NULL | User who last modified |

### Stored Procedure Parameters

**SpDeviceModules** accepts the following parameters:

| Parameter | Type | Description |
|-----------|------|-------------|
| @SpType | INT | Operation type (1-7) |
| @Id | INT | Module ID (optional) |
| @ModuleName | NVARCHAR(100) | Module name (optional) |
| @Description | NVARCHAR(500) | Description (optional) |
| @IsActive | BIT | Active status (default: 1) |
| @CreatedBy | NVARCHAR(100) | Creator username (optional) |
| @ModifiedBy | NVARCHAR(100) | Modifier username (optional) |

### SpType Values:
- **1** = Get All Modules
- **2** = Get Module By Id
- **3** = Get Active Modules Only
- **4** = Insert New Module
- **5** = Update Existing Module
- **6** = Soft Delete (Set IsActive = 0)
- **7** = Hard Delete (Permanent removal)

## Sample Data
The script automatically inserts 13 device modules:
1. Camera
2. Network Switch
3. UPS
4. Rack
5. Patch Panel
6. Transceiver
7. Cable
8. Announcement
9. Implementation Type
10. Pole Infrastructure
11. General Info
12. Traffic Availability
13. Sub Location

## Code Integration

### Controller Usage Example
```csharp
public class DeviceModulesController : Controller
{
    private readonly IDeviceModules _deviceModulesRepo;
    
    public DeviceModulesController(IDeviceModules deviceModulesRepo)
    {
        _deviceModulesRepo = deviceModulesRepo;
    }
    
    public IActionResult Index()
    {
        var modules = _deviceModulesRepo.GetAllModules();
        return View(modules);
    }
}
```

### Repository Method Examples
```csharp
// Get all modules
var allModules = _deviceModulesRepo.GetAllModules();

// Get module by ID
var module = _deviceModulesRepo.GetModuleById(1);

// Get only active modules
var activeModules = _deviceModulesRepo.GetActiveModules();

// Add new module
var newModule = new DeviceModuleModel 
{ 
    ModuleName = "New Module",
    Description = "Description",
    IsActive = true,
    CreatedBy = "admin@example.com"
};
bool success = _deviceModulesRepo.AddModule(newModule);

// Update module
module.ModuleName = "Updated Name";
module.ModifiedBy = "admin@example.com";
bool updated = _deviceModulesRepo.UpdateModule(module);

// Delete module (soft delete)
bool deleted = _deviceModulesRepo.DeleteModule(1, "admin@example.com");
```

## Testing

### Manual Testing Checklist
- [ ] Database table created successfully
- [ ] Stored procedure created successfully
- [ ] Sample data inserted (13 records)
- [ ] Application builds without errors
- [ ] Can view list of device modules
- [ ] Can create new device module
- [ ] Can edit existing device module
- [ ] Can view device module details
- [ ] Can delete device module (soft delete)
- [ ] Statistics displayed correctly (Total, Active, Inactive)
- [ ] Search functionality works
- [ ] TempData messages display correctly

### SQL Testing Queries
```sql
-- Test Get All
EXEC SpDeviceModules @SpType = 1

-- Test Get By Id
EXEC SpDeviceModules @SpType = 2, @Id = 1

-- Test Get Active
EXEC SpDeviceModules @SpType = 3

-- Test Insert
EXEC SpDeviceModules 
    @SpType = 4, 
    @ModuleName = 'Test Module',
    @Description = 'Test Description',
    @IsActive = 1,
    @CreatedBy = 'TestUser'

-- Test Update
EXEC SpDeviceModules 
    @SpType = 5,
    @Id = 1,
    @ModuleName = 'Updated Module',
    @Description = 'Updated Description',
    @IsActive = 1,
    @ModifiedBy = 'TestUser'

-- Test Soft Delete
EXEC SpDeviceModules 
    @SpType = 6,
    @Id = 1,
    @ModifiedBy = 'TestUser'
```

## Troubleshooting

### Common Issues

**Issue:** Table already exists error
```
Solution: The script checks for existing table and skips creation
```

**Issue:** Stored procedure syntax error
```
Solution: Ensure you're running on SQL Server 2016 or later
```

**Issue:** Dependency injection error
```
Solution: Verify Program.cs has the correct registration:
builder.Services.AddScoped<IDeviceModules, DeviceModulesRepo>();
```

**Issue:** Connection string error
```
Solution: Verify DBConnection.cs has correct connection string for VLAccess database
```

## Next Steps
After successful setup:
1. ✅ Device Modules CRUD operations are fully functional
2. ✅ Data persists to database
3. ✅ Audit fields track who created/modified records
4. Ready to extend for dynamic device selection features
5. Ready to link with Survey Response system

## Maintenance
- Regularly backup the DeviceModules table
- Monitor for inactive modules and archive if needed
- Update sample data as new device types are added
- Review and optimize stored procedure performance periodically
