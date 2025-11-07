# Survey Schema Visual Overview

## Table Relationships

```
┌─────────────────────────────────────────────────────────────┐
│                      SURVEYS TABLE                          │
│                  (Single Source of Truth)                   │
├─────────────────────────────────────────────────────────────┤
│ • Id (PK)                                                   │
│ • SurveyNumber (Unique)                                     │
│ • CreatedBy                                                 │
│ • Status: 'Pending' | 'Completed'                          │
│                                                             │
│ STEP 1: Implementation Type                                 │
│ • ImplementationType                                        │
│ • ImplementationDescription                                 │
│                                                             │
│ STEP 2: General Info                                        │
│ • DateOfSurvey, LocationSiteName, CityDistrict             │
│ • SurveyTeamName, ImplementationAgencyName                 │
│ • Latitude, Longitude, MapMarking                          │
│ • ProjectName, ClientContactName, etc.                      │
│                                                             │
│ STEPS 3-14: Other survey sections...                        │
│ (Stored in related tables, linked by SurveyId)             │
│                                                             │
│ Tracking Fields:                                            │
│ • CompletedSteps, TotalSteps                               │
│ • AssignedToCount (denormalized)                           │
│ • LastModifiedBy, LastModifiedDate                         │
└─────────────────────────────────────────────────────────────┘
                            │
                            │ Referenced by (FK)
                            ▼
        ┌───────────────────────────────────────┐
        │      SURVEY ASSIGNMENTS TABLE         │
        │      (Linking Table Only)             │
        ├───────────────────────────────────────┤
        │ • Id (PK)                             │
        │ • SurveyId (FK → Surveys.Id)         │
        │ • AssignedBy (Admin/SuperAdmin)       │
        │ • AssignedDate, DueDate               │
        │ • Priority: Low|Medium|High|Urgent    │
        │ • Status: Assigned|InProgress|...     │
        │ • Notes                               │
        └───────────────────────────────────────┘
                            │
                            │ Referenced by (FK)
                            ▼
        ┌───────────────────────────────────────┐
        │    SURVEY TEAM MEMBERS TABLE          │
        │    (Many-to-Many)                     │
        ├───────────────────────────────────────┤
        │ • Id (PK)                             │
        │ • AssignmentId (FK → Assignments.Id)  │
        │ • UserId                              │
        │ • UserName                            │
        │ • UserRole                            │
        └───────────────────────────────────────┘
```

---

## Data Flow: Survey Creation

```
User Action: "Start New Survey"
        │
        ▼
┌─────────────────────────────────────────────────────┐
│ Controller: SurveysController.StartNewSurvey()      │
└─────────────────────────────────────────────────────┘
        │
        ▼
┌─────────────────────────────────────────────────────┐
│ SP: SpCreateOrGetSurvey(@CreatedBy, @ForceNew=1)    │
│     → Generates SurveyNumber (SRV202411XXXX)        │
│     → INSERT INTO Surveys (minimal fields)          │
│     → RETURN SurveyId, SurveyNumber                 │
└─────────────────────────────────────────────────────┘
        │
        ▼
┌─────────────────────────────────────────────────────┐
│ SURVEYS TABLE                                        │
│ ┌─────────────────────────────────────────────────┐ │
│ │ Id: 101                                         │ │
│ │ SurveyNumber: SRV202411001                      │ │
│ │ CreatedBy: User123                              │ │
│ │ Status: 'Pending'                               │ │
│ │ CompletedSteps: 0                               │ │
│ │ TotalSteps: 14                                  │ │
│ │ [All other fields: NULL]                        │ │
│ └─────────────────────────────────────────────────┘ │
└─────────────────────────────────────────────────────┘
```

---

## Data Flow: Step 1 - Implementation Type

```
User Action: Fill Implementation Type Form
        │
        ▼
┌─────────────────────────────────────────────────────┐
│ Controller: ImplementationTypeSurveyorFormController │
│ Model: { SurveyId, ImplementationType, Description } │
└─────────────────────────────────────────────────────┘
        │
        ▼
┌─────────────────────────────────────────────────────┐
│ SP: SpSaveSurveyImplementationType                   │
│     → UPDATE Surveys                                 │
│        SET ImplementationType = @Type,               │
│            ImplementationDescription = @Desc,        │
│            LastModifiedBy = @User,                   │
│            LastModifiedDate = GETDATE()              │
│     → EXEC SpUpdateSurveyStep (CompletedSteps++)    │
└─────────────────────────────────────────────────────┘
        │
        ▼
┌─────────────────────────────────────────────────────┐
│ SURVEYS TABLE (Updated)                              │
│ ┌─────────────────────────────────────────────────┐ │
│ │ Id: 101                                         │ │
│ │ ImplementationType: 'New Installation'          │ │
│ │ ImplementationDescription: 'Install meters...'  │ │
│ │ CompletedSteps: 1                               │ │
│ │ LastModifiedBy: User123                         │ │
│ │ LastModifiedDate: 2025-11-03 10:30:00          │ │
│ └─────────────────────────────────────────────────┘ │
└─────────────────────────────────────────────────────┘
```

