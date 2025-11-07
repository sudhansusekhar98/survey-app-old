# User Roles and Regions System - Implementation Summary

## Overview
A comprehensive role-based access control (RBAC) system with regional management has been implemented for the Survey Application.

## Files Created

### 1. Database Scripts

#### User_Roles_And_Regions.sql
**Location:** `DatabaseScripts/User_Roles_And_Regions.sql`

**Tables Created:**
- **Regions** - Stores regional divisions (East, West, North, South)
- **UserRoles** - Role hierarchy with granular permissions
- **Users** - Enhanced user table with RegionId support
- **SurveyRequests** - Approval workflow for Supervisor/Surveyor requests

**Default Data Inserted:**
- 4 Regions: East (EAST), West (WEST), North (NORTH), South (SOUTH)
- 4 User Roles:
  - Super Admin (100) - All regions, full control
  - Admin (101) - Regional management, creates users, approves requests
  - Supervisor (102) - Requests surveys, supervises surveyors
  - Surveyor (103) - Field work, fills survey forms

#### User_Management_SPs.sql
**Location:** `DatabaseScripts/User_Management_SPs.sql`

**Stored Procedures Created:**
1. **SpCreateUser** - Create new users with permission validation
2. **SpUpdateUser** - Update user details
3. **SpAuthenticateUser** - Login with full role/permission details
4. **SpGetUsersByRoleAndRegion** - Filter users by role and/or region
5. **SpGetUserById** - Get complete user details
6. **SpCheckUserPermission** - Check specific permission for user
7. **SpGetActiveRegions** - Get all active regions
8. **SpGetActiveUserRoles** - Get all active roles
9. **SpCreateSurveyRequest** - Create survey request (Supervisor/Surveyor)
10. **SpApproveSurveyRequest** - Approve/reject requests (Admin)
11. **SpGetPendingSurveyRequests** - Get pending requests for Admin

### 2. C# Models

#### UserModel.cs (Updated)
**Location:** `Models/UserModel.cs`

**New Properties Added:**
- `RegionId` (int?) - Regional assignment (NULL for Super Admin)
- `RegionName` (string) - Region display name
- `RegionCode` (string) - Region code
- `LastLoginDate` (DateTime?) - Last successful login
- Permission flags (all bool):
  - `CanManageAllRegions`
  - `CanManageOwnRegion`
  - `CanCreateUsers`
  - `CanManageDevices`
  - `CanManageModules`
  - `CanApproveSurveys`
  - `CanRequestSurveys`
  - `CanViewAllSurveys`
  - `CanViewRegionalSurveys`
  - `CanGenerateReports`
- `ReportScope` (string) - 'All', 'Regional', or 'Own'
- `RegionOptions` (List<SelectListItem>) - For dropdown population

**Updated Role Options:**
```csharp
- Super Admin (100)
- Admin (101)
- Supervisor (102)
- Surveyor (103)
```

**New Helper Method:**
```csharp
public bool HasPermission(string permissionType)
```

#### UserRolesModels.cs (New)
**Location:** `Models/UserRolesModels.cs`

**Classes Created:**
1. **RegionModel** - Region management
   - Id, RegionName, RegionCode, Description, IsActive
   - CreatedDate, CreatedBy, ModifiedDate, ModifiedBy

2. **UserRoleModel** - Role definitions with permissions
   - RoleId, RoleName, RoleCode, Description
   - All permission flags (CanManageAllRegions, etc.)
   - ReportScope, IsActive, CreatedDate

3. **SurveyRequestModel** - Survey approval workflow
   - Id, RequestedBy, RequestedByUserName, RequestedByRole
   - RequestedDate, RegionId, RegionName, RegionCode
   - SurveyPurpose, EstimatedDuration
   - RequestStatus (Pending/Approved/Rejected)
   - ApprovedBy, ApprovedByUserName, ApprovedDate
   - RejectionReason, SurveyId, IsActive

### 3. Documentation

#### README_UserRoles.md
**Location:** `DatabaseScripts/README_UserRoles.md`

**Contents:**
- Complete system overview
- Database table structures with column descriptions
- Detailed role definitions and permissions
- All stored procedure documentation with examples
- Usage examples for common workflows
- Application integration guide
- Security considerations
- Execution instructions

### 4. Batch File

#### Execute_User_Roles_Setup.bat
**Location:** `DatabaseScripts/Execute_User_Roles_Setup.bat`

**Purpose:** Automated execution of SQL scripts with error checking and success reporting

