@echo off
echo ===============================================
echo User Roles and Regions Setup
echo ===============================================
echo.
echo This script will create the user management system
echo with roles, regions, and approval workflow.
echo.
echo Press any key to continue or Ctrl+C to cancel...
pause >nul

echo.
echo Executing User_Roles_And_Regions.sql...
sqlcmd -S localhost -d VLAccess -E -i "User_Roles_And_Regions.sql"

if %ERRORLEVEL% NEQ 0 (
    echo.
    echo ERROR: Failed to create tables and roles!
    echo Please check the error messages above.
    pause
    exit /b 1
)

echo.
echo Executing User_Management_SPs.sql...
sqlcmd -S localhost -d VLAccess -E -i "User_Management_SPs.sql"

if %ERRORLEVEL% NEQ 0 (
    echo.
    echo ERROR: Failed to create stored procedures!
    echo Please check the error messages above.
    pause
    exit /b 1
)

echo.
echo ===============================================
echo SUCCESS! User Management System Created
echo ===============================================
echo.
echo Tables Created:
echo   - Regions (East, West, North, South)
echo   - UserRoles (Super Admin, Admin, Supervisor, Surveyor)
echo   - Users (Enhanced with regions)
echo   - SurveyRequests (Approval workflow)
echo.
echo Stored Procedures Created:
echo   - SpCreateUser
echo   - SpUpdateUser
echo   - SpAuthenticateUser
echo   - SpGetUsersByRoleAndRegion
echo   - SpGetUserById
echo   - SpCheckUserPermission
echo   - SpGetActiveRegions
echo   - SpGetActiveUserRoles
echo   - SpCreateSurveyRequest
echo   - SpApproveSurveyRequest
echo   - SpGetPendingSurveyRequests
echo.
echo Next Steps:
echo   1. Review README_UserRoles.md for documentation
echo   2. Update repository interfaces (IUserRoles, IAdmin)
echo   3. Update controllers for regional filtering
echo   4. Update views with region support
echo.
echo ===============================================
pause