---

## Data Flow: Step 2 - General Info

```
User Action: Fill General Info Form
        │
        ▼
┌─────────────────────────────────────────────────────┐
│ Controller: GeneralInfoSurveyorFormController        │
│ Model: { SurveyId, LocationSiteName, CityDistrict, }│
│        DateOfSurvey, SurveyTeamName, etc.           │
└─────────────────────────────────────────────────────┘
        │
        ▼
┌─────────────────────────────────────────────────────┐
│ SP: SpSaveSurveyGeneralInfo                          │
│     → UPDATE Surveys                                 │
│        SET LocationSiteName = @Location,             │
│            CityDistrict = @City,                     │
│            DateOfSurvey = @Date,                     │
│            ... (all 15+ fields)                      │
│     → EXEC SpUpdateSurveyStep (CompletedSteps++)    │
└─────────────────────────────────────────────────────┘
        │
        ▼
┌─────────────────────────────────────────────────────┐
│ SURVEYS TABLE (Fully Populated for Steps 1-2)       │
│ ┌─────────────────────────────────────────────────┐ │
│ │ Id: 101                                         │ │
│ │ ImplementationType: 'New Installation'          │ │
│ │ LocationSiteName: 'Main Office Building'        │ │
│ │ CityDistrict: 'Downtown District'               │ │
│ │ DateOfSurvey: 2025-11-03                        │ │
│ │ SurveyTeamName: 'Team Alpha'                    │ │
│ │ Latitude: '40.7128'                             │ │
│ │ Longitude: '-74.0060'                           │ │
│ │ ProjectName: 'Smart Meter Rollout'              │ │
│ │ CompletedSteps: 2                               │ │
│ │ LastModifiedBy: User123                         │ │
│ └─────────────────────────────────────────────────┘ │
└─────────────────────────────────────────────────────┘
```

---

## Data Flow: Assignment to Team

```
Admin Action: "Assign Survey to Team"
        │
        ▼
┌─────────────────────────────────────────────────────┐
│ Controller: SurveyAssignmentController.CreateAsync() │
│ Input: SurveyId, TeamMembers[], DueDate, Priority    │
└─────────────────────────────────────────────────────┘
        │
        ▼
┌─────────────────────────────────────────────────────┐
│ SP: SpCreateSurveyAssignment                         │
│     → INSERT INTO SurveyAssignments                  │
│     → INSERT INTO SurveyTeamMembers (JSON parse)     │
│     → UPDATE Surveys.AssignedToCount                 │
└─────────────────────────────────────────────────────┘
        │
        ▼
┌─────────────────────────────────────────────────────┐
│ SURVEY ASSIGNMENTS TABLE                             │
│ ┌─────────────────────────────────────────────────┐ │
│ │ Id: 501                                         │ │
│ │ SurveyId: 101 ─────────────┐                   │ │
│ │ AssignedBy: Admin1          │                   │ │
│ │ DueDate: 2025-12-01         │                   │ │
│ │ Priority: 'High'            │                   │ │
│ │ Status: 'Assigned'          │                   │ │
│ └─────────────────────────────┼─────────────────┘ │
└───────────────────────────────┼───────────────────┘
                                │
                                │ FK Reference
                                ▼
┌─────────────────────────────────────────────────────┐
│ SURVEYS TABLE (Original Survey - No Duplication!)    │
│ ┌─────────────────────────────────────────────────┐ │
│ │ Id: 101                                         │ │
│ │ [All survey data remains here]                  │ │
│ │ AssignedToCount: 3 ◄─ Updated                  │ │
│ └─────────────────────────────────────────────────┘ │
└─────────────────────────────────────────────────────┘
                                │
                                ▼
┌─────────────────────────────────────────────────────┐
│ SURVEY TEAM MEMBERS TABLE                            │
│ ┌─────────────────────────────────────────────────┐ │
│ │ AssignmentId: 501, UserId: User4, Name: John   │ │
│ │ AssignmentId: 501, UserId: User5, Name: Jane   │ │
│ │ AssignmentId: 501, UserId: User6, Name: Bob    │ │
│ └─────────────────────────────────────────────────┘ │
└─────────────────────────────────────────────────────┘
```

