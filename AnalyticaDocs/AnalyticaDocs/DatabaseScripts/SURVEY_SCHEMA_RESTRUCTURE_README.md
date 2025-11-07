# Survey Schema Restructuring Documentation

## Overview
This document explains the restructured survey database schema where the `Surveys` table is the single source of truth for all survey data, and `SurveyAssignments` acts as a linking table for team assignments.

---

## Schema Design Philosophy

### Before Restructuring:
- ❌ Survey data scattered across multiple tables
- ❌ Duplicate columns in Surveys and SurveyAssignments
- ❌ Confusion about data ownership
- ❌ Difficulty tracking who can modify surveys

### After Restructuring:
- ✅ **Single source of truth**: `Surveys` table contains ALL survey data
- ✅ **Clear ownership**: Survey creator owns the data
- ✅ **Assignment as relationship**: `SurveyAssignments` links surveys to team members
- ✅ **Access control**: Creator + assigned members + admins can access

---

## Database Tables

### 1. Surveys Table (Master Record)
**Purpose**: Single source of truth for all survey information

```sql
[Id] INT IDENTITY PRIMARY KEY
[SurveyNumber] NVARCHAR(50) UNIQUE NOT NULL
[CreatedBy] NVARCHAR(100) NOT NULL
[CreatedDate] DATETIME NOT NULL
[LastModifiedBy] NVARCHAR(100) NULL
[LastModifiedDate] DATETIME NULL
[Status] NVARCHAR(20) NOT NULL  -- 'Pending', 'Completed'
[CompletedDate] DATETIME NULL
[TotalSteps] INT NOT NULL DEFAULT 14
[CompletedSteps] INT NOT NULL DEFAULT 0
[IsActive] BIT NOT NULL DEFAULT 1

-- Implementation Type Data (Step 1)
[ImplementationType] NVARCHAR(100) NULL
[ImplementationDescription] NVARCHAR(2000) NULL

-- General Info Data (Step 2)
[DateOfSurvey] DATETIME NULL
[SurveyTeamName] NVARCHAR(200) NULL
[SurveyTeamContact] NVARCHAR(50) NULL
[ImplementationAgencyName] NVARCHAR(200) NULL
[LocationSiteName] NVARCHAR(200) NULL
[CityDistrict] NVARCHAR(100) NULL
[ZoneSectorWardNumber] NVARCHAR(100) NULL
[ScopeOfWork] NVARCHAR(MAX) NULL
[Latitude] NVARCHAR(50) NULL
[Longitude] NVARCHAR(50) NULL
[MapMarking] NVARCHAR(MAX) NULL

-- Project Information
[ProjectName] NVARCHAR(300) NULL
[ClientContactName] NVARCHAR(200) NULL
[ClientContactNumber] NVARCHAR(20) NULL
[ClientEmail] NVARCHAR(100) NULL
[ProjectReferenceNumber] NVARCHAR(100) NULL

-- Assignment Tracking
[AssignedToCount] INT NOT NULL DEFAULT 0  -- Denormalized for performance
```

**Key Points**:
- Contains ALL survey data from all 14 sections
- Creator has full modify/resume access
- Admins (100, 101) have access to all surveys
- Survey lifecycle: Created → Assigned (optional) → In Progress → Completed

---

### 2. SurveyAssignments Table (Linking Table)
**Purpose**: Links surveys to team members for collaboration

```sql
[Id] INT IDENTITY PRIMARY KEY
[SurveyId] INT NOT NULL FK -> Surveys(Id)
[AssignedBy] VARCHAR(50) NOT NULL  -- Super Admin/Admin who assigned
[AssignedDate] DATETIME NOT NULL
[DueDate] DATETIME NULL
[Priority] VARCHAR(20) NULL  -- 'Low', 'Medium', 'High', 'Urgent'
[Notes] NVARCHAR(500) NULL
[Status] VARCHAR(20) NOT NULL  -- 'Assigned', 'In Progress', 'Completed', 'Cancelled'
[IsActive] CHAR(1) NOT NULL DEFAULT 'Y'
```

**Key Points**:
- Multiple assignments can reference the same survey
- Does NOT duplicate survey data
- Tracks assignment metadata only (who assigned, when, priority, etc.)
- Assignment status is separate from survey status

---

### 3. SurveyTeamMembers Table (Many-to-Many)
**Purpose**: Maps team members to survey assignments

