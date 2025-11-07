@echo off
echo ============================================
echo Creating Survey Setup Stored Procedures
echo ============================================
echo.
echo Connecting to SQL Server (Local)...
echo Database: VLAccess
echo.

sqlcmd -S "(Local)" -E -d VLAccess -i "Quick_Fix_Survey_SPs.sql"

if %ERRORLEVEL% EQU 0 (
    echo.
    echo ============================================
    echo SUCCESS! Stored procedures created.
    echo ============================================
    echo.
    echo The following have been created:
    echo   1. SpSaveSurveyImplementationType
    echo   2. SpSaveSurveyGeneralInfo
    echo.
    echo You can now test the survey assignment flow.
    echo.
) else (
    echo.
    echo ============================================
    echo ERROR! Failed to execute SQL script.
    echo ============================================
    echo.
    echo Please check:
    echo   1. SQL Server is running
    echo   2. Database name is correct (VLAccess)
    echo   3. You have proper permissions
    echo.
)

pause