---

## Access Control Visualization

```
SURVEY Id: 101
CreatedBy: User123
Status: Pending
AssignedToCount: 3

┌─────────────────────────────────────────────────────────┐
│              WHO CAN ACCESS THIS SURVEY?                │
├─────────────────────────────────────────────────────────┤
│                                                         │
│  ✅ User123 (Creator)                                   │
│     • Can view, edit, delete                            │
│     • Full ownership                                    │
│                                                         │
│  ✅ User4 (Team Member via Assignment 501)              │
│     • Can view, edit                                    │
│     • Assigned by Admin1                                │
│                                                         │
│  ✅ User5 (Team Member via Assignment 501)              │
│     • Can view, edit                                    │
│     • Assigned by Admin1                                │
│                                                         │
│  ✅ User6 (Team Member via Assignment 501)              │
│     • Can view, edit                                    │
│     • Assigned by Admin1                                │
│                                                         │
│  ✅ Admin1 (Admin - Role 101)                           │
│     • Can view, edit, delete all surveys                │
│     • Can assign surveys to teams                       │
│                                                         │
│  ✅ SuperAdmin (Super Admin - Role 100)                 │
│     • Full access to all surveys                        │
│     • Can assign, delete any survey                     │
│                                                         │
│  ❌ User7 (Not creator, not team member, not admin)     │
│     • Cannot see this survey                            │
│     • Access denied                                     │
│                                                         │
└─────────────────────────────────────────────────────────┘
```

---

## Multiple Assignments to Same Survey

```
SURVEY Id: 101 (Single Record in Surveys Table)
CreatedBy: User123
LocationSiteName: Main Office
[All other survey data...]

        │
        │ Can have multiple assignments
        │
        ├──────────────────────┬──────────────────────┐
        ▼                      ▼                      ▼
┌──────────────────┐  ┌──────────────────┐  ┌──────────────────┐
│ Assignment: 501  │  │ Assignment: 502  │  │ Assignment: 503  │
├──────────────────┤  ├──────────────────┤  ├──────────────────┤
│ AssignedBy:      │  │ AssignedBy:      │  │ AssignedBy:      │
│   Admin1         │  │   Admin1         │  │   Admin2         │
│                  │  │                  │  │                  │
│ DueDate:         │  │ DueDate:         │  │ DueDate:         │
│   2025-12-01     │  │   2025-12-15     │  │   2025-11-20     │
│                  │  │                  │  │                  │
│ Priority: High   │  │ Priority: Medium │  │ Priority: Urgent │
│                  │  │                  │  │                  │
│ Status: InProg   │  │ Status: Assigned │  │ Status: Assigned │
│                  │  │                  │  │                  │
│ Team Members:    │  │ Team Members:    │  │ Team Members:    │
│ • User4 (John)   │  │ • User7 (Alice)  │  │ • User9 (Sam)    │
│ • User5 (Jane)   │  │ • User8 (Bob)    │  │ • User10 (Mike)  │
│ • User6 (Tom)    │  │                  │  │                  │
└──────────────────┘  └──────────────────┘  └──────────────────┘

Total Unique Assigned Users: 7
Surveys.AssignedToCount: 7
```

**Key Points**:
- ONE survey record (SurveyId: 101)
- THREE different assignments (Team A, Team B, Team C)
- SEVEN total team members across all assignments
- ALL teams work on SAME survey data
- NO data duplication
- Different deadlines/priorities per assignment
- Creator (User123) still has full access

---

## Comparison: Before vs After

### BEFORE: Duplicate Data ❌
```
┌─────────────────────────┐
│   Surveys Table         │
│  Id: 101                │
│  SurveyNumber: SRV001   │
│  CreatedBy: User123     │
│  Status: Pending        │
└─────────────────────────┘

┌─────────────────────────────────────┐
│   SurveyAssignments Table           │
│  Id: 501                            │
│  SurveyId: 101                      │
│  SurveyNumber: SRV001 ◄──DUPLICATE  │
│  CreatedBy: User123   ◄──DUPLICATE  │
│  Status: Assigned     ◄──DIFFERENT! │
│  AssignedBy: Admin1                 │
│  DueDate: 2025-12-01                │
└─────────────────────────────────────┘

Problems:
• SurveyNumber duplicated
• Status can differ (confusion!)
• Which status is correct?
• Data inconsistency risk
```

