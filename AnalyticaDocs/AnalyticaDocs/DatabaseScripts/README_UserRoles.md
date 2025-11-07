# User Roles and Regions Management System

## Overview
This system provides a comprehensive role-based access control (RBAC) with regional management for the Survey Application.

## Database Tables

### 1. Regions
Stores the regional divisions for the organization.

**Columns:**
- `Id` (INT, PK) - Unique region identifier
- `RegionName` (VARCHAR(50)) - Name of the region (e.g., "East Region")
- `RegionCode` (VARCHAR(10)) - Short code (e.g., "EAST")
- `Description` (VARCHAR(500)) - Optional description
- `IsActive` (CHAR(1)) - 'Y' or 'N'
- `CreatedDate` (DATETIME) - Creation timestamp
- `CreatedBy` (VARCHAR(50)) - Creator name
- `ModifiedDate` (DATETIME) - Last modification timestamp
- `ModifiedBy` (VARCHAR(50)) - Last modifier name

**Default Regions:**
- East Region (EAST)
- West Region (WEST)
- North Region (NORTH)
- South Region (SOUTH)

### 2. UserRoles
Defines the role hierarchy and permissions.

**Columns:**
- `RoleId` (INT, PK) - Unique role identifier
- `RoleName` (VARCHAR(50)) - Role display name
- `RoleCode` (VARCHAR(20)) - Role code (e.g., "SUPER_ADMIN")
- `Description` (VARCHAR(500)) - Role description
- **Permission Flags:**
  - `CanManageAllRegions` (BIT) - Access to all regions
  - `CanManageOwnRegion` (BIT) - Manage own region
  - `CanCreateUsers` (BIT) - Create/update users
  - `CanManageDevices` (BIT) - Manage device list
  - `CanManageModules` (BIT) - Manage modules/categories
  - `CanApproveSurveys` (BIT) - Approve survey requests
  - `CanRequestSurveys` (BIT) - Request new surveys
  - `CanViewAllSurveys` (BIT) - View all surveys
  - `CanViewRegionalSurveys` (BIT) - View regional surveys
  - `CanGenerateReports` (BIT) - Generate reports
- `ReportScope` (VARCHAR(50)) - 'All', 'Regional', or 'Own'
- `IsActive` (CHAR(1)) - 'Y' or 'N'
- `CreatedDate` (DATETIME) - Creation timestamp
- `CreatedBy` (VARCHAR(50)) - Creator name

**Defined Roles:**

#### Super Admin (RoleId: 100)
- **Access:** All regions
- **Permissions:** Full CRUD on all data
- **Capabilities:**
  - Manage all modules and categories
  - Manage device list
  - Create Admins, Supervisors, and Surveyors
  - View all surveys (ongoing, completed, pending)
  - Generate reports: All-region, survey performance by region, user activity, device usage, request vs approval stats
- **Region Assignment:** NULL (manages all regions)

#### Admin (RoleId: 101)
- **Access:** Assigned region only
- **Permissions:** Regional management
- **Capabilities:**
  - Manage surveys in own region
  - Create Supervisors and Surveyors in region
  - Assign survey tasks to Surveyors
  - Approve survey requests from Supervisors/Surveyors
  - View all regional surveys
  - Add/edit/delete modules and categories
  - Manage device list
  - Generate reports: Regional surveys, surveyor performance, task distribution, request vs approval (regional), device usage (regional)
- **Region Assignment:** Required (specific region)

#### Supervisor (RoleId: 102)
- **Access:** Work assignments
- **Permissions:** Limited operational
- **Capabilities:**
  - Request new surveys (requires Admin approval)
  - Work with Surveyors
  - Check survey work from Surveyors
  - Provide feedback and approve completed surveys
- **Region Assignment:** Required (specific region)

#### Surveyor (RoleId: 103)
- **Access:** Field work only
- **Permissions:** Basic operational
- **Capabilities:**
  - Request new surveys (requires Admin approval)
  - Work under Supervisor
  - Visit survey locations
  - Fill in and update survey information
- **Region Assignment:** Required (specific region)

### 3. Users
Enhanced user table with regional management.

