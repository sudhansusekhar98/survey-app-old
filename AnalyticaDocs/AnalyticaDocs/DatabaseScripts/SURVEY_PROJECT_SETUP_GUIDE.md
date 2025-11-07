# Survey Project Setup - Implementation Guide

## Overview
Created two new pages for setting up survey project details during assignment:
1. **Implementation Type Selection** - Choose implementation type from database
2. **General Information** - Enter project details

## Files Created/Modified

### 1. Controller Changes
**File:** `Controllers/SurveyAssignmentController.cs`
- Added dependency injection for `IDeviceModules`
- Added `ImplementationType()` GET and POST methods
- Added `GeneralInfo()` GET and POST methods
- Modified `Create()` POST to redirect to ImplementationType page after assignment

### 2. Models Added
**File:** `Models/SurveyAssignmentModels.cs`
- `ImplementationTypeOption` - Holds implementation type data from database
- `SurveyImplementationTypeViewModel` - View model for implementation type page
- `SurveyGeneralInfoViewModel` - View model for general info page with validation

### 3. Repository Interfaces Updated
**File:** `Repo/ISurveyAssignment.cs`
- Added `SaveImplementationTypeAsync()` method
- Added `SaveGeneralInfoAsync()` method

**File:** `Repo/IDeviceModules.cs`
- Added `GetModuleByCodeAsync()` method
- Added `GetDevicesByModuleIdAsync()` method

### 4. Repository Implementations
**File:** `Repo/SurveyAssignmentRepo.cs`
- Implemented `SaveImplementationTypeAsync()` - Calls `SpSaveSurveyImplementationType`
- Implemented `SaveGeneralInfoAsync()` - Calls `SpSaveSurveyGeneralInfo`

**File:** `Repo/DeviceModulesRepo.cs`
- Implemented `GetModuleByCodeAsync()` - Gets module by code (e.g., "IMPL")
- Implemented `GetDevicesByModuleIdAsync()` - Gets all devices for a module

### 5. Views Created
**File:** `Views/SurveyAssignment/ImplementationType.cshtml`
- Radio button selection for implementation types
- Fetches options from database (Devices table where ModuleCode = 'IMPL')
- Icons dynamically assigned based on type code
- Green theme styling

**File:** `Views/SurveyAssignment/GeneralInfo.cshtml`
- Form with project information (ProjectName, SiteName, Location, GPS)
- Client information (ClientName, ContactPerson, ContactNumber)
- Additional remarks field
- Full validation with required fields
- Green theme styling

### 6. Database Scripts
**File:** `DatabaseScripts/Survey_Project_Setup_SPs.sql`
- `SpSaveSurveyImplementationType` - Saves selected implementation type
- `SpSaveSurveyGeneralInfo` - Saves general project information
- Adds `ImplementationTypeDeviceId` column to `SurveyData_ImplementationType` table

## Workflow

```
Survey Assignment Flow:
1. Super Admin creates assignment (Select survey + team members)
   ↓
2. Implementation Type page (NEW - fetches from DB)
   - Shows: New Installation, Upgrade, Replacement, Maintenance
   - Source: Devices table where DeviceModuleId = IMPL module
   ↓
3. General Info page (NEW)
   - Project Name*, Site Name*, Location* (required)
   - GPS Coordinates, Client Name, Contact Person, Contact Number
   - Remarks
   ↓
4. Back to Assignment List
   - Survey is now fully configured and assigned
```

## Database Structure

### Implementation Types (from Devices table)
```sql
DeviceModuleId = (IMPL module ID)
Devices:
- IMPL-NEW: New Installation
- IMPL-UPGRADE: Upgrade
- IMPL-REPLACE: Replacement
- IMPL-MAINT: Maintenance
```

### Tables Affected
1. **SurveyData_ImplementationType**
   - Stores: SurveyId, ImplementationTypeDeviceId

2. **SurveyData_GeneralInfo**
   - Stores: SurveyId, ProjectName, SiteName, Location, GPS, Client info, Remarks

## Key Features

✅ **Database-Driven Implementation Types**
   - No hardcoded values
   - Admin can manage via Device Modules admin page
   
✅ **Validation**
   - Required fields: ProjectName, SiteName, Location
   - Max length validations on all fields
   - Client-side and server-side validation

✅ **Green Theme**
   - Consistent with new application theme
   - Modern, clean UI with gradients

✅ **User Experience**
   - Clear workflow with back buttons
   - Progress indication
   - Success/error messages
   - Icons for visual clarity

## Next Steps

1. **Run the SQL script:**
   ```bash
   cd DatabaseScripts
   sqlcmd -S YOUR_SERVER -d VLAccess -i Survey_Project_Setup_SPs.sql
   ```

2. **Update existing stored procedures (if needed):**
   - Ensure `SpDeviceModules` supports `@SpType = 7` (Get by Code)
   - Ensure `SpDevices` supports `@SpType = 2` (Get by Module)

3. **Test the workflow:**
   - Create a new survey assignment
   - Select implementation type
   - Fill general information
   - Verify data is saved correctly

## Notes

- Implementation types are fetched from the database dynamically
- Super Admin only has access to configure survey projects
- The workflow ensures all required information is collected before assignment
- Survey status is updated to "Assigned" after general info is saved
