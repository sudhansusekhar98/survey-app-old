-- =============================================
-- Migrate Users from LoginMaster to New Users Table
-- Created: October 23, 2025
-- Description: Migrates existing users from LoginMaster to new Users table
-- =============================================

USE VLAccess;
GO

PRINT 'Starting user migration from LoginMaster to Users table...';
PRINT '';

-- Temporarily disable foreign key constraint
ALTER TABLE Users NOCHECK CONSTRAINT FK_Users_CreatedBy;
ALTER TABLE Users NOCHECK CONSTRAINT FK_Users_ModifiedBy;

-- Set IDENTITY_INSERT ON to preserve UserIDs
SET IDENTITY_INSERT Users ON;

-- Migrate users from LoginMaster to new Users table
INSERT INTO Users (UserId, LoginId, LoginName, LoginPassword, RoleId, RegionId, MobileNo, EmailID, ISActive, CreatedBy, CreatedDate)
SELECT 
    UserID,
    LoginID,
    LoginName,
    LoginPassword,
    CASE 
        WHEN RoleID = '100' THEN 100  -- Super Admin
        WHEN RoleID = '101' THEN 101  -- Admin
        WHEN RoleID = '102' THEN 102  -- Supervisor (was Limited User)
        WHEN RoleID = '103' THEN 103  -- Surveyor (was Special User)
        ELSE 101  -- Default to Admin if unknown
    END,
    CASE 
        WHEN RoleID = '100' THEN NULL  -- Super Admin has no region
        ELSE 1  -- Default to East region for other users
    END,
    MobileNo,
    EmailID,
    ISActive,
    CreateBy,
    GETDATE()
FROM LoginMaster
WHERE UserID NOT IN (SELECT UserId FROM Users WHERE UserId = LoginMaster.UserID);

-- Set IDENTITY_INSERT OFF
SET IDENTITY_INSERT Users OFF;

-- Re-enable foreign key constraints
ALTER TABLE Users CHECK CONSTRAINT FK_Users_CreatedBy;
ALTER TABLE Users CHECK CONSTRAINT FK_Users_ModifiedBy;

PRINT 'Users migrated successfully!';
PRINT '';

-- Display migrated users
PRINT 'Migrated users:';
SELECT 
    u.UserId,
    u.LoginId,
    u.LoginName,
    ur.RoleName,
    r.RegionName,
    u.ISActive
FROM Users u
INNER JOIN UserRoles ur ON u.RoleId = ur.RoleId
LEFT JOIN Regions r ON u.RegionId = r.Id
ORDER BY u.UserId;
GO

PRINT '';
PRINT '===========================================';
PRINT 'Migration completed successfully!';
PRINT '===========================================';
PRINT '';
GO