## Role Hierarchy and Permissions

### Super Admin (RoleId: 100)
**Region:** NULL (manages all regions)

**Permissions:**
- ✅ Manage All Regions
- ✅ Manage Own Region
- ✅ Create Users (Admin, Supervisor, Surveyor)
- ✅ Manage Devices
- ✅ Manage Modules/Categories
- ✅ Approve Surveys
- ✅ View All Surveys
- ✅ View Regional Surveys
- ✅ Generate Reports (All regions)

**Report Types:**
- All-region surveys
- Survey performance by region
- User activity across regions
- Device usage statistics
- Request vs approval stats (all regions)

### Admin (RoleId: 101)
**Region:** Required (specific region)

**Permissions:**
- ❌ Manage All Regions
- ✅ Manage Own Region
- ✅ Create Users (Supervisor, Surveyor in own region)
- ✅ Manage Devices
- ✅ Manage Modules/Categories
- ✅ Approve Surveys (from Supervisors/Surveyors)
- ✅ View Regional Surveys
- ✅ Generate Reports (Regional only)

**Report Types:**
- Regional surveys
- Surveyor performance (in region)
- Task distribution
- Request vs approval (regional)
- Device usage (regional)

### Supervisor (RoleId: 102)
**Region:** Required (specific region)

**Permissions:**
- ❌ Manage Regions
- ❌ Create Users
- ❌ Manage Devices/Modules
- ✅ Request Surveys (requires Admin approval)
- ❌ View All/Regional Surveys
- ❌ Generate Reports

**Capabilities:**
- Request new surveys (Admin approval required)
- Supervise field surveyors
- Review survey work from surveyors
- Provide feedback and approve completed surveys

### Surveyor (RoleId: 103)
**Region:** Required (specific region)

**Permissions:**
- ❌ Manage Regions
- ❌ Create Users
- ❌ Manage Devices/Modules
- ✅ Request Surveys (requires Admin approval)
- ❌ View All/Regional Surveys
- ❌ Generate Reports

**Capabilities:**
- Request new surveys (Admin approval required)
- Work under Supervisor
- Visit survey locations
- Fill and update survey forms

## Survey Request Approval Workflow

### Process Flow

1. **Request Creation**
   - Supervisor or Surveyor creates a survey request
   - Stored Procedure: `SpCreateSurveyRequest`
   - Status: "Pending"
   - Fields: Purpose, Estimated Duration, Region

2. **Admin Review**
   - Admin views pending requests in their region
   - Stored Procedure: `SpGetPendingSurveyRequests`
   - Super Admin sees all requests
   - Regional Admin sees only own region

3. **Approval/Rejection**
   - Admin approves or rejects the request
   - Stored Procedure: `SpApproveSurveyRequest`
   - If approved: Status → "Approved", SurveyId can be assigned
   - If rejected: Status → "Rejected", RejectionReason recorded

4. **Survey Creation (after approval)**
   - Admin creates actual survey based on approved request
   - Links SurveyId back to SurveyRequests table
   - Assigns team members (surveyors)

## Database Schema Changes

### New Tables
```
Regions
├── Id (PK)
├── RegionName
├── RegionCode
├── Description
├── IsActive
├── CreatedDate
├── CreatedBy
├── ModifiedDate
└── ModifiedBy

UserRoles
├── RoleId (PK)
├── RoleName
├── RoleCode
├── Description
├── CanManageAllRegions
├── CanManageOwnRegion
├── CanCreateUsers
├── CanManageDevices
├── CanManageModules
├── CanApproveSurveys
├── CanRequestSurveys
├── CanViewAllSurveys
├── CanViewRegionalSurveys
├── CanGenerateReports
├── ReportScope
├── IsActive
├── CreatedDate
└── CreatedBy

Users (Enhanced)
├── UserId (PK)
├── LoginId (Unique)
├── LoginName
├── LoginPassword
├── RoleId (FK → UserRoles)
├── RegionId (FK → Regions, NULL for Super Admin)
├── MobileNo
├── EmailID
├── ISActive
├── CreatedBy (FK → Users)
├── CreatedDate
├── ModifiedDate
├── ModifiedBy (FK → Users)
└── LastLoginDate

SurveyRequests
├── Id (PK)
├── RequestedBy (FK → Users)
├── RequestedDate
├── RegionId (FK → Regions)
├── SurveyPurpose
├── EstimatedDuration
├── RequestStatus (Pending/Approved/Rejected)
├── ApprovedBy (FK → Users)
├── ApprovedDate
├── RejectionReason
├── SurveyId
└── IsActive
```

