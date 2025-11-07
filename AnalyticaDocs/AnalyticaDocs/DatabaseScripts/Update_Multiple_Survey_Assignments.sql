-- =============================================
-- Update Survey Assignment Logic to Allow Multiple Assignments
-- This script updates the SpCreateSurveyAssignment procedure to allow
-- multiple surveys to be assigned to the same users
-- =============================================

USE [VLAccess]; -- Update with your actual database name
GO

-- Drop and recreate the stored procedure
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'SpCreateSurveyAssignment')
    DROP PROCEDURE SpCreateSurveyAssignment;
GO

CREATE PROCEDURE SpCreateSurveyAssignment
    @SurveyId INT,
    @AssignedBy VARCHAR(50),
    @DueDate DATETIME = NULL,
    @Priority VARCHAR(20) = 'Medium',
    @Notes NVARCHAR(500) = NULL,
    @TeamMembers NVARCHAR(MAX), -- JSON array: [{"UserId":"1","UserName":"John","UserRole":"Admin"}]
    @AssignmentId INT OUTPUT,
    @Success BIT OUTPUT,
    @Message NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Validate survey exists and is pending
        IF NOT EXISTS (SELECT 1 FROM Surveys WHERE Id = @SurveyId AND IsActive = 1)
        BEGIN
            SET @Success = 0;
            SET @Message = 'Survey not found or inactive';
            ROLLBACK TRANSACTION;
            RETURN;
        END
        
        -- Note: Allowing multiple surveys to be assigned to same users
        -- Previous validation has been removed to enable flexible survey assignments
        
        -- Create assignment
        INSERT INTO SurveyAssignments (SurveyId, AssignedBy, DueDate, Priority, Notes, Status, IsActive)
        VALUES (@SurveyId, @AssignedBy, @DueDate, @Priority, @Notes, 'Assigned', 'Y');
        
        SET @AssignmentId = SCOPE_IDENTITY();
        
        -- Parse and insert team members from JSON
        IF @TeamMembers IS NOT NULL AND LEN(@TeamMembers) > 2
        BEGIN
            INSERT INTO SurveyTeamMembers (AssignmentId, UserId, UserName, UserRole, AssignedDate, IsActive)
            SELECT 
                @AssignmentId,
                JSON_VALUE(value, '$.UserId'),
                JSON_VALUE(value, '$.UserName'),
                JSON_VALUE(value, '$.UserRole'),
                GETDATE(),
                'Y'
            FROM OPENJSON(@TeamMembers);
        END
        
        -- Update survey to mark as assigned
        UPDATE Surveys 
        SET LastModifiedDate = GETDATE()
        WHERE Id = @SurveyId;
        
        SET @Success = 1;
        SET @Message = 'Survey assigned successfully to team';
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        
        SET @Success = 0;
        SET @Message = ERROR_MESSAGE();
    END CATCH
END
GO

PRINT 'SpCreateSurveyAssignment procedure updated successfully - Multiple assignments now allowed';
GO

-- Test the procedure (optional)
PRINT 'Procedure updated. You can now assign multiple surveys to the same users.';
GO