```sql
[Id] INT IDENTITY PRIMARY KEY
[AssignmentId] INT NOT NULL FK -> SurveyAssignments(Id)
[UserId] VARCHAR(50) NOT NULL
[UserName] VARCHAR(100) NOT NULL
[UserRole] VARCHAR(50) NOT NULL
[AssignedDate] DATETIME NOT NULL
[IsActive] CHAR(1) NOT NULL DEFAULT 'Y'
```

**Key Points**:
- Links users to survey assignments
- One assignment can have multiple team members
- Team members get access to modify the survey

---

## Access Control Matrix

| User Type | Can Create | Can View | Can Modify | Can Assign | Can Delete |
|-----------|------------|----------|------------|------------|------------|
| **Survey Creator** | ✅ | ✅ Own surveys | ✅ Own surveys | ❌ | ✅ Own surveys |
| **Assigned Team Member** | ✅ | ✅ Assigned surveys | ✅ Assigned surveys | ❌ | ❌ |
| **Admin (101)** | ✅ | ✅ All surveys | ✅ All surveys | ✅ | ✅ All surveys |
| **Super Admin (100)** | ✅ | ✅ All surveys | ✅ All surveys | ✅ | ✅ All surveys |
| **Regular User** | ✅ | ✅ Own surveys | ✅ Own surveys | ❌ | ✅ Own surveys |

---

## Workflow Examples

### Example 1: User Creates and Completes Survey (No Assignment)
```
1. User clicks "Start New Survey"
   → System calls SpCreateOrGetSurvey(@UserId, @ForceNew=1)
   → New record created in Surveys table
   
2. User fills Implementation Type (Step 1)
   → System calls SpSaveSurveyImplementationType
   → Updates Surveys.ImplementationType
   
3. User fills General Info (Step 2)
   → System calls SpSaveSurveyGeneralInfo
   → Updates Surveys table with location, team info, etc.
   
4. User continues through 14 sections
   → Each section updates Surveys table or related tables
   → User can pause and resume anytime
   
5. User completes all 14 sections
   → Surveys.Status = 'Completed'
   → Surveys.CompletedDate = GETDATE()
```

**Key Points**:
- Survey data lives in Surveys table only
- No assignment record created
- User has full access to modify
- Admin can view through SpGetDashboardStats

---

### Example 2: Admin Assigns Survey to Team
```
1. Survey created and Steps 1-2 completed (as above)

2. Admin goes to "Assign Survey" screen
   → System calls SpGetAvailableSurveysForAssignment
   → Shows surveys with Steps 1-2 completed
   
3. Admin selects survey and team members
   → System calls SpCreateSurveyAssignment
   → Creates record in SurveyAssignments
   → Creates records in SurveyTeamMembers
   → Updates Surveys.AssignedToCount
   
4. Team members see survey in their list
   → SpGetSurveyListWithStatus filters by UserId
   → Shows surveys where:
     - CreatedBy = UserId OR
     - UserId IN (SELECT UserId FROM SurveyTeamMembers)
   
5. Team members collaborate on survey
   → Each can modify the survey data
   → All changes tracked in Surveys.LastModifiedBy
   
6. Team completes survey
   → Surveys.Status = 'Completed'
   → SurveyAssignments.Status = 'Completed'
```

**Key Points**:
- Survey data remains in Surveys table
- Assignment is just a relationship
- Multiple team members can work together
- Original creator retains access

---

### Example 3: Survey Assigned to Multiple Teams
```
1. Survey exists in Surveys table (SurveyId = 100)

2. Admin assigns to Team A
   → SurveyAssignments record created (AssignmentId = 1)
   → SurveyTeamMembers: User1, User2, User3
   → Surveys.AssignedToCount = 3
   
3. Admin assigns SAME survey to Team B
   → SurveyAssignments record created (AssignmentId = 2)
   → SurveyTeamMembers: User4, User5
   → Surveys.AssignedToCount = 5 (total unique users)
   
4. Both teams work on SAME survey
   → All modifications go to Surveys table
   → LastModifiedBy tracks who made last change
   → Teams see each other's updates in real-time
```

**Key Points**:
- One survey can have multiple assignments
- No data duplication
- Collaborative editing supported
- Assignment status tracked separately per team

---

## Key Stored Procedures

### 1. SpCreateOrGetSurvey
**Purpose**: Create new survey or return existing pending survey

```sql
EXEC SpCreateOrGetSurvey 
    @CreatedBy = 'User123',
    @ForceNew = 1,  -- 0 = reuse pending, 1 = always create new
    @SurveyId OUTPUT,
    @SurveyNumber OUTPUT
```

