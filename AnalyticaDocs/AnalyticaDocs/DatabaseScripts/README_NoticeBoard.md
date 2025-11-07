# Notice Board System

## Overview
The Notice Board system allows **admins** and **super admins** to post announcements, updates, and important notices that are visible to all users of the application.

## Features

### Admin/Super Admin Features
- ✅ Create new notices
- ✅ Edit own notices (only creator can edit)
- ✅ Delete own notices (only creator can delete)
- ✅ Set notice type (Info, Success, Warning, Primary, Danger)
- ✅ Set priority level (Normal, Medium, High)
- ✅ Set expiry date for automatic hiding
- ✅ Activate/Deactivate notices
- ✅ View all notices (active and inactive)

### User Features
- ✅ View all active notices
- ✅ Recent notices displayed on dashboard
- ✅ Color-coded notice types
- ✅ Time-based sorting (recent first)

## Database Structure

### Table: `NoticeBoard`
```sql
- NoticeID (int, Primary Key, Identity)
- Title (nvarchar(200), Required)
- Description (nvarchar(1000), Optional)
- NoticeType (nvarchar(50)) - info, warning, success, primary, danger
- Priority (int) - 0=Normal, 1=Medium, 2=High
- IsActive (bit) - Active/Inactive status
- CreatedBy (nvarchar(100)) - Creator name
- CreatedByUserID (int) - Creator user ID
- CreatedDate (datetime) - Creation timestamp
- LastModifiedBy (nvarchar(100)) - Last modifier name
- LastModifiedDate (datetime) - Last modification timestamp
- ExpiryDate (datetime, Optional) - Auto-hide after this date
```

## Stored Procedures

| Stored Procedure | Description |
|-----------------|-------------|
| `SP_GetActiveNotices` | Get all active, non-expired notices |
| `SP_GetAllNotices` | Get all notices (for admin view) |
| `SP_GetNoticeByID` | Get specific notice by ID |
| `SP_InsertNotice` | Create new notice |
| `SP_UpdateNotice` | Update notice (permission check included) |
| `SP_DeleteNotice` | Delete notice (permission check included) |
| `SP_GetRecentNotices` | Get recent notices for dashboard |

## Setup Instructions

### 1. Database Setup
Run the SQL script to create the notice board table and stored procedures:

```bash
cd DatabaseScripts
.\Execute_NoticeBoard_Setup.bat
```

Or manually execute:
```bash
sqlcmd -S YOUR_SERVER -d VLAccess -E -i NoticeBoard_Table_And_SP.sql
```

### 2. Verify Installation
After running the script, verify:
- ✅ `NoticeBoard` table exists
- ✅ 8 stored procedures created
- ✅ 4 sample notices inserted

## Usage Guide

### For Admins/Super Admins

#### Creating a Notice
1. Navigate to **Notice Board** from the sidebar
2. Click **Create Notice**
3. Fill in the form:
   - **Title**: Brief heading (required)
   - **Description**: Detailed message (optional)
   - **Type**: Select appropriate type
     - `Info` - General information
     - `Success` - Positive updates
     - `Warning` - Important alerts
     - `Primary` - Regular updates
     - `Danger` - Critical alerts
   - **Priority**: Normal, Medium, or High
   - **Expiry Date**: Optional auto-hide date
4. Click **Create Notice**

#### Editing a Notice
1. Go to **Notice Board**
2. Find your notice (only shows edit option for your own notices)
3. Click **Edit**
4. Make changes
5. Click **Update Notice**

#### Deleting a Notice
1. Go to **Notice Board**
2. Find your notice
3. Click **Delete**
4. Confirm deletion

### For Regular Users
- View notices on **Dashboard** (recent 4 notices)
- Click **View all** to see all active notices
- Notices are automatically sorted by priority and date

## Notice Types and Colors

| Type | Color | Icon | Use Case |
|------|-------|------|----------|
| Info | Blue | ℹ️ | General announcements |
| Success | Green | ✓ | Completed tasks, achievements |
| Warning | Yellow | ⚠️ | Important reminders |
| Primary | Purple | 📅 | Events, meetings |
| Danger | Red | ✖ | Critical alerts, urgent issues |

## Priority Levels

