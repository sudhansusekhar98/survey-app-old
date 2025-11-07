@echo off
echo ============================================
echo Creating Survey Assignment Tables
echo ============================================
echo.
echo Connecting to SQL Server (Local)...
echo Database: VLAccess
echo.

sqlcmd -S "(Local)" -E -d VLAccess -i "Survey_Assignment_Tables.sql"

if %ERRORLEVEL% EQU 0 (
    echo.
    echo ============================================
    echo SUCCESS! Tables and stored procedures created.
    echo ============================================
    echo.
    echo The following have been created:
    echo Tables:
    echo   1. SurveyAssignments
    echo   2. SurveyTeamMembers
    echo.
    echo Stored Procedures:
    echo   1. SpCreateSurveyAssignment
    echo   2. SpGetSurveyAssignments
    echo   3. SpGetAvailableSurveysForAssignment
    echo   4. SpGetActiveUsersForTeam
    echo   5. SpUpdateAssignmentStatus
    echo.
    echo You can now restart your application.
    echo.
) else (
    echo.
    echo ============================================
    echo ERROR! Failed to execute SQL script.
    echo ============================================
    echo.
)

pause
