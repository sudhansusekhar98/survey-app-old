@echo off
echo Executing SpGetSurveyDetails stored procedure...
echo.

sqlcmd -S "(Local)" -E -d VLAccess -i SpGetSurveyDetails.sql

if %ERRORLEVEL% NEQ 0 (
    echo.
    echo ERROR: Failed to execute SpGetSurveyDetails.sql
    echo Please check:
    echo 1. SQL Server is running
    echo 2. Database 'VLAccess' exists
    echo 3. You have proper permissions
    pause
    exit /b 1
)

echo.
echo SUCCESS: SpGetSurveyDetails stored procedure created successfully!
echo.
pause