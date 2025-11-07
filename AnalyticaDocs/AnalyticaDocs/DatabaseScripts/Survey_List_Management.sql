-- =============================================
-- Survey List Management System
-- Created: October 23, 2025
-- Description: Stored procedures for survey list with status tracking
-- =============================================

USE VLAccess;
GO

-- =============================================
-- 1. Stored Procedure: Get Survey List with Status
-- =============================================
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'SpGetSurveyListWithStatus')
    DROP PROCEDURE SpGetSurveyListWithStatus;
GO

CREATE PROCEDURE SpGetSurveyListWithStatus
    @UserId VARCHAR(50) = NULL,
    @UserRole VARCHAR(50) = NULL,
    @FilterStatus VARCHAR(20) = NULL  -- 'Ongoing', 'Completed', 'Missed', NULL for all
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Get current date for missed survey calculation
    DECLARE @CurrentDate DATETIME = GETDATE();
    
    SELECT 
        s.Id,
        s.SurveyNumber,
        s.CreatedBy,
        s.CreatedDate,
        s.LastModifiedDate,
        s.CompletedDate,
        s.Status AS SurveyStatus,
        s.CompletedSteps,
        s.TotalSteps,
        CAST(ROUND((s.CompletedSteps * 100.0 / s.TotalSteps), 0) AS INT) AS ProgressPercentage,
        
        -- Assignment details
        sa.Id AS AssignmentId,
        sa.DueDate,
        sa.Priority,
        sa.AssignedBy,
        sa.AssignedDate,
        
        -- Calculate display status
        CASE 
            WHEN s.Status = 'Completed' THEN 'Completed'
            WHEN sa.DueDate IS NOT NULL AND sa.DueDate < @CurrentDate AND s.Status != 'Completed' THEN 'Missed'
            WHEN s.Status = 'Pending' AND s.CompletedSteps > 0 THEN 'Ongoing'
            ELSE 'Ongoing'
        END AS DisplayStatus,
        
        -- Team member count
        (SELECT COUNT(*) FROM SurveyTeamMembers WHERE AssignmentId = sa.Id AND CAST(IsActive AS CHAR(1)) = 'Y') AS TeamMemberCount,
        
        -- Check if user is assigned
        CASE 
            WHEN EXISTS (SELECT 1 FROM SurveyTeamMembers WHERE AssignmentId = sa.Id AND UserId = @UserId AND CAST(IsActive AS CHAR(1)) = 'Y') 
            THEN 1 
            ELSE 0 
        END AS IsUserAssigned
        
    FROM Surveys s
    LEFT JOIN SurveyAssignments sa ON s.Id = sa.SurveyId AND sa.IsActive = 'Y'
    
    WHERE CAST(s.IsActive AS CHAR(1)) = 'Y'
        -- Role-based filtering
        AND (
            @UserRole = '100' -- Super Admin sees all
            OR s.CreatedBy = @UserId -- Creator sees their surveys
            OR EXISTS (SELECT 1 FROM SurveyTeamMembers WHERE AssignmentId = sa.Id AND UserId = @UserId AND CAST(IsActive AS CHAR(1)) = 'Y') -- Team members see assigned
        )
        -- Status filtering
        AND (
            @FilterStatus IS NULL
            OR (
                @FilterStatus = 'Ongoing' AND s.Status = 'Pending' AND s.CompletedSteps > 0
                AND (sa.DueDate IS NULL OR sa.DueDate >= @CurrentDate)
            )
            OR (@FilterStatus = 'Completed' AND s.Status = 'Completed')
            OR (
                @FilterStatus = 'Missed' 
                AND sa.DueDate IS NOT NULL 
                AND sa.DueDate < @CurrentDate 
                AND s.Status != 'Completed'
            )
        )
    
    ORDER BY 
        CASE 
            WHEN s.Status = 'Completed' THEN 3
            WHEN sa.DueDate IS NOT NULL AND sa.DueDate < @CurrentDate THEN 1
            ELSE 2
        END,
        s.CreatedDate DESC;
    
    -- Get team members for each assignment
    SELECT 
        stm.AssignmentId,
        stm.UserId,
        stm.UserName,
        stm.UserRole
    FROM SurveyTeamMembers stm
    INNER JOIN SurveyAssignments sa ON stm.AssignmentId = sa.Id
    WHERE CAST(stm.IsActive AS CHAR(1)) = 'Y'
        AND CAST(sa.IsActive AS CHAR(1)) = 'Y'
    ORDER BY stm.AssignmentId, stm.UserName;
