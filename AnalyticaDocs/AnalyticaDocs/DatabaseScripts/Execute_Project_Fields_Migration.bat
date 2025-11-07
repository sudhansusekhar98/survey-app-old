@echo off
echo =============================================
echo Project Fields Migration Script
echo =============================================
echo.
echo This script will add project fields to the survey system
echo including:
echo - ProjectName
echo - ClientContactName
echo - ClientContactNumber
echo - ClientEmail
echo - ProjectReferenceNumber
echo.
echo It will also update the following stored procedures:
echo - SpSaveSurveyGeneralInfo
echo - SpGetSurveyDetails
echo.

set /p confirm="Do you want to continue? (Y/N): "
if /i "%confirm%" neq "Y" (
    echo Operation cancelled by user.
    pause
    exit /b 1
)

echo.
echo Executing migration script...
echo.

sqlcmd -S .\SQLEXPRESS -d VLAccess -i "Add_Project_Fields_Migration.sql"

if %ERRORLEVEL% equ 0 (
    echo.
    echo =============================================
    echo Migration completed successfully!
    echo =============================================
    echo.
    echo The database has been updated with project fields.
    echo You can now use the enhanced survey forms with project information.
) else (
    echo.
    echo =============================================
    echo Migration failed!
    echo =============================================
    echo.
    echo Please check the error messages above and try again.
    echo You may need to verify your database connection settings.
)

echo.
pause