**Columns:**
- `UserId` (INT, PK, IDENTITY) - Unique user identifier
- `LoginId` (VARCHAR(50), UNIQUE) - Login username
- `LoginName` (VARCHAR(100)) - Display name
- `LoginPassword` (VARCHAR(255)) - Hashed password
- `RoleId` (INT, FK) - Reference to UserRoles table
- `RegionId` (INT, FK, NULL) - Reference to Regions table (NULL for Super Admin)
- `MobileNo` (VARCHAR(15)) - Mobile number
- `EmailID` (VARCHAR(100)) - Email address
- `ISActive` (CHAR(1)) - 'Y' or 'N'
- `CreatedBy` (INT, FK) - User who created this user
- `CreatedDate` (DATETIME) - Creation timestamp
- `ModifiedDate` (DATETIME) - Last modification timestamp
- `ModifiedBy` (INT, FK) - User who last modified
- `LastLoginDate` (DATETIME) - Last successful login

**Foreign Keys:**
- `FK_Users_Role` → UserRoles(RoleId)
- `FK_Users_Region` → Regions(Id)
- `FK_Users_CreatedBy` → Users(UserId)
- `FK_Users_ModifiedBy` → Users(UserId)

### 4. SurveyRequests
Manages the survey approval workflow for Supervisors and Surveyors.

**Columns:**
- `Id` (INT, PK, IDENTITY) - Unique request identifier
- `RequestedBy` (INT, FK) - User requesting the survey
- `RequestedDate` (DATETIME) - Request timestamp
- `RegionId` (INT, FK) - Target region for survey
- `SurveyPurpose` (VARCHAR(500)) - Purpose description
- `EstimatedDuration` (VARCHAR(50)) - Estimated time
- `RequestStatus` (VARCHAR(20)) - 'Pending', 'Approved', 'Rejected'
- `ApprovedBy` (INT, FK, NULL) - Admin who approved/rejected
- `ApprovedDate` (DATETIME, NULL) - Approval timestamp
- `RejectionReason` (VARCHAR(500), NULL) - Reason if rejected
- `SurveyId` (INT, NULL) - Created survey ID after approval
- `IsActive` (CHAR(1)) - 'Y' or 'N'

**Foreign Keys:**
- `FK_SurveyRequests_RequestedBy` → Users(UserId)
- `FK_SurveyRequests_Region` → Regions(Id)
- `FK_SurveyRequests_ApprovedBy` → Users(UserId)

## Stored Procedures

### User Management

#### 1. SpCreateUser
Creates a new user with permission validation.

**Parameters:**
- `@LoginId` (VARCHAR(50)) - Login username
- `@LoginName` (VARCHAR(100)) - Display name
- `@LoginPassword` (VARCHAR(255)) - Password (should be hashed before passing)
- `@RoleId` (INT) - Role to assign
- `@RegionId` (INT, NULL) - Region (NULL for Super Admin)
- `@MobileNo` (VARCHAR(15), NULL) - Mobile number
- `@EmailID` (VARCHAR(100), NULL) - Email
- `@CreatedBy` (INT) - User creating this user
- `@UserId` (INT OUTPUT) - Returns new user ID
- `@Success` (BIT OUTPUT) - Success flag
- `@Message` (VARCHAR(500) OUTPUT) - Result message

**Validations:**
- Creator must have `CanCreateUsers` permission
- LoginId must be unique
- Role must exist and be active
- Super Admin (RoleId 100) must have NULL region
- Other roles must have a region assigned

**Example:**
```sql
DECLARE @NewUserId INT, @Success BIT, @Msg VARCHAR(500);

EXEC SpCreateUser 
    @LoginId = 'john.admin',
    @LoginName = 'John Admin',
    @LoginPassword = 'hashed_password',
    @RoleId = 101,
    @RegionId = 1,
    @MobileNo = '1234567890',
    @EmailID = 'john@example.com',
    @CreatedBy = 1,
    @UserId = @NewUserId OUTPUT,
    @Success = @Success OUTPUT,
    @Message = @Msg OUTPUT;

SELECT @NewUserId AS NewUserId, @Success AS Success, @Msg AS Message;
```

#### 2. SpUpdateUser
Updates existing user details.