END
GO

PRINT 'Stored Procedure SpGetSurveyListWithStatus created successfully';
GO

-- =============================================
-- 2. Stored Procedure: Get Survey Status Counts
-- =============================================
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'SpGetSurveyStatusCounts')
    DROP PROCEDURE SpGetSurveyStatusCounts;
GO

CREATE PROCEDURE SpGetSurveyStatusCounts
    @UserId VARCHAR(50) = NULL,
    @UserRole VARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @CurrentDate DATETIME = GETDATE();
    
    SELECT 
        COUNT(CASE WHEN s.Status = 'Pending' AND s.CompletedSteps > 0 
                   AND (sa.DueDate IS NULL OR sa.DueDate >= @CurrentDate) 
                   THEN 1 END) AS OngoingCount,
        COUNT(CASE WHEN s.Status = 'Completed' THEN 1 END) AS CompletedCount,
        COUNT(CASE WHEN sa.DueDate IS NOT NULL 
                   AND sa.DueDate < @CurrentDate 
                   AND s.Status != 'Completed' 
                   THEN 1 END) AS MissedCount
    FROM Surveys s
    LEFT JOIN SurveyAssignments sa ON s.Id = sa.SurveyId AND CAST(sa.IsActive AS CHAR(1)) = 'Y'
    WHERE CAST(s.IsActive AS CHAR(1)) = 'Y'
        AND (
            @UserRole = '100'
            OR s.CreatedBy = @UserId
            OR EXISTS (SELECT 1 FROM SurveyTeamMembers WHERE AssignmentId = sa.Id AND UserId = @UserId AND CAST(IsActive AS CHAR(1)) = 'Y')
        );
END
GO

PRINT 'Stored Procedure SpGetSurveyStatusCounts created successfully';
GO

-- =============================================
-- 3. Update the existing SpGetAvailableSurveysForAssignment
-- =============================================
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'SpGetAvailableSurveysForAssignment')
    DROP PROCEDURE SpGetAvailableSurveysForAssignment;
GO

CREATE PROCEDURE SpGetAvailableSurveysForAssignment
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Get surveys that have at least Implementation and General Info completed
    -- but are not yet assigned
    SELECT 
        s.Id,
        s.SurveyNumber,
        s.CreatedBy,
        s.CreatedDate,
        s.Status,
        s.CompletedSteps,
        s.TotalSteps,
        CAST(ROUND((s.CompletedSteps * 100.0 / s.TotalSteps), 0) AS INT) AS ProgressPercentage
    FROM Surveys s
    WHERE CAST(s.IsActive AS CHAR(1)) = 'Y'
        -- Check if Implementation Type (Step 1) and General Info (Step 2) are completed
        AND EXISTS (
            SELECT 1 FROM SurveySteps 
            WHERE SurveyId = s.Id AND StepNumber = 1 AND IsCompleted = 1
        )
        AND EXISTS (
            SELECT 1 FROM SurveySteps 
            WHERE SurveyId = s.Id AND StepNumber = 2 AND IsCompleted = 1
        )
        -- Not already assigned
        AND NOT EXISTS (
            SELECT 1 FROM SurveyAssignments 
            WHERE SurveyId = s.Id AND CAST(IsActive AS CHAR(1)) = 'Y'
        )
    ORDER BY s.CreatedDate DESC;
END
GO

PRINT 'Stored Procedure SpGetAvailableSurveysForAssignment updated successfully';
GO

-- =============================================
-- Test the stored procedures
-- =============================================
PRINT '';
PRINT '===========================================';
PRINT 'Survey List Management System created successfully!';
PRINT '===========================================';
PRINT '';
PRINT 'Available Procedures:';
PRINT '1. SpGetSurveyListWithStatus - Get filtered survey list with status';
PRINT '2. SpGetSurveyStatusCounts - Get count of surveys by status';
PRINT '3. SpGetAvailableSurveysForAssignment - Get surveys ready for assignment';
PRINT '';
PRINT 'Execute this script in SQL Server Management Studio';
PRINT 'Database: VLAccess';
PRINT '';
GO

-- Test query (optional - comment out in production)
-- EXEC SpGetSurveyStatusCounts @UserId = '1', @UserRole = '100';
-- EXEC SpGetSurveyListWithStatus @UserId = '1', @UserRole = '100', @FilterStatus = NULL;
