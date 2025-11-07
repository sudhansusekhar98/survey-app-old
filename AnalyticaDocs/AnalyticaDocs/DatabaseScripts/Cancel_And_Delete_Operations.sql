-- =============================================
-- Cancel Assignment and Delete Survey Operations
-- Created: October 24, 2025
-- Purpose: Database support for Cancel Assignment and Delete Survey operations
-- =============================================

USE VLAccess;
GO

-- =============================================
-- Stored Procedure: Cancel Assignment
-- =============================================
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'SpCancelAssignment')
    DROP PROCEDURE SpCancelAssignment;
GO

CREATE PROCEDURE SpCancelAssignment
    @AssignmentId INT,
    @CancelReason NVARCHAR(500) = NULL,
    @CancelledBy NVARCHAR(100),
    @Success BIT OUTPUT,
    @Message NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        -- Check if assignment exists and is not already completed
        DECLARE @CurrentStatus NVARCHAR(20), @AssignedBy NVARCHAR(100);
        
        SELECT @CurrentStatus = Status, @AssignedBy = AssignedBy
        FROM SurveyAssignments 
        WHERE Id = @AssignmentId AND IsActive = 'Y';
        
        IF @CurrentStatus IS NULL
        BEGIN
            SET @Success = 0;
            SET @Message = 'Assignment not found or inactive';
            RETURN;
        END
        
        IF @CurrentStatus = 'Completed'
        BEGIN
            SET @Success = 0;
            SET @Message = 'Cannot cancel a completed assignment';
            RETURN;
        END
        
        IF @CurrentStatus = 'Cancelled'
        BEGIN
            SET @Success = 0;
            SET @Message = 'Assignment is already cancelled';
            RETURN;
        END
        
        -- Update assignment status to cancelled
        DECLARE @Notes NVARCHAR(500) = ISNULL(@CancelReason, 'Assignment cancelled');
        
        UPDATE SurveyAssignments
        SET Status = 'Cancelled',
            Notes = @Notes,
            LastModifiedDate = GETDATE()
        WHERE Id = @AssignmentId;
        
        -- Update survey status if needed
        DECLARE @SurveyId INT;
        SELECT @SurveyId = SurveyId FROM SurveyAssignments WHERE Id = @AssignmentId;
        
        UPDATE Surveys
        SET Status = 'Cancelled',
            LastModifiedDate = GETDATE()
        WHERE Id = @SurveyId;
        
        SET @Success = 1;
        SET @Message = 'Assignment cancelled successfully';
        
    END TRY
    BEGIN CATCH
        SET @Success = 0;
        SET @Message = 'Error cancelling assignment: ' + ERROR_MESSAGE();
    END CATCH
END
GO

-- =============================================
-- Stored Procedure: Delete Survey with All Related Data
-- =============================================
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'SpDeleteSurveyComplete')
    DROP PROCEDURE SpDeleteSurveyComplete;
GO

CREATE PROCEDURE SpDeleteSurveyComplete
    @SurveyId INT,
    @DeletedBy NVARCHAR(100),
    @Success BIT OUTPUT,
    @Message NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Check if survey exists
        DECLARE @SurveyNumber NVARCHAR(50), @CreatedBy NVARCHAR(100);
        SELECT @SurveyNumber = SurveyNumber, @CreatedBy = CreatedBy
        FROM Surveys 
        WHERE Id = @SurveyId AND IsActive = 1;
        
        IF @SurveyNumber IS NULL
        BEGIN
            SET @Success = 0;
            SET @Message = 'Survey not found or inactive';
            ROLLBACK TRANSACTION;
            RETURN;
        END
        
        -- Check for active assignments
        DECLARE @ActiveAssignments INT;
        SELECT @ActiveAssignments = COUNT(*)
        FROM SurveyAssignments 
        WHERE SurveyId = @SurveyId 
        AND Status NOT IN ('Cancelled', 'Completed')
        AND IsActive = 'Y';
        
        IF @ActiveAssignments > 0
        BEGIN
            SET @Success = 0;
            SET @Message = 'Cannot delete survey with active assignments. Please cancel all assignments first.';
            ROLLBACK TRANSACTION;
            RETURN;
        END
        
        -- Delete in proper order to maintain referential integrity
        
        -- 1. Delete team members
        DELETE FROM SurveyTeamMembers 
        WHERE AssignmentId IN (SELECT Id FROM SurveyAssignments WHERE SurveyId = @SurveyId);
        
        -- 2. Delete assignment team members (if different table)
        DELETE FROM SurveyAssignmentTeamMembers 
        WHERE AssignmentId IN (SELECT Id FROM SurveyAssignments WHERE SurveyId = @SurveyId);
        
        -- 3. Delete survey steps
        DELETE FROM SurveySteps WHERE SurveyId = @SurveyId;
        
        -- 4. Delete survey data tables
        DELETE FROM SurveyData_ImplementationType WHERE SurveyId = @SurveyId;
        DELETE FROM SurveyData_GeneralInfo WHERE SurveyId = @SurveyId;
        
        -- 5. Delete legacy tables if they exist
        IF OBJECT_ID('SurveyGeneralInfo', 'U') IS NOT NULL
            DELETE FROM SurveyGeneralInfo WHERE SurveyId = @SurveyId;
            
        IF OBJECT_ID('SurveyImplementationType', 'U') IS NOT NULL
            DELETE FROM SurveyImplementationType WHERE SurveyId = @SurveyId;
        
        -- 6. Delete assignments
        DELETE FROM SurveyAssignments WHERE SurveyId = @SurveyId;
        
        -- 7. Finally delete the survey
        DELETE FROM Surveys WHERE Id = @SurveyId;
        
        COMMIT TRANSACTION;
        
        SET @Success = 1;
        SET @Message = 'Survey ' + @SurveyNumber + ' and all related data deleted successfully';
        
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        SET @Success = 0;
        SET @Message = 'Error deleting survey: ' + ERROR_MESSAGE();
    END CATCH
