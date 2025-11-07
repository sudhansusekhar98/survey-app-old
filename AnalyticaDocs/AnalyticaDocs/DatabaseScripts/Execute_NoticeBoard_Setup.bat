@echo off
echo ========================================
echo Notice Board Setup Script
echo ========================================
echo.

REM Update these variables with your SQL Server details
set SERVER_NAME=(Local)
set DATABASE_NAME=VLAccess

echo Server: %SERVER_NAME%
echo Database: %DATABASE_NAME%
echo.
echo Executing NoticeBoard_Table_And_SP.sql...
echo.

sqlcmd -S %SERVER_NAME% -d %DATABASE_NAME% -E -i NoticeBoard_Table_And_SP.sql

if %ERRORLEVEL% EQU 0 (
    echo.
    echo ========================================
    echo Script executed successfully!
    echo ========================================
) else (
    echo.
    echo ========================================
    echo Error executing script!
    echo Error Code: %ERRORLEVEL%
    echo ========================================
)

echo.
pause