**Parameters:**
- `@UserId` (INT) - User to update
- `@LoginName` (VARCHAR(100), NULL) - New display name
- `@RoleId` (INT, NULL) - New role
- `@RegionId` (INT, NULL) - New region
- `@MobileNo` (VARCHAR(15), NULL) - New mobile
- `@EmailID` (VARCHAR(100), NULL) - New email
- `@ISActive` (CHAR(1), NULL) - New status
- `@ModifiedBy` (INT) - User making the update
- `@Success` (BIT OUTPUT) - Success flag
- `@Message` (VARCHAR(500) OUTPUT) - Result message

**Note:** Only provided parameters are updated. NULL values are ignored.

#### 3. SpAuthenticateUser
Authenticates user and returns full profile with permissions.

**Parameters:**
- `@LoginId` (VARCHAR(50)) - Username
- `@LoginPassword` (VARCHAR(255)) - Password

**Returns:** User profile with all role permissions

**Example:**
```sql
EXEC SpAuthenticateUser 
    @LoginId = 'john.admin',
    @LoginPassword = 'hashed_password';
```

#### 4. SpGetUsersByRoleAndRegion
Retrieves users filtered by role and/or region.

**Parameters:**
- `@RoleId` (INT, NULL) - Filter by role (NULL = all roles)
- `@RegionId` (INT, NULL) - Filter by region (NULL = all regions)
- `@IsActive` (CHAR(1)) - Filter by status (default 'Y')

**Example:**
```sql
-- Get all active Admins in East Region
EXEC SpGetUsersByRoleAndRegion @RoleId = 101, @RegionId = 1, @IsActive = 'Y';

-- Get all active users in North Region
EXEC SpGetUsersByRoleAndRegion @RegionId = 3;
```

#### 5. SpGetUserById
Gets complete user details by ID.

**Parameters:**
- `@UserId` (INT) - User ID to retrieve

#### 6. SpCheckUserPermission
Checks if a user has a specific permission.

**Parameters:**
- `@UserId` (INT) - User to check
- `@PermissionType` (VARCHAR(50)) - Permission name
- `@HasPermission` (BIT OUTPUT) - Result flag

**Permission Types:**
- 'ManageAllRegions'
- 'ManageOwnRegion'
- 'CreateUsers'
- 'ManageDevices'
- 'ManageModules'
- 'ApproveSurveys'
- 'RequestSurveys'
- 'ViewAllSurveys'
- 'ViewRegionalSurveys'
- 'GenerateReports'

**Example:**
```sql
DECLARE @CanApprove BIT;

EXEC SpCheckUserPermission 
    @UserId = 5,
    @PermissionType = 'ApproveSurveys',
    @HasPermission = @CanApprove OUTPUT;

SELECT @CanApprove AS CanApproveSurveys;
```

### Reference Data

#### 7. SpGetActiveRegions
Returns all active regions.

**Parameters:** None

**Example:**
```sql
EXEC SpGetActiveRegions;
```

#### 8. SpGetActiveUserRoles
Returns all active user roles with permissions.

**Parameters:** None

### Survey Request Workflow

#### 9. SpCreateSurveyRequest
Creates a new survey request (Supervisor/Surveyor).

**Parameters:**
- `@RequestedBy` (INT) - User requesting
- `@RegionId` (INT) - Target region
- `@SurveyPurpose` (VARCHAR(500)) - Purpose
- `@EstimatedDuration` (VARCHAR(50)) - Duration
- `@RequestId` (INT OUTPUT) - New request ID
- `@Success` (BIT OUTPUT) - Success flag
- `@Message` (VARCHAR(500) OUTPUT) - Result message

**Validations:**
- Requester must have `CanRequestSurveys` permission
- Requester must be active

**Example:**
```sql
DECLARE @ReqId INT, @Success BIT, @Msg VARCHAR(500);

EXEC SpCreateSurveyRequest
    @RequestedBy = 10,
    @RegionId = 2,
    @SurveyPurpose = 'Infrastructure assessment for new installation',
    @EstimatedDuration = '2 days',
    @RequestId = @ReqId OUTPUT,
    @Success = @Success OUTPUT,
    @Message = @Msg OUTPUT;

SELECT @ReqId AS RequestId, @Success AS Success, @Msg AS Message;
```

