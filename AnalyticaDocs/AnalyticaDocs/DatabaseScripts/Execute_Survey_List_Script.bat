@echo off
echo ============================================
echo Executing Survey List Management SQL Script
echo ============================================
echo.
echo Connecting to SQL Server (Local)...
echo Database: VLAccess
echo.

sqlcmd -S "(Local)" -E -d VLAccess -i "Survey_List_Management.sql"

if %ERRORLEVEL% EQU 0 (
    echo.
    echo ============================================
    echo SUCCESS! Stored procedures created.
    echo ============================================
    echo.
    echo The following stored procedures are now available:
    echo 1. SpGetSurveyListWithStatus
    echo 2. SpGetSurveyStatusCounts
    echo 3. SpGetAvailableSurveysForAssignment
    echo.
    echo You can now restart your application.
    echo.
) else (
    echo.
    echo ============================================
    echo ERROR! Failed to execute SQL script.
    echo ============================================
    echo.
    echo Please check:
    echo 1. SQL Server is running
    echo 2. Database 'VLAccess' exists
    echo 3. You have permissions to create stored procedures
    echo.
    echo Alternative: Open SQL Server Management Studio and run the script manually.
    echo.
)

pause
