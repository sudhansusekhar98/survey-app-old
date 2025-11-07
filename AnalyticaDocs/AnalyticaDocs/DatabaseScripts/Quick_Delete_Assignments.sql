-- =============================================
-- Quick Delete All Assigned Surveys
-- WARNING: This will permanently delete data!
-- =============================================

USE VLAccess;
GO

-- Quick deletion without backups
BEGIN TRANSACTION;

-- Delete team members first (foreign key constraint)
DELETE FROM SurveyTeamMembers;
PRINT 'Deleted ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' team member records';

-- Delete assignments
DELETE FROM SurveyAssignments;
PRINT 'Deleted ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' assignment records';

-- Optional: Delete all survey data (uncomment if needed)
-- DELETE FROM SurveyData_GeneralInfo;
-- DELETE FROM SurveyData_ImplementationType;
-- DELETE FROM SurveySteps;
-- DELETE FROM Surveys;

-- Reset identity counters
DBCC CHECKIDENT ('SurveyAssignments', RESEED, 0);
DBCC CHECKIDENT ('SurveyTeamMembers', RESEED, 0);

COMMIT TRANSACTION;

PRINT 'All survey assignments deleted successfully!';

-- Verify deletion
SELECT 'SurveyAssignments' AS Table_Name, COUNT(*) AS Record_Count FROM SurveyAssignments
UNION ALL
SELECT 'SurveyTeamMembers', COUNT(*) FROM SurveyTeamMembers;

GO