#### 10. SpApproveSurveyRequest
Approves or rejects a survey request (Admin only).

**Parameters:**
- `@RequestId` (INT) - Request to process
- `@ApprovedBy` (INT) - Admin user
- `@Action` (VARCHAR(20)) - 'Approve' or 'Reject'
- `@RejectionReason` (VARCHAR(500), NULL) - Required if rejecting
- `@Success` (BIT OUTPUT) - Success flag
- `@Message` (VARCHAR(500) OUTPUT) - Result message

**Validations:**
- Approver must have `CanApproveSurveys` permission
- Request must be in 'Pending' status

**Example:**
```sql
DECLARE @Success BIT, @Msg VARCHAR(500);

-- Approve request
EXEC SpApproveSurveyRequest
    @RequestId = 5,
    @ApprovedBy = 2,
    @Action = 'Approve',
    @Success = @Success OUTPUT,
    @Message = @Msg OUTPUT;

-- Reject request
EXEC SpApproveSurveyRequest
    @RequestId = 6,
    @ApprovedBy = 2,
    @Action = 'Reject',
    @RejectionReason = 'Insufficient resources available',
    @Success = @Success OUTPUT,
    @Message = @Msg OUTPUT;
```

#### 11. SpGetPendingSurveyRequests
Gets pending survey requests for Admin approval.

**Parameters:**
- `@AdminUserId` (INT) - Admin user ID

**Returns:** Pending requests based on admin's scope:
- Super Admin: All pending requests
- Regional Admin: Requests in own region only

**Example:**
```sql
-- Get pending requests for regional admin
EXEC SpGetPendingSurveyRequests @AdminUserId = 2;
```

## Usage Examples

### 1. User Registration Flow

```sql
-- Super Admin creates a Regional Admin
DECLARE @AdminId INT, @Success BIT, @Msg VARCHAR(500);

EXEC SpCreateUser 
    @LoginId = 'admin.east',
    @LoginName = 'East Region Admin',
    @LoginPassword = 'hashed_password_here',
    @RoleId = 101,  -- Admin
    @RegionId = 1,  -- East Region
    @MobileNo = '9876543210',
    @EmailID = 'admin.east@company.com',
    @CreatedBy = 1,  -- Super Admin
    @UserId = @AdminId OUTPUT,
    @Success = @Success OUTPUT,
    @Message = @Msg OUTPUT;

-- Regional Admin creates a Surveyor in their region
DECLARE @SurveyorId INT;

EXEC SpCreateUser 
    @LoginId = 'surveyor.john',
    @LoginName = 'John Surveyor',
    @LoginPassword = 'hashed_password_here',
    @RoleId = 103,  -- Surveyor
    @RegionId = 1,  -- East Region (same as admin)
    @MobileNo = '9123456789',
    @EmailID = 'john.surveyor@company.com',
    @CreatedBy = @AdminId,  -- Created by regional admin
    @UserId = @SurveyorId OUTPUT,
    @Success = @Success OUTPUT,
    @Message = @Msg OUTPUT;
```

### 2. Survey Request Approval Workflow

```sql
-- Step 1: Surveyor requests a new survey
DECLARE @RequestId INT, @Success BIT, @Msg VARCHAR(500);

EXEC SpCreateSurveyRequest
    @RequestedBy = 15,  -- Surveyor
    @RegionId = 1,
    @SurveyPurpose = 'Monthly infrastructure inspection',
    @EstimatedDuration = '3 days',
    @RequestId = @RequestId OUTPUT,
    @Success = @Success OUTPUT,
    @Message = @Msg OUTPUT;

-- Step 2: Admin reviews pending requests
EXEC SpGetPendingSurveyRequests @AdminUserId = 2;

-- Step 3: Admin approves the request
EXEC SpApproveSurveyRequest
    @RequestId = @RequestId,
    @ApprovedBy = 2,  -- Regional Admin
    @Action = 'Approve',
    @Success = @Success OUTPUT,
    @Message = @Msg OUTPUT;
```

### 3. Permission Checking

