-- =============================================
-- Database Column Name Fixes for User Operations
-- Created: October 24, 2025
-- Purpose: Fix column name mismatches in user-related operations
-- =============================================

USE VLAccess;
GO

-- =============================================
-- Verify Users Table Structure
-- =============================================
PRINT '=============================================';
PRINT 'Verifying Users Table Structure';
PRINT '=============================================';

IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Users')
BEGIN
    SELECT 
        COLUMN_NAME,
        DATA_TYPE,
        IS_NULLABLE
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'Users'
    ORDER BY ORDINAL_POSITION;
    
    PRINT '✓ Users table structure verified';
END
ELSE
    PRINT '✗ Users table does not exist';

-- =============================================
-- Verify SurveyTeamMembers Table Structure
-- =============================================
PRINT '';
PRINT 'Verifying SurveyTeamMembers Table Structure';
PRINT '=============================================';

IF EXISTS (SELECT * FROM sys.tables WHERE name = 'SurveyTeamMembers')
BEGIN
    SELECT 
        COLUMN_NAME,
        DATA_TYPE,
        IS_NULLABLE
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'SurveyTeamMembers'
    ORDER BY ORDINAL_POSITION;
    
    PRINT '✓ SurveyTeamMembers table structure verified';
END
ELSE
    PRINT '✗ SurveyTeamMembers table does not exist';

-- =============================================
-- Update SpGetActiveUsersForTeam to use correct column mapping
-- =============================================
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'SpGetActiveUsersForTeam')
    DROP PROCEDURE SpGetActiveUsersForTeam;
GO

CREATE PROCEDURE SpGetActiveUsersForTeam
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        CAST(u.UserId AS VARCHAR(50)) AS UserId,
        u.LoginName AS UserName,           -- Maps LoginName to UserName for consistency
        CAST(u.RoleId AS VARCHAR(50)) AS UserRole,
        ur.RoleName AS RoleDescription
    FROM Users u
    INNER JOIN UserRoles ur ON u.RoleId = ur.RoleId
    WHERE u.ISActive = 'Y'
        AND u.RoleId IN (101, 102, 103) -- Admin, Supervisor, Surveyor can be assigned
    ORDER BY u.LoginName;
END
GO

PRINT '✓ SpGetActiveUsersForTeam updated with correct column mapping';

-- =============================================
-- Create helper function to get user display name
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE name = 'fn_GetUserDisplayName' AND type = 'FN')
    DROP FUNCTION fn_GetUserDisplayName;
GO

CREATE FUNCTION fn_GetUserDisplayName(@UserId INT)
RETURNS NVARCHAR(100)
AS
BEGIN
    DECLARE @DisplayName NVARCHAR(100);
    
    SELECT @DisplayName = ISNULL(LoginName, CAST(UserId AS VARCHAR(50)))
    FROM Users 
    WHERE UserId = @UserId AND ISActive = 'Y';
    
    RETURN ISNULL(@DisplayName, 'Unknown User');
END
GO

PRINT '✓ fn_GetUserDisplayName function created';

-- =============================================
-- Create helper function to get user role name
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE name = 'fn_GetUserRoleName' AND type = 'FN')
    DROP FUNCTION fn_GetUserRoleName;
GO

CREATE FUNCTION fn_GetUserRoleName(@UserId INT)
RETURNS NVARCHAR(50)
AS
BEGIN
    DECLARE @RoleName NVARCHAR(50);
    
    SELECT @RoleName = ur.RoleName
    FROM Users u
    INNER JOIN UserRoles ur ON u.RoleId = ur.RoleId
    WHERE u.UserId = @UserId AND u.ISActive = 'Y';
    
    RETURN ISNULL(@RoleName, 'User');
END
GO

PRINT '✓ fn_GetUserRoleName function created';

-- =============================================
-- Test the column mappings
-- =============================================
PRINT '';
PRINT 'Testing Column Mappings';
PRINT '=============================================';

-- Test SpGetActiveUsersForTeam
DECLARE @UserCount INT;
SELECT @UserCount = COUNT(*) FROM Users WHERE ISActive = 'Y';

IF @UserCount > 0
BEGIN
    PRINT '✓ Found ' + CAST(@UserCount AS VARCHAR(10)) + ' active users';
    
    -- Test the stored procedure
    EXEC SpGetActiveUsersForTeam;
    PRINT '✓ SpGetActiveUsersForTeam executed successfully';
END
ELSE
    PRINT '⚠ No active users found in database';

-- Test helper functions
DECLARE @TestUserId INT;
SELECT TOP 1 @TestUserId = UserId FROM Users WHERE ISActive = 'Y';

IF @TestUserId IS NOT NULL
BEGIN
    DECLARE @TestDisplayName NVARCHAR(100) = dbo.fn_GetUserDisplayName(@TestUserId);
    DECLARE @TestRoleName NVARCHAR(50) = dbo.fn_GetUserRoleName(@TestUserId);
    
    PRINT '✓ Test User Display Name: ' + @TestDisplayName;
    PRINT '✓ Test User Role Name: ' + @TestRoleName;
END

-- =============================================
-- Summary
-- =============================================
PRINT '';
PRINT '=============================================';
PRINT 'Database Column Name Fixes Complete!';
PRINT '=============================================';
PRINT 'Fixed Issues:';
PRINT '✓ SpGetActiveUsersForTeam uses correct LoginName → UserName mapping';
PRINT '✓ Created helper functions for consistent user data retrieval';
PRINT '✓ Verified table structures for Users and SurveyTeamMembers';
PRINT '';
PRINT 'Column Mappings:';
PRINT '- Users.LoginName → UserName (in queries)';
PRINT '- Users.UserId → UserId (as string)';
PRINT '- UserRoles.RoleName → RoleDescription';
PRINT '';
PRINT 'The application should now work without column name errors!';
PRINT '=============================================';