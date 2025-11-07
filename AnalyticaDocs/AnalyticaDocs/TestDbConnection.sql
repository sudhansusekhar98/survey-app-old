-- Test script to verify database structure for assignments
USE VLAccess;

-- Check if tables exist
SELECT 'SurveyAssignments table exists' AS Message 
WHERE EXISTS (SELECT * FROM sys.tables WHERE name = 'SurveyAssignments');

SELECT 'SurveyTeamMembers table exists' AS Message 
WHERE EXISTS (SELECT * FROM sys.tables WHERE name = 'SurveyTeamMembers');

-- Check SurveyAssignments table structure
SELECT 
    COLUMN_NAME,
    DATA_TYPE,
    IS_NULLABLE,
    COLUMN_DEFAULT
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'SurveyAssignments'
ORDER BY ORDINAL_POSITION;

-- Check SurveyTeamMembers table structure  
SELECT 
    COLUMN_NAME,
    DATA_TYPE,
    IS_NULLABLE,
    COLUMN_DEFAULT
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'SurveyTeamMembers'
ORDER BY ORDINAL_POSITION;

-- Sample data check
SELECT TOP 5 
    Id, SurveyId, AssignedBy, DueDate, Priority, Status, Notes
FROM SurveyAssignments;

-- Check team members
SELECT TOP 5 
    Id, AssignmentId, UserId, UserName, UserRole
FROM SurveyTeamMembers;