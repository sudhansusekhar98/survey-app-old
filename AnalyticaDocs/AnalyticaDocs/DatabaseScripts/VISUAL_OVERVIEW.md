# User Roles System - Visual Overview

## Role Hierarchy Diagram

```
┌─────────────────────────────────────────────────────────────────┐
│                        SUPER ADMIN (100)                         │
│                    Manages ALL Regions                           │
│  ┌────────────────────────────────────────────────────────────┐ │
│  │ • Full system access                                       │ │
│  │ • Create Admins, Supervisors, Surveyors                    │ │
│  │ • Manage devices and modules                               │ │
│  │ • View all surveys across regions                          │ │
│  │ • Generate all-region reports                              │ │
│  └────────────────────────────────────────────────────────────┘ │
└──────────────────────────┬──────────────────────────────────────┘
                           │ Creates Admins
                           ▼
        ┌─────────────────────────────────────────────────────┐
        │              ADMIN (101)                            │
        │         East │ West │ North │ South                 │
        │  ┌────────────────────────────────────────────────┐ │
        │  │ • Manage own region only                       │ │
        │  │ • Create Supervisors & Surveyors (in region)   │ │
        │  │ • Approve survey requests from team            │ │
        │  │ • Manage devices and modules                   │ │
        │  │ • Assign survey tasks                          │ │
        │  │ • Generate regional reports                    │ │
        │  └────────────────────────────────────────────────┘ │
        └──────┬──────────────────────┬───────────────────────┘
               │ Creates              │ Creates
               ▼                      ▼
    ┌──────────────────┐   ┌──────────────────┐
    │ SUPERVISOR (102) │   │  SURVEYOR (103)  │
    │ Regional         │   │  Regional        │
    │ ┌──────────────┐ │   │ ┌──────────────┐ │
    │ │• Request     │ │   │ │• Request     │ │
    │ │  surveys*    │ │   │ │  surveys*    │ │
    │ │• Supervise   │ │   │ │• Field work  │ │
    │ │  surveyors   │ │   │ │• Fill forms  │ │
    │ │• Review work │ │   │ │• Update data │ │
    │ └──────────────┘ │   │ └──────────────┘ │
    └──────────────────┘   └──────────────────┘
           │                       │
           └───────┬───────────────┘
                   │ *Requires Admin approval
                   ▼
        ┌──────────────────────┐
        │  Survey Requests     │
        │  (Approval Workflow) │
        └──────────────────────┘
```

## Regional Structure

```
┌────────────────────────────────────────────────────────────┐
│                    VLAccess Database                        │
├────────────────────────────────────────────────────────────┤
│                                                             │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐     │
│  │ EAST REGION  │  │ WEST REGION  │  │ NORTH REGION │ ... │
│  ├──────────────┤  ├──────────────┤  ├──────────────┤     │
│  │ Admin        │  │ Admin        │  │ Admin        │     │
│  │  └─Supervisor│  │  └─Supervisor│  │  └─Supervisor│     │
│  │     └─Surveyor  │     └─Surveyor  │     └─Surveyor     │
│  │  └─Supervisor│  │  └─Supervisor│  │  └─Supervisor│     │
│  │     └─Surveyor  │     └─Surveyor  │     └─Surveyor     │
│  │     └─Surveyor  │     └─Surveyor  │                    │
│  └──────────────┘  └──────────────┘  └──────────────┘     │
│                                                             │
│  Super Admin has access to ALL regions                     │
└────────────────────────────────────────────────────────────┘
```

## Permission Matrix

