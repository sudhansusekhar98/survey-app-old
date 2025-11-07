-- =============================================
-- Delete All Assigned Surveys
-- Created: October 24, 2025
-- Description: Comprehensive script to delete all assigned surveys and related data
-- WARNING: This will permanently delete all survey assignment data!
-- =============================================

USE VLAccess;
GO

-- =============================================
-- BACKUP SECTION (Optional - Create backups before deletion)
-- =============================================
PRINT 'Creating backup tables before deletion...';

-- Backup Survey Assignments
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'SurveyAssignments_Backup')
BEGIN
    SELECT * INTO SurveyAssignments_Backup FROM SurveyAssignments;
    PRINT 'Backup table SurveyAssignments_Backup created';
END

-- Backup Survey Team Members
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'SurveyTeamMembers_Backup')
BEGIN
    SELECT * INTO SurveyTeamMembers_Backup FROM SurveyTeamMembers;
    PRINT 'Backup table SurveyTeamMembers_Backup created';
END

-- Backup Survey Data
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Surveys_Backup')
BEGIN
    SELECT * INTO Surveys_Backup FROM Surveys;
    PRINT 'Backup table Surveys_Backup created';
END

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'SurveySteps_Backup')
BEGIN
    SELECT * INTO SurveySteps_Backup FROM SurveySteps;
    PRINT 'Backup table SurveySteps_Backup created';
END

-- =============================================
-- DELETION SECTION
-- =============================================
PRINT '';
PRINT 'Starting deletion of all assigned surveys...';
PRINT '';

BEGIN TRANSACTION DeleteAllAssignedSurveys;

BEGIN TRY
    DECLARE @DeletedAssignments INT = 0;
    DECLARE @DeletedTeamMembers INT = 0;
    DECLARE @DeletedSurveyData INT = 0;
    DECLARE @DeletedSurveySteps INT = 0;
    DECLARE @DeletedSurveys INT = 0;

    -- Get count before deletion for reporting
    SELECT @DeletedAssignments = COUNT(*) FROM SurveyAssignments WHERE IsActive = 'Y';
    SELECT @DeletedTeamMembers = COUNT(*) FROM SurveyTeamMembers WHERE IsActive = 'Y';
    
    PRINT 'Current data counts:';
    PRINT '- Active Survey Assignments: ' + CAST(@DeletedAssignments AS VARCHAR(10));
    PRINT '- Active Team Members: ' + CAST(@DeletedTeamMembers AS VARCHAR(10));
    
    -- =============================================
    -- Step 1: Delete Survey Team Members
    -- =============================================
    PRINT '';
    PRINT 'Step 1: Deleting Survey Team Members...';
    
    DELETE FROM SurveyTeamMembers;
    SET @DeletedTeamMembers = @@ROWCOUNT;
    PRINT 'Deleted ' + CAST(@DeletedTeamMembers AS VARCHAR(10)) + ' team member records';

    -- =============================================
    -- Step 2: Delete Survey Assignments
    -- =============================================
    PRINT '';
    PRINT 'Step 2: Deleting Survey Assignments...';
    
    DELETE FROM SurveyAssignments;
    SET @DeletedAssignments = @@ROWCOUNT;
    PRINT 'Deleted ' + CAST(@DeletedAssignments AS VARCHAR(10)) + ' assignment records';

    -- =============================================
    -- Step 3: Delete Survey Form Data (Optional)
    -- Uncomment the following sections if you want to delete all survey data
    -- =============================================
    
    -- Delete Implementation Type Data
    PRINT '';
    PRINT 'Step 3: Deleting Survey Form Data...';
    
    IF EXISTS (SELECT * FROM sys.tables WHERE name = 'SurveyData_ImplementationType')
    BEGIN
        DELETE FROM SurveyData_ImplementationType;
        PRINT 'Deleted all Implementation Type data';
    END

    -- Delete General Info Data
    IF EXISTS (SELECT * FROM sys.tables WHERE name = 'SurveyData_GeneralInfo')
    BEGIN
        DELETE FROM SurveyData_GeneralInfo;
        PRINT 'Deleted all General Info data';
    END

    -- =============================================
    -- Step 4: Delete Survey Steps
    -- =============================================
    PRINT '';
    PRINT 'Step 4: Deleting Survey Steps...';
    
    DELETE FROM SurveySteps;
    SET @DeletedSurveySteps = @@ROWCOUNT;
    PRINT 'Deleted ' + CAST(@DeletedSurveySteps AS VARCHAR(10)) + ' survey step records';

    -- =============================================
    -- Step 5: Delete All Surveys (Optional)
    -- Uncomment this section if you want to delete all surveys completely
    -- =============================================
    
    PRINT '';
    PRINT 'Step 5: Deleting All Surveys...';
    
    DELETE FROM Surveys;
    SET @DeletedSurveys = @@ROWCOUNT;
    PRINT 'Deleted ' + CAST(@DeletedSurveys AS VARCHAR(10)) + ' survey records';

    -- =============================================
    -- Step 6: Reset Identity Columns (Optional)
    -- =============================================
    PRINT '';
    PRINT 'Step 6: Resetting Identity Columns...';
    
    DBCC CHECKIDENT ('SurveyAssignments', RESEED, 0);
    DBCC CHECKIDENT ('SurveyTeamMembers', RESEED, 0);
    DBCC CHECKIDENT ('Surveys', RESEED, 0);
    DBCC CHECKIDENT ('SurveySteps', RESEED, 0);
    
    IF EXISTS (SELECT * FROM sys.tables WHERE name = 'SurveyData_ImplementationType')
        DBCC CHECKIDENT ('SurveyData_ImplementationType', RESEED, 0);
        
    IF EXISTS (SELECT * FROM sys.tables WHERE name = 'SurveyData_GeneralInfo')
        DBCC CHECKIDENT ('SurveyData_GeneralInfo', RESEED, 0);
    
    PRINT 'Identity columns reset successfully';

    -- Commit the transaction
    COMMIT TRANSACTION DeleteAllAssignedSurveys;
    
    -- =============================================
    -- Final Summary
    -- =============================================
    PRINT '';
    PRINT '=============================================';
    PRINT 'DELETION COMPLETED SUCCESSFULLY!';
    PRINT '=============================================';
    PRINT 'Summary of deleted records:';
    PRINT '- Survey Assignments: ' + CAST(@DeletedAssignments AS VARCHAR(10));
    PRINT '- Team Members: ' + CAST(@DeletedTeamMembers AS VARCHAR(10));
    PRINT '- Survey Steps: ' + CAST(@DeletedSurveySteps AS VARCHAR(10));
    PRINT '- Surveys: ' + CAST(@DeletedSurveys AS VARCHAR(10));
    PRINT '';
    PRINT 'Backup tables created for recovery:';
    PRINT '- SurveyAssignments_Backup';
    PRINT '- SurveyTeamMembers_Backup';
    PRINT '- Surveys_Backup';
    PRINT '- SurveySteps_Backup';
    PRINT '';
    PRINT 'All survey assignment data has been deleted!';
    PRINT '=============================================';

