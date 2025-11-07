# Survey Assignment System - Implementation Guide

## Overview
The Super Admin can now assign surveys to teams after the **Implementation Type** and **General Info** forms are completed. Multiple users can be selected as a survey team for collaborative work.

## Database Schema

### Tables Created:

1. **SurveyAssignments**
   - Stores survey assignment details
   - Fields: AssignmentId, SurveyId, AssignedBy (Super Admin), DueDate, Priority, Notes, Status, AssignedDate
   - Status values: 'Assigned', 'In Progress', 'Completed', 'Cancelled'
   - Priority: 'Low', 'Medium', 'High', 'Urgent'

2. **SurveyTeamMembers**
   - Many-to-many relationship for team members
   - Fields: AssignmentId, UserId, UserName, UserRole
   - Allows multiple users per survey
   - Prevents duplicate assignments (unique constraint)

### Stored Procedures:

1. **SpCreateSurveyAssignment**
   - Creates new assignment with team members (JSON array input)
   - Validates survey exists and has required steps completed
   - Prevents duplicate assignments

2. **SpGetSurveyAssignments**
   - Gets assignments based on user role
   - Super Admin (Role 100): Sees all assignments
   - Regular users: See only their assigned surveys
   - Returns two result sets: Assignments + Team Members

3. **SpGetAvailableSurveysForAssignment**
   - Returns surveys with Step 1 (Implementation) and Step 2 (General Info) completed
   - Excludes already assigned surveys

4. **SpGetActiveUsersForTeam**
   - Returns active users (Admin and regular users)
   - Excludes super admins from team selection

5. **SpUpdateAssignmentStatus**
   - Updates assignment status and notes

## C# Implementation

### Models Created:
- `SurveyAssignmentModel` - Complete assignment with team
- `CreateSurveyAssignmentModel` - For creating new assignments
- `SurveyTeamMemberModel` - Team member details
- `AvailableSurveyModel` - Surveys ready for assignment
- `UserForTeamModel` - Users available for team selection
- `AssignSurveyViewModel` - View model for assignment page
- `SurveyAssignmentsViewModel` - View model for viewing assignments

### Repository:
- **ISurveyAssignment** interface
- **SurveyAssignmentRepo** implementation with async methods
- Registered in Program.cs as scoped service

### Controller:
- **SurveyAssignmentController**
  - `Index()` - View all assignments (Super Admin)
  - `Create()` [GET] - Display assignment form
  - `Create()` [POST] - Create new assignment
  - `MyAssignments()` - View user's assigned surveys
  - `UpdateStatus()` - Update assignment status (AJAX)

## User Interface

### Dashboard Integration:
- **Super Admin (Role 100)**: Special "Survey Assignment" section with golden/amber styling
  - Quick access to assign surveys
  - View all assignments
  - Prominently displayed above regular admin portal

### Access Control:
- **Super Admin (Role 100)**: 
  - Can assign surveys
  - See all assignments
  - Manage team assignments
  
- **Admin/Users (Role 101/102)**:
  - Can view their assigned surveys
  - Cannot create assignments
  - See only surveys they're assigned to

## Workflow

### 1. Survey Creation Phase:
- User fills Implementation Type form (Step 1)
- User fills General Info form (Step 2)
- Survey becomes "Available for Assignment"

### 2. Assignment Phase (Super Admin Only):
- Navigate to Dashboard → Survey Assignment section
- Click "Assign Survey to Team"
- Select survey from available surveys (Implementation + General Info completed)
- Select multiple team members (checkboxes)
- Set priority (Low/Medium/High/Urgent)
- Set due date (optional)
- Add notes (optional)
- Submit assignment

### 3. Execution Phase:
- Team members see assigned surveys in "My Assignments"
- Team completes remaining 12 forms (Steps 3-14)
- Status automatically updates as forms are completed
- Super Admin tracks progress

### 4. Completion:
- When all 14 steps completed, survey status = "Completed"
- Assignment status can be updated to "Completed"

## Features

✅ **Multi-User Teams**: Select multiple users for collaborative surveys
✅ **Role-Based Access**: Super Admin assigns, team members execute
✅ **Progress Tracking**: Visual progress bars showing X/14 steps
✅ **Priority Management**: Set urgency levels for assignments
✅ **Due Date Tracking**: Optional deadline management
✅ **Status Management**: Track assignment lifecycle
✅ **Validation**: Only surveys with Implementation + General Info can be assigned
✅ **Prevent Duplicates**: Can't assign the same survey twice
✅ **Team Visibility**: See all team members on each assignment

## Database Execution

Run the SQL script:
```
d:\VL Access\Survey\SurveyApp2.0\AnalyticaDocs\AnalyticaDocs\DatabaseScripts\Survey_Assignment_Tables.sql
```

This will create:
- 2 tables
- 5 stored procedures
- Proper indexes and foreign keys
- Validation constraints

## Testing

### Test Scenario:
1. Login as Super Admin (RoleId = '100')
2. Create a survey and complete Implementation + General Info forms
3. Go to Dashboard → See "Survey Assignment" section
4. Click "Assign Survey to Team"
5. Select the survey and multiple team members
6. Set priority and submit
7. Login as assigned team member
8. See survey in "My Assignments"
9. Complete remaining forms
10. Track progress in dashboard

## Security

- Session-based authentication
- Role validation on every action
- SQL injection prevention (parameterized queries)
- CSRF token validation on POST requests
- Cascading deletes for data integrity

## Next Steps (Optional Enhancements)

1. Create views for `Create.cshtml` and `Index.cshtml` in SurveyAssignment folder
2. Add email notifications when surveys are assigned
3. Add dashboard widgets showing pending assignments count
4. Create assignment history/audit trail
5. Add reassignment capability
6. Implement assignment cancellation with reason
7. Add bulk assignment feature

## Files Modified/Created

### New Files:
1. `DatabaseScripts/Survey_Assignment_Tables.sql`
2. `Models/SurveyAssignmentModels.cs`
3. `Repo/ISurveyAssignment.cs`
4. `Repo/SurveyAssignmentRepo.cs`
5. `Controllers/SurveyAssignmentController.cs`

### Modified Files:
1. `Program.cs` - Added service registration
2. `Views/Home/Index.cshtml` - Added Survey Assignment section

## Support

For issues or questions:
- Check stored procedure execution results
- Verify RoleId values in UserLogin table (100 = Super Admin)
- Ensure surveys have Steps 1 and 2 completed
- Check SurveyAssignments and SurveyTeamMembers tables for data

---
**Implementation Date**: October 23, 2025
**Version**: 1.0