**Behavior**:
- `@ForceNew = 0`: Returns existing pending survey if exists
- `@ForceNew = 1`: Always creates new survey
- Generates unique survey number (SRV202411XXXX)

---

### 2. SpSaveSurveyImplementationType
**Purpose**: Save Step 1 data to Surveys table

```sql
EXEC SpSaveSurveyImplementationType
    @SurveyId = 100,
    @ImplementationType = 'New Installation',
    @Description = 'Installing new meters',
    @ModifiedBy = 'User123'
```

**Updates**:
- `Surveys.ImplementationType`
- `Surveys.ImplementationDescription`
- `Surveys.LastModifiedBy`
- `Surveys.LastModifiedDate`
- Also updates `SurveyData_ImplementationType` for backward compatibility

---

### 3. SpSaveSurveyGeneralInfo
**Purpose**: Save Step 2 data to Surveys table

```sql
EXEC SpSaveSurveyGeneralInfo
    @SurveyId = 100,
    @DateOfSurvey = '2025-11-03',
    @LocationSiteName = 'Main Office',
    @CityDistrict = 'Downtown',
    -- ... other parameters ...
    @ModifiedBy = 'User123'
```

**Updates**:
- All location and project fields in Surveys table
- `SurveyData_GeneralInfo` for backward compatibility

---

### 4. SpGetDashboardStats
**Purpose**: Get survey statistics and list

```sql
EXEC SpGetDashboardStats
    @UserId = 'User123',
    @UserRole = '101'  -- 100=SuperAdmin, 101=Admin, others=Regular
```

**Returns**:
- **Result Set 1**: Statistics (TotalCompleted, TotalPending, etc.)
- **Result Set 2**: Recent surveys with all details

**Access Logic**:
- Super Admin/Admin (100/101): See all surveys
- Regular users: See own surveys + assigned surveys

---

### 5. SpCreateSurveyAssignment
**Purpose**: Assign survey to team members

```sql
DECLARE @AssignmentId INT, @Success BIT, @Message NVARCHAR(500);

EXEC SpCreateSurveyAssignment
    @SurveyId = 100,
    @AssignedBy = 'Admin123',
    @DueDate = '2025-12-01',
    @Priority = 'High',
    @Notes = 'Urgent project',
    @TeamMembers = '[{"UserId":"User1","UserName":"John","UserRole":"102"}]',
    @AssignmentId OUTPUT,
    @Success OUTPUT,
    @Message OUTPUT
```

**Actions**:
1. Creates `SurveyAssignments` record
2. Parses JSON and creates `SurveyTeamMembers` records
3. Updates `Surveys.AssignedToCount`
4. Updates `Surveys.LastModifiedDate`

---

## Migration Guide

### Running the Migration

1. **Backup your database**:
```sql
BACKUP DATABASE VLAccess TO DISK = 'D:\Backups\VLAccess_Before_Restructure.bak'
```

2. **Run the restructuring script**:
```sql
-- Execute the script
USE VLAccess;
GO
-- Run: Restructure_Survey_Schema.sql
```

3. **Verify the migration**:
```sql
-- Check new columns exist
SELECT * FROM Surveys WHERE Id = 1;

-- Check data migration
SELECT COUNT(*) FROM Surveys WHERE ImplementationType IS NOT NULL;

-- Verify backward compatibility
SELECT * FROM SurveyData_ImplementationType;
SELECT * FROM SurveyData_GeneralInfo;
```

4. **Update application code** (see below)

---

## Application Code Changes Required

### 1. Update Survey Creation Controller

**Before**:
```csharp
// Created survey immediately
var surveyId = await _surveyTracking.CreateOrGetSurveyAsync(userId);
```

**After**:
```csharp
// Can force new survey creation
var (surveyId, surveyNumber) = await _surveyTracking.CreateOrGetSurveyAsync(
    userId, 
    forceNew: true  // true = new survey, false = reuse pending
);
```

### 2. Update Implementation Type Save

**Before**:
```csharp
// Saved to separate table
await SaveToImplementationTypeTable(model);
```

**After**:
```csharp
// Save directly to Surveys table using new SP
using (var connection = new SqlConnection(connectionString))
{
    using (var command = new SqlCommand("SpSaveSurveyImplementationType", connection))
    {
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue("@SurveyId", model.SurveyId);
        command.Parameters.AddWithValue("@ImplementationType", model.ImplementationType);
        command.Parameters.AddWithValue("@Description", model.Description);
        command.Parameters.AddWithValue("@ModifiedBy", userId);
        
        await connection.OpenAsync();
        await command.ExecuteNonQueryAsync();
    }
}
```