## Implementation Checklist

### ✅ Completed
- [x] Database table creation script
- [x] Default region data (East, West, North, South)
- [x] User roles with permissions (100, 101, 102, 103)
- [x] All stored procedures (11 total)
- [x] UserModel.cs updates with permissions
- [x] UserRolesModels.cs (Region, UserRole, SurveyRequest)
- [x] Comprehensive README documentation
- [x] Batch file for automated execution
- [x] Code compilation verified (0 errors)

### ⏳ Pending (Next Steps)

#### 1. Repository Layer
- [ ] Create `IUserRoles` interface
  - GetActiveRegions()
  - GetActiveUserRoles()
  - CheckUserPermission(userId, permissionType)

- [ ] Update `IAdmin` interface
  - CreateUser(UserModel, createdBy)
  - UpdateUser(UserModel, modifiedBy)
  - GetUsersByRoleAndRegion(roleId, regionId, isActive)
  - AuthenticateUser(loginId, password)

- [ ] Create `ISurveyRequests` interface
  - CreateSurveyRequest(SurveyRequestModel)
  - ApproveSurveyRequest(requestId, approvedBy, action, reason)
  - GetPendingSurveyRequests(adminUserId)

- [ ] Implement repository classes:
  - UserRolesRepo.cs
  - Update AdminRepo.cs
  - SurveyRequestsRepo.cs

#### 2. Controller Updates
- [ ] Update `UserLoginController.cs`
  - Load permissions on authentication
  - Store role permissions in session
  - Update session variables

- [ ] Update `UsersController.cs`
  - Add region dropdown population
  - Filter users by region (for regional admins)
  - Validate permissions before create/update
  - Hide Super Admin option for non-super admins

- [ ] Create `SurveyRequestsController.cs`
  - Index action (view requests)
  - Create action (Supervisor/Surveyor)
  - Approve action (Admin)
  - Reject action (Admin)

#### 3. View Updates
- [ ] Update `Views/Users/Create.cshtml`
  - Add region dropdown
  - Hide region for Super Admin role
  - Show/hide role options based on creator's permissions

- [ ] Update `Views/Users/Edit.cshtml`
  - Add region field
  - Same validation as Create

- [ ] Update `Views/Users/Index.cshtml`
  - Add region column
  - Add region filter
  - Show requests count for Supervisors/Surveyors

- [ ] Create `Views/SurveyRequests/Create.cshtml`
  - Survey purpose textarea
  - Estimated duration input
  - Region selection
  - Submit for approval button

- [ ] Create `Views/SurveyRequests/Index.cshtml`
  - List pending requests (Admin view)
  - Approve/Reject buttons
  - Request history

- [ ] Create `Views/SurveyRequests/MyRequests.cshtml`
  - Supervisor/Surveyor view
  - Show own requests
  - Status tracking

#### 4. Authorization
- [ ] Create authorization filters
  - SuperAdminOnly attribute
  - AdminOnly attribute
  - CanCreateUsers attribute
  - CanManageDevices attribute
  - CanApproveSurveys attribute

- [ ] Update existing controllers
  - Add [Authorize] attributes
  - Check permissions in actions
  - Regional filtering for admins

#### 5. Navigation Updates
- [ ] Update sidebar navigation
  - Show "Survey Requests" for Supervisors/Surveyors
  - Show "Pending Approvals" for Admins
  - Show region-specific options
  - Hide admin features from lower roles

- [ ] Update dashboard
  - Role-based widgets
  - Regional statistics for admins
  - Request status for supervisors/surveyors

#### 6. Reporting System
- [ ] Create `ReportsController.cs`
  - All-region reports (Super Admin)
  - Regional reports (Admin)
  - Own performance (Supervisor/Surveyor)

- [ ] Create report views
  - Survey performance by region
  - User activity reports
  - Device usage statistics
  - Request vs approval analytics
  - Task distribution reports
  - Surveyor performance metrics

## Execution Instructions

### Step 1: Run Database Scripts
```bash
cd "d:\VL Access\Survey\SurveyApp2.0\AnalyticaDocs\AnalyticaDocs\DatabaseScripts"
Execute_User_Roles_Setup.bat
```

**OR manually execute:**
```sql
-- In SQL Server Management Studio or sqlcmd
USE VLAccess;
GO

-- Execute first script
:r User_Roles_And_Regions.sql

-- Execute second script
:r User_Management_SPs.sql

-- Verify
SELECT * FROM Regions;
SELECT * FROM UserRoles;
```