```
┌──────────────────────────┬─────────┬───────┬────────────┬──────────┐
│ Permission               │ Super   │ Admin │ Supervisor │ Surveyor │
│                          │ Admin   │       │            │          │
├──────────────────────────┼─────────┼───────┼────────────┼──────────┤
│ Manage All Regions       │    ✅   │   ❌  │     ❌     │    ❌    │
├──────────────────────────┼─────────┼───────┼────────────┼──────────┤
│ Manage Own Region        │    ✅   │   ✅  │     ❌     │    ❌    │
├──────────────────────────┼─────────┼───────┼────────────┼──────────┤
│ Create Users             │    ✅   │   ✅  │     ❌     │    ❌    │
├──────────────────────────┼─────────┼───────┼────────────┼──────────┤
│ Manage Devices           │    ✅   │   ✅  │     ❌     │    ❌    │
├──────────────────────────┼─────────┼───────┼────────────┼──────────┤
│ Manage Modules           │    ✅   │   ✅  │     ❌     │    ❌    │
├──────────────────────────┼─────────┼───────┼────────────┼──────────┤
│ Approve Surveys          │    ✅   │   ✅  │     ❌     │    ❌    │
├──────────────────────────┼─────────┼───────┼────────────┼──────────┤
│ Request Surveys          │    ❌   │   ❌  │     ✅     │    ✅    │
├──────────────────────────┼─────────┼───────┼────────────┼──────────┤
│ View All Surveys         │    ✅   │   ❌  │     ❌     │    ❌    │
├──────────────────────────┼─────────┼───────┼────────────┼──────────┤
│ View Regional Surveys    │    ✅   │   ✅  │     ❌     │    ❌    │
├──────────────────────────┼─────────┼───────┼────────────┼──────────┤
│ Generate Reports         │    ✅   │   ✅  │     ❌     │    ❌    │
├──────────────────────────┼─────────┼───────┼────────────┼──────────┤
│ Report Scope             │   All   │Region │     Own    │    Own   │
└──────────────────────────┴─────────┴───────┴────────────┴──────────┘
```

## Survey Request Workflow

```
┌──────────────────────────────────────────────────────────────────┐
│                    SURVEY REQUEST WORKFLOW                        │
└──────────────────────────────────────────────────────────────────┘

Step 1: Request Creation
┌──────────────────┐
│ Supervisor/      │
│ Surveyor         │
│                  │
│ Creates Request: │
│ • Purpose        │──────┐
│ • Duration       │      │
│ • Region         │      │
└──────────────────┘      │
                          ▼
                    ┌─────────────────┐
                    │ SurveyRequests  │
                    │ Status: PENDING │
                    └─────────────────┘
                          │
                          ▼
Step 2: Admin Review      │
┌──────────────────┐      │
│ Regional Admin   │◄─────┘
│                  │
│ Views:           │
│ • All pending    │
│   requests in    │
│   own region     │
└──────────────────┘
        │
        ├────────────┬────────────┐
        ▼            ▼            ▼
   ┌────────┐  ┌─────────┐  ┌────────┐
   │APPROVE │  │ REVIEW  │  │REJECT  │
   └────────┘  └─────────┘  └────────┘
        │                        │
        ▼                        ▼
   Status:                  Status:
   APPROVED                 REJECTED
        │                        │
        ▼                        ▼
   ┌─────────────┐        ┌──────────────┐
   │ Create      │        │ Log reason   │
   │ Actual      │        │ Notify       │
   │ Survey      │        │ requester    │
   └─────────────┘        └──────────────┘
        │
        ▼
   ┌─────────────┐
   │ Assign Team │
   │ (Surveyors) │
   └─────────────┘
        │
        ▼
   ┌─────────────┐
   │ Conduct     │
   │ Survey      │
   └─────────────┘
```

## Database Relationships

