-- Check the actual structure of SurveyTeamMembers table
SELECT 
    COLUMN_NAME,
    DATA_TYPE,
    IS_NULLABLE,
    COLUMN_DEFAULT
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'SurveyTeamMembers'
ORDER BY ORDINAL_POSITION;

-- Check if there's any data in the table
SELECT TOP 5 * FROM SurveyTeamMembers;