### Step 2: Create First Super Admin
```sql
-- Create initial Super Admin user
INSERT INTO Users (LoginId, LoginName, LoginPassword, RoleId, RegionId, MobileNo, EmailID, ISActive)
VALUES ('superadmin', 'Super Administrator', 'HASHED_PASSWORD_HERE', 100, NULL, '0000000000', 'admin@company.com', 'Y');
```

**Note:** Replace 'HASHED_PASSWORD_HERE' with actual hashed password.

### Step 3: Test Authentication
```sql
-- Test login
EXEC SpAuthenticateUser 
    @LoginId = 'superadmin',
    @LoginPassword = 'HASHED_PASSWORD_HERE';
```

### Step 4: Implement Repositories (Next Task)
See "Pending" section above for repository implementations.

## Security Notes

1. **Password Hashing:** 
   - Never store plain text passwords
   - Use BCrypt, Argon2, or PBKDF2
   - Hash on client/application side before database insert

2. **SQL Injection Protection:**
   - All stored procedures use parameterized queries
   - No dynamic SQL with string concatenation

3. **Permission Validation:**
   - Always validate on server-side
   - Use `SpCheckUserPermission` before sensitive operations
   - Don't trust client-side permission checks

4. **Regional Isolation:**
   - Regional Admins can only see own region data
   - Enforced in stored procedures
   - Double-check in application layer

5. **Audit Trail:**
   - All user actions tracked with CreatedBy/ModifiedBy
   - LastLoginDate for monitoring
   - Consider adding audit log table for sensitive operations

## Testing Recommendations

### Unit Tests
- [ ] Test user creation with various role combinations
- [ ] Test permission validation
- [ ] Test regional filtering
- [ ] Test survey request workflow
- [ ] Test approval/rejection logic

### Integration Tests
- [ ] Test full authentication flow
- [ ] Test regional admin cannot see other regions
- [ ] Test supervisor cannot create users
- [ ] Test surveyor cannot approve requests

### Manual Testing Scenarios
1. Super Admin creates Regional Admin
2. Regional Admin creates Supervisor in same region
3. Supervisor creates survey request
4. Regional Admin approves request
5. Surveyor attempts to create user (should fail)
6. Surveyor creates survey request
7. Regional Admin from different region cannot see request

## Performance Considerations

1. **Indexes Created:**
   - Users: LoginId, RoleId, RegionId, ISActive
   - Regions: RegionCode, IsActive
   - SurveyRequests: RequestedBy, Status, RegionId

2. **Optimization Tips:**
   - Use `WITH (NOLOCK)` for read-only queries if appropriate
   - Consider caching region and role data (changes rarely)
   - Implement pagination for user lists
   - Add composite indexes if queries become slow

## Migration Path

If you have existing users in the system:

```sql
-- Backup existing users
SELECT * INTO Users_Backup FROM Users;

-- Migrate existing users to new structure
-- Assuming old users should be Admins in East region by default
UPDATE Users 
SET RegionId = 1  -- East region
WHERE RoleId = 101 AND RegionId IS NULL;

-- Update old role IDs if needed
UPDATE Users SET RoleId = 102 WHERE RoleId = 102;  -- Old Limited User → Supervisor
UPDATE Users SET RoleId = 103 WHERE /* condition for surveyors */;
```

## Support and Maintenance

### Common Issues

**Issue:** Cannot create user - permission denied
**Solution:** Verify creator has `CanCreateUsers` permission

**Issue:** Regional admin sees all regions
**Solution:** Check RegionId is properly set on user

**Issue:** Survey request approval fails
**Solution:** Ensure admin has `CanApproveSurveys` and request is in 'Pending' status

### Maintenance Tasks

1. **Regular Cleanup:**
   - Archive old rejected survey requests
   - Deactivate inactive users
   - Review permission assignments

2. **Monitoring:**
   - Track failed login attempts
   - Monitor request approval times
   - Check for permission escalation attempts

## Conclusion

The User Roles and Regions Management System is now fully implemented at the database and model level. The system provides:

- ✅ 4-tier role hierarchy with granular permissions
- ✅ Regional management for organizational structure
- ✅ Survey approval workflow for controlled operations
- ✅ Comprehensive stored procedures for all operations
- ✅ Security validations and audit trails
- ✅ Extensible model for future enhancements

Next steps focus on repository implementation, controller updates, and view creation to complete the full-stack integration.
