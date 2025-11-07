-- =============================================
-- Fresh Survey Creation Setup
-- Created: October 24, 2025
-- Purpose: Ensure all required tables and procedures exist for fresh survey creation
-- =============================================

USE VLAccess;
GO

-- =============================================
-- Verify Surveys Table Exists
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Surveys]') AND type in (N'U'))
BEGIN
    PRINT 'ERROR: Surveys table does not exist. Please run Survey_Tracking_Tables.sql first.';
    RETURN;
END
ELSE
    PRINT '✓ Surveys table exists';

-- =============================================
-- Verify SurveyAssignments Table Exists
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SurveyAssignments]') AND type in (N'U'))
BEGIN
    PRINT 'ERROR: SurveyAssignments table does not exist. Please run Survey_Assignment_Tables.sql first.';
    RETURN;
END
ELSE
    PRINT '✓ SurveyAssignments table exists';

-- =============================================
-- Verify SurveyTeamMembers Table Exists
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SurveyTeamMembers]') AND type in (N'U'))
BEGIN
    PRINT 'ERROR: SurveyTeamMembers table does not exist. Please run Survey_Assignment_Tables.sql first.';
    RETURN;
END
ELSE
    PRINT '✓ SurveyTeamMembers table exists';

-- =============================================
-- Verify Required Stored Procedures Exist
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SpCreateOrGetSurvey]') AND type in (N'P'))
BEGIN
    PRINT 'ERROR: SpCreateOrGetSurvey procedure does not exist. Please run Survey_Tracking_Tables.sql first.';
    RETURN;
END
ELSE
    PRINT '✓ SpCreateOrGetSurvey procedure exists';

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SpCreateSurveyAssignment]') AND type in (N'P'))
BEGIN
    PRINT 'ERROR: SpCreateSurveyAssignment procedure does not exist. Please run Survey_Assignment_Tables.sql first.';
    RETURN;
END
ELSE
    PRINT '✓ SpCreateSurveyAssignment procedure exists';

-- =============================================
-- Test Survey Creation Process
-- =============================================
PRINT '=============================================';
PRINT 'Testing Fresh Survey Creation Process';
PRINT '=============================================';

DECLARE @TestSurveyId INT, @TestSurveyNumber NVARCHAR(50);
DECLARE @TestAssignmentId INT, @TestSuccess BIT, @TestMessage NVARCHAR(500);

-- Test 1: Create a new survey
EXEC SpCreateOrGetSurvey 
    @CreatedBy = 'TEST_USER',
    @SurveyId = @TestSurveyId OUTPUT,
    @SurveyNumber = @TestSurveyNumber OUTPUT;

IF @TestSurveyId > 0
    PRINT '✓ Survey creation test passed. Survey ID: ' + CAST(@TestSurveyId AS VARCHAR) + ', Number: ' + @TestSurveyNumber;
ELSE
    PRINT '✗ Survey creation test failed';

-- Test 2: Create an assignment for the survey
EXEC SpCreateSurveyAssignment
    @SurveyId = @TestSurveyId,
    @AssignedBy = 'TEST_ADMIN',
    @DueDate = NULL,
    @Priority = 'Medium',
    @Notes = 'Test assignment for fresh survey creation',
    @TeamMembers = '[{"UserId":"1","UserName":"Test User","UserRole":"Admin"}]',
    @AssignmentId = @TestAssignmentId OUTPUT,
    @Success = @TestSuccess OUTPUT,
    @Message = @TestMessage OUTPUT;

IF @TestSuccess = 1
    PRINT '✓ Assignment creation test passed. Assignment ID: ' + CAST(@TestAssignmentId AS VARCHAR);
ELSE
    PRINT '✗ Assignment creation test failed. Message: ' + @TestMessage;

-- Clean up test data
DELETE FROM SurveyTeamMembers WHERE AssignmentId = @TestAssignmentId;
DELETE FROM SurveyAssignments WHERE Id = @TestAssignmentId;
DELETE FROM Surveys WHERE Id = @TestSurveyId;

PRINT '✓ Test data cleaned up';

-- =============================================
-- Summary
-- =============================================
PRINT '=============================================';
PRINT 'Fresh Survey Creation Setup Complete!';
PRINT '=============================================';
PRINT 'The system is now ready to:';
PRINT '1. Create new surveys automatically during assignment process';
PRINT '2. Generate unique survey numbers (format: SRVYYYYMMnnnn)';
PRINT '3. Link assignments to newly created surveys';
PRINT '4. Track survey progress through the workflow';
PRINT '';
PRINT 'Workflow:';
PRINT '1. User selects Implementation Type → Draft data saved';
PRINT '2. User fills General Info → Draft data updated';
PRINT '3. User assigns Team Members → Draft data finalized';
PRINT '4. User clicks "Activate Assignment" → Fresh survey created → Assignment created';
PRINT '=============================================';