| Priority | Badge Color | Display Order |
|----------|------------|---------------|
| High (2) | Red | First |
| Medium (1) | Yellow | Second |
| Normal (0) | Gray | Last |

## Permissions

### Create Notice
- ✅ Admin (RoleId: 101)
- ✅ Super Admin (RoleId: 100)
- ❌ Regular Users

### Edit Notice
- ✅ Only the creator of the notice
- Enforced at database level via stored procedure

### Delete Notice
- ✅ Only the creator of the notice
- Enforced at database level via stored procedure

### View Notices
- ✅ All users can view active notices
- ✅ Admins can view all notices (active + inactive)

## Dashboard Integration

The dashboard displays the 4 most recent active notices with:
- Notice type icon and color
- Title
- Time ago (e.g., "2 hours ago")
- Link to view all notices
- Link to manage notices (admin only)

## API Endpoints

| Method | Route | Description | Access |
|--------|-------|-------------|--------|
| GET | `/NoticeBoard` | View all notices (admin) | Admin/Super Admin |
| GET | `/NoticeBoard/Create` | Create notice form | Admin/Super Admin |
| POST | `/NoticeBoard/Create` | Submit new notice | Admin/Super Admin |
| GET | `/NoticeBoard/Edit/{id}` | Edit notice form | Creator only |
| POST | `/NoticeBoard/Edit/{id}` | Update notice | Creator only |
| POST | `/NoticeBoard/Delete/{id}` | Delete notice | Creator only |
| GET | `/NoticeBoard/ViewAll` | View active notices | All users |

## Code Files

### Models
- `Models/NoticeBoardModel.cs` - Notice board data model

### Controllers
- `Controllers/NoticeBoardController.cs` - Notice board controller

### Repository
- `Repo/INoticeBoard.cs` - Repository interface
- `Repo/NoticeBoardRepo.cs` - Repository implementation

### Views
- `Views/NoticeBoard/Index.cshtml` - Admin management page
- `Views/NoticeBoard/Create.cshtml` - Create notice form
- `Views/NoticeBoard/Edit.cshtml` - Edit notice form
- `Views/NoticeBoard/ViewAll.cshtml` - Public notice board

### Database
- `DatabaseScripts/NoticeBoard_Table_And_SP.sql` - Database setup
- `DatabaseScripts/Execute_NoticeBoard_Setup.bat` - Batch installer

## Sample Data

The setup script includes 4 sample notices:
1. Survey On Omfed-BBSR postponed (Warning, High Priority)
2. ARD-Khurda prepared (Success, Medium Priority)
3. New survey template available (Info, Normal Priority)
4. Team meeting scheduled (Primary, Medium Priority)

## Best Practices

### For Notice Creators
1. ✅ Use clear, concise titles
2. ✅ Choose appropriate notice types
3. ✅ Set priority based on urgency
4. ✅ Use expiry dates for time-sensitive notices
5. ✅ Keep descriptions brief but informative
6. ✅ Deactivate outdated notices instead of deleting

### For Developers
1. ✅ Always check user permissions before allowing edits
2. ✅ Use stored procedures for database operations
3. ✅ Validate input on both client and server side
4. ✅ Log all notice creation/edit/delete actions
5. ✅ Cache notice list for better performance

## Troubleshooting

### Issue: Notices not appearing on dashboard
- Check if notices are set to `IsActive = 1`
- Verify `ExpiryDate` is null or in the future
- Ensure `SP_GetRecentNotices` is working

### Issue: Cannot edit/delete notice
- Verify you are the creator (CreatedByUserID matches your UserID)
- Check session UserID is set correctly
- Review stored procedure permissions

### Issue: Database errors
- Verify connection string in `appsettings.json`
- Ensure all stored procedures are created
- Check SQL Server permissions

## Future Enhancements

Potential features for future versions:
- [ ] Notice read receipts/acknowledgments
- [ ] Email notifications for high-priority notices
- [ ] Rich text editor for descriptions
- [ ] Attach files to notices
- [ ] Notice categories/tags
- [ ] Schedule notices for future posting
- [ ] Notice templates
- [ ] Pinned notices
- [ ] Notice reactions/comments

## Support

For issues or questions:
1. Check this README
2. Review database logs
3. Check application logs
4. Contact system administrator

---

**Version**: 1.0  
**Last Updated**: October 23, 2025  
**Author**: System Administrator
