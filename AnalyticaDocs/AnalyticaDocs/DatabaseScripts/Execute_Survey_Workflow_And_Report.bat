@echo off
echo ===============================================
echo Survey Workflow and Report Setup
echo ===============================================
echo.
echo This script will create the new survey workflow
echo and reporting stored procedures.
echo.
echo Press any key to continue or Ctrl+C to cancel...
pause >nul

echo.
echo Executing Survey_Workflow_Management.sql...
sqlcmd -S localhost -d VLAccess -E -i "Survey_Workflow_Management.sql"

if %ERRORLEVEL% NEQ 0 (
    echo.
    echo ERROR: Failed to create workflow stored procedures!
    echo Please check the error messages above.
    pause
    exit /b 1
)

echo.
echo Executing Survey_Report_Data.sql...
sqlcmd -S localhost -d VLAccess -E -i "Survey_Report_Data.sql"

if %ERRORLEVEL% NEQ 0 (
    echo.
    echo ERROR: Failed to create reporting stored procedure!
    echo Please check the error messages above.
    pause
    exit /b 1
)

echo.
echo ===============================================
echo SUCCESS! Survey Workflow and Report System Created
echo ===============================================
pause