### AFTER: Single Source of Truth ✅
```
┌─────────────────────────────────────┐
│   Surveys Table (MASTER)            │
│  Id: 101                            │
│  SurveyNumber: SRV001               │
│  CreatedBy: User123                 │
│  Status: Pending                    │
│  ImplementationType: ...            │
│  LocationSiteName: ...              │
│  [ALL SURVEY DATA HERE]             │
│  AssignedToCount: 3                 │
└─────────────────────────────────────┘
                │
                │ FK Reference
                ▼
┌─────────────────────────────────────┐
│   SurveyAssignments (LINKING ONLY)  │
│  Id: 501                            │
│  SurveyId: 101 ◄──FOREIGN KEY ONLY  │
│  AssignedBy: Admin1                 │
│  DueDate: 2025-12-01                │
│  Priority: High                     │
│  Status: Assigned (Assignment)      │
└─────────────────────────────────────┘

Benefits:
• No duplication
• Single survey status
• Clear data ownership
• Assignment is just relationship
• Multiple assignments possible
```

---

## Query Examples

### Get Survey with Assignment Info
```sql
SELECT 
    s.Id,
    s.SurveyNumber,
    s.CreatedBy,
    s.Status AS SurveyStatus,
    s.ImplementationType,
    s.LocationSiteName,
    s.CompletedSteps,
    s.AssignedToCount,
    sa.Id AS AssignmentId,
    sa.AssignedBy,
    sa.DueDate,
    sa.Priority,
    sa.Status AS AssignmentStatus
FROM Surveys s
LEFT JOIN SurveyAssignments sa ON s.Id = sa.SurveyId AND sa.IsActive = 'Y'
WHERE s.Id = 101;
```

### Get All Surveys for User (Creator + Assigned)
```sql
SELECT DISTINCT s.*
FROM Surveys s
LEFT JOIN SurveyAssignments sa ON s.Id = sa.SurveyId AND sa.IsActive = 'Y'
LEFT JOIN SurveyTeamMembers stm ON sa.Id = stm.AssignmentId AND stm.IsActive = 'Y'
WHERE s.IsActive = 1
  AND (
      s.CreatedBy = @UserId              -- Created by user
      OR stm.UserId = @UserId             -- Assigned to user
      OR @UserRole IN ('100', '101')      -- Admin
  )
ORDER BY s.CreatedDate DESC;
```

### Check if User Can Edit Survey
```sql
SELECT 
    CASE 
        WHEN s.CreatedBy = @UserId THEN 1                    -- Is creator
        WHEN @UserRole IN ('100', '101') THEN 1              -- Is admin
        WHEN EXISTS (
            SELECT 1 
            FROM SurveyAssignments sa
            INNER JOIN SurveyTeamMembers stm ON sa.Id = stm.AssignmentId
            WHERE sa.SurveyId = @SurveyId 
              AND stm.UserId = @UserId
              AND sa.IsActive = 'Y'
              AND stm.IsActive = 'Y'
        ) THEN 1                                              -- Is team member
        ELSE 0                                                -- No access
    END AS CanEdit
FROM Surveys s
WHERE s.Id = @SurveyId;
```

---

## Summary

### Key Architectural Principles

1. **Single Source of Truth**: `Surveys` table contains ALL survey data
2. **Assignment as Relationship**: `SurveyAssignments` links surveys to teams (no data duplication)
3. **Flexible Collaboration**: One survey can have multiple assignments to different teams
4. **Clear Access Control**: Creator + Team Members + Admins have access
5. **Audit Trail**: LastModifiedBy/Date tracks all changes

### Data Ownership

- **Survey Data**: Owned by `Surveys` table, modified by authorized users
- **Assignment Data**: Owned by `SurveyAssignments` table, created by admins
- **Team Membership**: Owned by `SurveyTeamMembers` table, managed by admins

### Benefits

✅ No data duplication  
✅ Clear ownership model  
✅ Flexible team assignments  
✅ Better performance (fewer joins)  
✅ Easier to maintain  
✅ Supports collaboration  
✅ Audit trail built-in  

---

**For detailed implementation guide, see**: `SURVEY_SCHEMA_RESTRUCTURE_README.md`
