-- Debug script to check survey 37 and manage it for testing
-- Run this to see the current state of survey 37

PRINT 'Checking Survey 37 status...';

-- Check if survey 37 exists
IF EXISTS (SELECT 1 FROM Surveys WHERE Id = 37)
BEGIN
    SELECT 
        Id,
        SurveyNumber,
        CreatedBy,
        CreatedDate,
        Status,
        CompletedSteps,
        TotalSteps,
        WorkflowStage,
        IsActive
    FROM Surveys 
    WHERE Id = 37;
    
    PRINT 'Survey 37 found - details shown above';
END
ELSE
BEGIN
    PRINT 'Survey 37 does not exist';
END

-- To complete survey 37 and allow new surveys to be created, run this:
-- UPDATE Surveys SET Status = 'Completed', CompletedSteps = TotalSteps WHERE Id = 37;

-- To see all pending surveys:
-- SELECT Id, SurveyNumber, CreatedBy, Status, CreatedDate FROM Surveys WHERE Status = 'Pending' ORDER BY CreatedDate DESC;

-- To see what surveys the stored procedure would return:
-- EXEC SpGetDashboardStats @UserId = 'your_user_id', @UserRole = '101';