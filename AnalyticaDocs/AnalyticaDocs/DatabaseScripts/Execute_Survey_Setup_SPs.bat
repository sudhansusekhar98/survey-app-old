@echo off
REM ============================================
REM Execute Survey Project Setup Stored Procedures
REM ============================================

echo.
echo ============================================
echo Executing Survey Project Setup SPs Script...
echo ============================================
echo.

REM Update these variables with your SQL Server details
set SERVER=localhost
set DATABASE=SurveyBD
set USERNAME=sa
set PASSWORD=yourpassword

REM Uncomment the line below if using Windows Authentication
REM sqlcmd -S %SERVER% -d %DATABASE% -E -i "Survey_Project_Setup_SPs.sql"

REM Use the line below for SQL Server Authentication
sqlcmd -S %SERVER% -d %DATABASE% -U %USERNAME% -P %PASSWORD% -i "Survey_Project_Setup_SPs.sql"

if %ERRORLEVEL% EQU 0 (
    echo.
    echo ============================================
    echo Survey Project Setup SPs executed successfully!
    echo ============================================
) else (
    echo.
    echo ============================================
    echo ERROR: Failed to execute Survey Project Setup SPs!
    echo ============================================
)

echo.
pause
