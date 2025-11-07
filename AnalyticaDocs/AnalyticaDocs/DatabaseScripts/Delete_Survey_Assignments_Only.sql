-- =============================================
-- Delete Only Survey Assignments (Conservative)
-- Created: October 24, 2025
-- Description: Delete only assignments, keep survey data intact
-- This is safer if you want to reassign surveys later
-- =============================================

USE VLAccess;
GO

PRINT 'Deleting Survey Assignments Only (Conservative Mode)...';
PRINT '';

BEGIN TRANSACTION DeleteAssignmentsOnly;

BEGIN TRY
    DECLARE @DeletedAssignments INT = 0;
    DECLARE @DeletedTeamMembers INT = 0;

    -- Get counts before deletion
    SELECT @DeletedAssignments = COUNT(*) FROM SurveyAssignments WHERE IsActive = 'Y';
    SELECT @DeletedTeamMembers = COUNT(*) FROM SurveyTeamMembers WHERE IsActive = 'Y';
    
    PRINT 'Current Assignment Counts:';
    PRINT '- Active Survey Assignments: ' + CAST(@DeletedAssignments AS VARCHAR(10));
    PRINT '- Active Team Members: ' + CAST(@DeletedTeamMembers AS VARCHAR(10));
    PRINT '';

    -- Delete team members first (foreign key constraint)
    DELETE FROM SurveyTeamMembers;
    PRINT 'Deleted ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' team member records';

    -- Delete assignments
    DELETE FROM SurveyAssignments;
    PRINT 'Deleted ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' assignment records';

    -- Reset identity columns
    DBCC CHECKIDENT ('SurveyAssignments', RESEED, 0);
    DBCC CHECKIDENT ('SurveyTeamMembers', RESEED, 0);
    
    COMMIT TRANSACTION DeleteAssignmentsOnly;
    
    PRINT '';
    PRINT '=============================================';
    PRINT 'ASSIGNMENT DELETION COMPLETED SUCCESSFULLY!';
    PRINT '=============================================';
    PRINT 'Survey data remains intact and can be reassigned.';
    PRINT '=============================================';

END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION DeleteAssignmentsOnly;
    
    PRINT 'ERROR: ' + ERROR_MESSAGE();
    PRINT 'Transaction rolled back.';
END CATCH

-- Verification
PRINT '';
PRINT 'Verification - Assignment counts after deletion:';
SELECT 'SurveyAssignments' AS TableName, COUNT(*) AS RecordCount FROM SurveyAssignments
UNION ALL
SELECT 'SurveyTeamMembers', COUNT(*) FROM SurveyTeamMembers;

PRINT '';
PRINT 'Survey data remains:';
SELECT 'Surveys' AS TableName, COUNT(*) AS RecordCount FROM Surveys
UNION ALL
SELECT 'SurveySteps', COUNT(*) FROM SurveySteps;

GO