END
GO

-- =============================================
-- Function: Check Survey Deletion Permissions
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE name = 'fn_CanDeleteSurvey' AND type = 'FN')
    DROP FUNCTION fn_CanDeleteSurvey;
GO

CREATE FUNCTION fn_CanDeleteSurvey(
    @SurveyId INT,
    @UserId NVARCHAR(100),
    @UserRole NVARCHAR(20)
)
RETURNS BIT
AS
BEGIN
    DECLARE @CanDelete BIT = 0;
    DECLARE @CreatedBy NVARCHAR(100);
    
    -- Get survey creator
    SELECT @CreatedBy = CreatedBy 
    FROM Surveys 
    WHERE Id = @SurveyId AND IsActive = 1;
    
    -- Super admin can delete any survey
    IF @UserRole = '100'
        SET @CanDelete = 1;
    -- Creator can delete their own survey
    ELSE IF @CreatedBy = @UserId
        SET @CanDelete = 1;
    
    RETURN @CanDelete;
END
GO

-- =============================================
-- Test the Procedures
-- =============================================
PRINT '=============================================';
PRINT 'Testing Cancel Assignment and Delete Survey Procedures';
PRINT '=============================================';

-- Test variables
DECLARE @TestSuccess BIT, @TestMessage NVARCHAR(500);

-- Test SpCancelAssignment (with non-existent assignment)
EXEC SpCancelAssignment 
    @AssignmentId = 99999,
    @CancelReason = 'Test cancellation',
    @CancelledBy = 'TEST_USER',
    @Success = @TestSuccess OUTPUT,
    @Message = @TestMessage OUTPUT;

IF @TestSuccess = 0
    PRINT '✓ SpCancelAssignment validation works: ' + @TestMessage;
ELSE
    PRINT '✗ SpCancelAssignment test failed unexpectedly';

-- Test SpDeleteSurveyComplete (with non-existent survey)
EXEC SpDeleteSurveyComplete
    @SurveyId = 99999,
    @DeletedBy = 'TEST_USER',
    @Success = @TestSuccess OUTPUT,
    @Message = @TestMessage OUTPUT;

IF @TestSuccess = 0
    PRINT '✓ SpDeleteSurveyComplete validation works: ' + @TestMessage;
ELSE
    PRINT '✗ SpDeleteSurveyComplete test failed unexpectedly';

-- Test permission function
DECLARE @CanDelete BIT = dbo.fn_CanDeleteSurvey(1, 'TEST_USER', '100');
IF @CanDelete = 1
    PRINT '✓ fn_CanDeleteSurvey works for super admin';
ELSE
    PRINT '✗ fn_CanDeleteSurvey failed for super admin';

PRINT '=============================================';
PRINT 'Cancel Assignment and Delete Survey Setup Complete!';
PRINT '=============================================';
PRINT 'Available Procedures:';
PRINT '1. SpCancelAssignment - Cancel survey assignment with reason';
PRINT '2. SpDeleteSurveyComplete - Delete survey and all related data';
PRINT '3. fn_CanDeleteSurvey - Check user permissions for survey deletion';
PRINT '';
PRINT 'Features:';
PRINT '✓ Assignment cancellation with reason tracking';
PRINT '✓ Survey deletion with referential integrity';
PRINT '✓ Permission validation';
PRINT '✓ Active assignment prevention for deletion';
PRINT '✓ Comprehensive error handling';
PRINT '=============================================';