```
┌─────────────┐
│   Regions   │
│   (4 rows)  │
│ ┌─────────┐ │
│ │ Id (PK) │ │
│ │ Name    │ │
│ │ Code    │ │
│ └─────────┘ │
└──────┬──────┘
       │
       │ Referenced by Users.RegionId
       │ Referenced by SurveyRequests.RegionId
       │
┌──────▼──────────────────────┐
│         Users                │
│ ┌────────────────────────┐  │
│ │ UserId (PK)            │  │
│ │ LoginId (Unique)       │  │
│ │ RoleId (FK)  ───────┐  │  │
│ │ RegionId (FK) ◄─────┼──┼──┘
│ │ CreatedBy (FK) ──┐   │  │
│ │ ModifiedBy (FK)──┼───┼──┼──► Self-referencing
│ └──────────────────┼───┼──┘
│                    │   │
└────────────┬───────┼───┘
             │       │
             │       │
┌────────────▼───────┼──────┐
│    UserRoles       │      │
│ ┌────────────────┐ │      │
│ │ RoleId (PK)    │◄┘      │
│ │ RoleName       │        │
│ │ Permissions... │        │
│ └────────────────┘        │
└───────────────────────────┘
             ▲
             │ Referenced by Users.RoleId
             │
┌────────────┴───────────────┐
│   SurveyRequests           │
│ ┌────────────────────────┐ │
│ │ Id (PK)                │ │
│ │ RequestedBy (FK) ──────┼─┼──► Users.UserId
│ │ ApprovedBy (FK) ───────┼─┼──► Users.UserId
│ │ RegionId (FK) ─────────┼─┼──► Regions.Id
│ │ SurveyId               │ │
│ │ RequestStatus          │ │
│ └────────────────────────┘ │
└────────────────────────────┘
```

## Data Flow - User Authentication

```
┌─────────────────────────────────────────────────────────────┐
│                   USER LOGIN PROCESS                         │
└─────────────────────────────────────────────────────────────┘

1. User enters credentials
   │
   ▼
┌──────────────────┐
│ UserLoginController │
│ Login(model)        │
└──────────────────┘
   │
   │ Call SpAuthenticateUser
   ▼
┌──────────────────┐
│ Database         │
│ • Verify password│
│ • Join Users     │
│ • Join UserRoles │──────► Returns full profile
│ • Join Regions   │        with permissions
└──────────────────┘
   │
   ▼
┌──────────────────────────────────────┐
│ Store in Session:                    │
│ • UserId                             │
│ • UserName                           │
│ • RoleId                             │
│ • RoleName                           │
│ • RegionId                           │
│ • RegionName                         │
│ • All permission flags:              │
│   - CanManageAllRegions              │
│   - CanManageOwnRegion               │
│   - CanCreateUsers                   │
│   - CanManageDevices                 │
│   - CanManageModules                 │
│   - CanApproveSurveys                │
│   - CanRequestSurveys                │
│   - CanViewAllSurveys                │
│   - CanViewRegionalSurveys           │
│   - CanGenerateReports               │
│ • ReportScope                        │
└──────────────────────────────────────┘
   │
   ▼
┌──────────────────────────────────────┐
│ Redirect based on role:              │
│ • Super Admin → Dashboard (All)      │
│ • Admin → Dashboard (Regional)       │
│ • Supervisor → My Tasks              │
│ • Surveyor → Active Surveys          │
└──────────────────────────────────────┘
```

## Permission-Based UI Rendering

```
┌─────────────────────────────────────────────────────────────┐
│                    NAVIGATION SIDEBAR                        │
├─────────────────────────────────────────────────────────────┤
│                                                              │
│  @if(Session["CanManageDevices"] == true)                   │
│  {                                                           │
│    <li><a href="/Devices">Manage Devices</a></li>           │
│  }                                                           │
│                                                              │
│  @if(Session["CanManageModules"] == true)                   │
│  {                                                           │
│    <li><a href="/DeviceModules">Manage Modules</a></li>     │
│  }                                                           │
│                                                              │
│  @if(Session["CanCreateUsers"] == true)                     │
│  {                                                           │
│    <li><a href="/Users">Manage Users</a></li>               │
│  }                                                           │
│                                                              │
│  @if(Session["CanRequestSurveys"] == true)                  │
│  {                                                           │
│    <li><a href="/SurveyRequests/Create">                    │
│        Request Survey</a></li>                              │
│  }                                                           │
│                                                              │
│  @if(Session["CanApproveSurveys"] == true)                  │
│  {                                                           │
│    <li><a href="/SurveyRequests">                           │
│        Pending Approvals</a></li>                           │
│  }                                                           │
│                                                              │
│  @if(Session["CanGenerateReports"] == true)                 │
│  {                                                           │
│    <li><a href="/Reports">                                  │
│        @Session["ReportScope"] Reports</a></li>             │
│  }                                                           │
│                                                              │
└─────────────────────────────────────────────────────────────┘
```