### 3. Update General Info Save

**Before**:
```csharp
// Saved to separate table
await SaveToGeneralInfoTable(model);
```

**After**:
```csharp
// Save directly to Surveys table using new SP
using (var connection = new SqlConnection(connectionString))
{
    using (var command = new SqlCommand("SpSaveSurveyGeneralInfo", connection))
    {
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue("@SurveyId", model.SurveyId);
        command.Parameters.AddWithValue("@DateOfSurvey", model.DateOfSurvey);
        command.Parameters.AddWithValue("@LocationSiteName", model.LocationSiteName);
        // ... add all other parameters ...
        command.Parameters.AddWithValue("@ModifiedBy", userId);
        
        await connection.OpenAsync();
        await command.ExecuteNonQueryAsync();
    }
}
```

### 4. Update Survey List Display

**Before**:
```csharp
// Queried SurveyAssignments primarily
var surveys = await _surveyAssignment.GetSurveyListAsync(userId, userRole);
```

**After**:
```csharp
// Query Surveys table with assignment info joined
var surveys = await _surveyTracking.GetSurveyListAsync(userId, userRole, filter);

// SP handles access control:
// - Creator sees own surveys
// - Team members see assigned surveys
// - Admin sees all surveys
```

### 5. Update Permission Checks

**Before**:
```csharp
// Checked assignment only
var canEdit = assignment.TeamMembers.Any(t => t.UserId == currentUserId);
```

**After**:
```csharp
// Check creator OR team member OR admin
var survey = await GetSurveyById(surveyId);
var canEdit = survey.CreatedBy == currentUserId 
    || await IsTeamMember(surveyId, currentUserId)
    || userRole == "100" 
    || userRole == "101";
```

---

## Benefits of New Structure

### 1. **Single Source of Truth**
- ✅ All survey data in one place (Surveys table)
- ✅ No data duplication
- ✅ Easier to maintain data integrity
- ✅ Clear ownership model

### 2. **Flexible Access Control**
- ✅ Creator always has access
- ✅ Can assign to multiple teams
- ✅ Admin override for all surveys
- ✅ Team members can collaborate

### 3. **Better Performance**
- ✅ Fewer joins needed
- ✅ Denormalized AssignedToCount for quick stats
- ✅ Direct access to survey data
- ✅ Indexes on key columns

### 4. **Easier Development**
- ✅ Clear data model
- ✅ Less complex queries
- ✅ Fewer tables to manage
- ✅ Better code maintainability

### 5. **Audit Trail**
- ✅ LastModifiedBy tracks who changed what
- ✅ LastModifiedDate tracks when
- ✅ Can add history table if needed
- ✅ Assignment history preserved

---

## Troubleshooting

### Issue: Surveys not showing in list
**Check**:
1. Is user the creator? Check `Surveys.CreatedBy`
2. Is user assigned? Check `SurveyTeamMembers`
3. Is user admin? Check role (100 or 101)
4. Is survey active? Check `Surveys.IsActive = 1`

### Issue: Cannot modify survey
**Check**:
1. Permission logic in controller
2. Survey status (completed surveys may be read-only)
3. Assignment status (cancelled assignments lose access)

### Issue: Data not migrated
**Check**:
```sql
-- Check if data in old tables
SELECT COUNT(*) FROM SurveyData_ImplementationType;
SELECT COUNT(*) FROM SurveyData_GeneralInfo;

-- Check if data in Surveys table
SELECT COUNT(*) FROM Surveys WHERE ImplementationType IS NOT NULL;
SELECT COUNT(*) FROM Surveys WHERE LocationSiteName IS NOT NULL;

-- Re-run migration if needed
-- (Script is idempotent - safe to run multiple times)
```

---

## Future Enhancements

### 1. **Survey Templates**
- Save completed surveys as templates
- Reuse for similar projects
- Pre-fill common fields

### 2. **Version History**
- Create SurveyHistory table
- Track all changes with timestamps
- Enable rollback if needed

### 3. **Real-time Collaboration**
- Use SignalR for live updates
- Show who's editing what section
- Prevent concurrent edit conflicts

### 4. **Advanced Permissions**
- Section-level permissions
- Read-only assignments
- Time-based access (expires after due date)

---

## Support

For questions or issues with the restructured schema:
1. Check this documentation first
2. Review the migration script comments
3. Test in development environment
4. Contact system administrator if issues persist

---

**Last Updated**: November 3, 2025  
**Version**: 2.0  
**Migration Script**: `Restructure_Survey_Schema.sql`