END TRY
BEGIN CATCH
    -- Rollback transaction on error
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION DeleteAllAssignedSurveys;
    
    PRINT '';
    PRINT '=============================================';
    PRINT 'ERROR OCCURRED DURING DELETION!';
    PRINT '=============================================';
    PRINT 'Error Number: ' + CAST(ERROR_NUMBER() AS VARCHAR(10));
    PRINT 'Error Message: ' + ERROR_MESSAGE();
    PRINT 'Error Line: ' + CAST(ERROR_LINE() AS VARCHAR(10));
    PRINT '';
    PRINT 'Transaction has been rolled back.';
    PRINT 'No data was deleted.';
    PRINT '=============================================';
END CATCH

-- =============================================
-- Verification Queries
-- =============================================
PRINT '';
PRINT 'Verification - Current record counts:';
SELECT 'SurveyAssignments' AS TableName, COUNT(*) AS RecordCount FROM SurveyAssignments
UNION ALL
SELECT 'SurveyTeamMembers', COUNT(*) FROM SurveyTeamMembers
UNION ALL
SELECT 'Surveys', COUNT(*) FROM Surveys
UNION ALL
SELECT 'SurveySteps', COUNT(*) FROM SurveySteps;

-- =============================================
-- RECOVERY INSTRUCTIONS
-- =============================================
PRINT '';
PRINT '=============================================';
PRINT 'RECOVERY INSTRUCTIONS (if needed):';
PRINT '=============================================';
PRINT 'To restore data from backups, run:';
PRINT '';
PRINT '-- Restore Survey Assignments:';
PRINT 'INSERT INTO SurveyAssignments SELECT * FROM SurveyAssignments_Backup;';
PRINT '';
PRINT '-- Restore Team Members:';
PRINT 'INSERT INTO SurveyTeamMembers SELECT * FROM SurveyTeamMembers_Backup;';
PRINT '';
PRINT '-- Restore Surveys:';
PRINT 'INSERT INTO Surveys SELECT * FROM Surveys_Backup;';
PRINT '';
PRINT '-- Restore Survey Steps:';
PRINT 'INSERT INTO SurveySteps SELECT * FROM SurveySteps_Backup;';
PRINT '';
PRINT '-- Drop backup tables when no longer needed:';
PRINT 'DROP TABLE SurveyAssignments_Backup;';
PRINT 'DROP TABLE SurveyTeamMembers_Backup;';
PRINT 'DROP TABLE Surveys_Backup;';
PRINT 'DROP TABLE SurveySteps_Backup;';
PRINT '=============================================';

GO