## Report Types by Role

```
┌──────────────────────────────────────────────────────────────┐
│                    REPORT GENERATION                          │
└──────────────────────────────────────────────────────────────┘

SUPER ADMIN (Scope: All)
├─ All-Region Survey Overview
├─ Survey Performance by Region
│  ├─ East Region Stats
│  ├─ West Region Stats
│  ├─ North Region Stats
│  └─ South Region Stats
├─ User Activity Across Regions
├─ Device Usage Statistics (All)
└─ Request vs Approval Analytics (All)

ADMIN (Scope: Regional)
├─ Regional Survey Overview
├─ Surveyor Performance (in region)
│  ├─ Surveys Completed
│  ├─ Average Time
│  └─ Quality Metrics
├─ Task Distribution
├─ Request vs Approval (Regional)
└─ Device Usage (Regional)

SUPERVISOR (Scope: Own)
├─ My Team Performance
├─ Surveys Supervised
└─ Request History

SURVEYOR (Scope: Own)
├─ My Surveys
├─ Time Tracking
└─ Completion Rate
```

## Security Layers

```
┌─────────────────────────────────────────────────────────────┐
│                   SECURITY ARCHITECTURE                      │
└─────────────────────────────────────────────────────────────┘

Layer 1: DATABASE
├─ Foreign Key Constraints
├─ Check Constraints (Status, IsActive)
├─ Stored Procedure Validations
│  ├─ Permission checks before operations
│  ├─ Regional isolation enforcement
│  └─ Status validations
└─ Audit Fields (CreatedBy, ModifiedBy)

Layer 2: REPOSITORY
├─ Data Access Abstraction
├─ Input Sanitization
├─ Error Handling
└─ Transaction Management

Layer 3: CONTROLLER
├─ [Authorize] Attributes
├─ Session Validation
├─ Permission Checks
│  @if(!User.HasPermission("CreateUsers"))
│     return Unauthorized();
└─ Regional Filtering

Layer 4: VIEW
├─ Conditional Rendering
│  @if(Session["CanCreateUsers"] == true)
├─ CSRF Tokens
├─ Client-side Validation
└─ Hide sensitive data

Layer 5: NETWORK
├─ HTTPS Only
├─ Password Hashing (BCrypt)
├─ Session Encryption
└─ Rate Limiting
```

## Implementation Priority

```
Priority 1: Core Functionality
├─ ✅ Database tables
├─ ✅ Stored procedures
├─ ✅ Models
├─ ⏳ Repositories
└─ ⏳ Basic CRUD controllers

Priority 2: Authentication & Authorization
├─ ⏳ Login with permissions
├─ ⏳ Session management
├─ ⏳ Authorization filters
└─ ⏳ Permission-based navigation

Priority 3: Survey Request Workflow
├─ ⏳ Request creation (Supervisor/Surveyor)
├─ ⏳ Approval interface (Admin)
├─ ⏳ Status tracking
└─ ⏳ Notifications

Priority 4: Regional Management
├─ ⏳ Regional filtering
├─ ⏳ User assignment to regions
├─ ⏳ Regional dashboards
└─ ⏳ Cross-region restrictions

Priority 5: Reporting
├─ ⏳ Report generation engine
├─ ⏳ Role-based reports
├─ ⏳ Export functionality (PDF/Excel)
└─ ⏳ Scheduling

Priority 6: Enhancements
├─ ⏳ Notifications system
├─ ⏳ Activity logs
├─ ⏳ Advanced analytics
└─ ⏳ Mobile responsiveness
```

Legend:
✅ = Completed
⏳ = Pending
❌ = Not Allowed