```sql
-- Check if user can create other users
DECLARE @CanCreate BIT;

EXEC SpCheckUserPermission 
    @UserId = 5,
    @PermissionType = 'CreateUsers',
    @HasPermission = @CanCreate OUTPUT;

IF @CanCreate = 1
    PRINT 'User has permission to create users';
ELSE
    PRINT 'User does NOT have permission';
```

## Application Integration

### C# Models
The following models have been created:
- `UserModel` - Enhanced with RegionId and permission flags
- `RegionModel` - Region management
- `UserRoleModel` - Role definitions
- `SurveyRequestModel` - Survey approval workflow

### UserModel Enhancements
```csharp
// New properties added
public int? RegionId { get; set; }
public string? RegionName { get; set; }
public string? RegionCode { get; set; }
public DateTime? LastLoginDate { get; set; }

// Permission flags
public bool CanManageAllRegions { get; set; }
public bool CanManageOwnRegion { get; set; }
public bool CanCreateUsers { get; set; }
public bool CanManageDevices { get; set; }
public bool CanManageModules { get; set; }
public bool CanApproveSurveys { get; set; }
public bool CanRequestSurveys { get; set; }
public bool CanViewAllSurveys { get; set; }
public bool CanViewRegionalSurveys { get; set; }
public bool CanGenerateReports { get; set; }
public string? ReportScope { get; set; }

// Helper method
public bool HasPermission(string permissionType)
```

### Updated Role Options
```csharp
public List<SelectListItem> RoleOptions => new List<SelectListItem>
{
    new SelectListItem { Text = "", Value = "" ,Selected = true },
    new SelectListItem { Text = "Super Admin", Value = "100" },
    new SelectListItem { Text = "Admin", Value = "101" },
    new SelectListItem { Text = "Supervisor", Value = "102" },
    new SelectListItem { Text = "Surveyor", Value = "103" }
};
```

## Next Steps

### Required Repository Updates
1. Create `IUserRoles` interface with methods:
   - `GetActiveRegions()`
   - `GetActiveUserRoles()`
   - `CheckUserPermission(int userId, string permissionType)`

2. Update `IAdmin` interface to support regional filtering:
   - `GetUsersByRoleAndRegion(int? roleId, int? regionId, string isActive)`
   - `CreateUser(UserModel user, int createdBy)`
   - `UpdateUser(UserModel user, int modifiedBy)`

3. Create `ISurveyRequests` interface:
   - `CreateSurveyRequest(SurveyRequestModel request)`
   - `ApproveSurveyRequest(int requestId, int approvedBy, string action, string reason)`
   - `GetPendingSurveyRequests(int adminUserId)`

### Controller Updates
1. Update `UserLoginController` to populate permissions on login
2. Update `UsersController` to handle regional filtering
3. Create `SurveyRequestsController` for approval workflow
4. Add authorization filters based on permissions

### View Updates
1. Update user creation/edit forms to include region dropdown
2. Add survey request form for Supervisors/Surveyors
3. Add approval management page for Admins
4. Update navigation based on user permissions

## Security Considerations

1. **Password Storage:** Always hash passwords before storing (use BCrypt or similar)
2. **SQL Injection:** All stored procedures use parameters - safe from injection
3. **Permission Checks:** Always validate permissions on server-side before actions
4. **Regional Isolation:** Admins can only see/manage data in their region
5. **Audit Trail:** All user actions are tracked with CreatedBy/ModifiedBy

## Execution Instructions

### First-Time Setup
```sql
-- 1. Run the main table creation script
-- Execute: User_Roles_And_Regions.sql

-- 2. Run the stored procedures script
-- Execute: User_Management_SPs.sql

-- 3. Verify installation
SELECT * FROM Regions;
SELECT * FROM UserRoles;

-- 4. Create first Super Admin user manually
INSERT INTO Users (LoginId, LoginName, LoginPassword, RoleId, RegionId, MobileNo, EmailID, ISActive)
VALUES ('superadmin', 'Super Administrator', 'hashed_password', 100, NULL, '0000000000', 'admin@company.com', 'Y');
```

### Testing
```sql
-- Test region retrieval
EXEC SpGetActiveRegions;

-- Test role retrieval
EXEC SpGetActiveUserRoles;

-- Test user authentication
EXEC SpAuthenticateUser @LoginId = 'superadmin', @LoginPassword = 'hashed_password';
```
