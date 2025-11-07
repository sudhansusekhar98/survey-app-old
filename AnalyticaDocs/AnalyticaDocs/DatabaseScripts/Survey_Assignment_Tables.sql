-- =============================================
-- Survey Assignment System for Super Admin
-- Created: October 23, 2025
-- Description: Allows super admin to assign surveys to users/teams
-- =============================================

USE VLAccess;
GO

-- =============================================
-- 1. Survey Assignments Table
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'SurveyAssignments')
BEGIN
    CREATE TABLE SurveyAssignments (
        Id INT PRIMARY KEY IDENTITY(1,1),
        SurveyId INT NOT NULL,
        AssignedBy VARCHAR(50) NOT NULL, -- Super Admin UserId
        AssignedDate DATETIME NOT NULL DEFAULT GETDATE(),
        DueDate DATETIME NULL,
        Priority VARCHAR(20) NULL, -- 'Low', 'Medium', 'High', 'Urgent'
        Notes NVARCHAR(500) NULL,
        Status VARCHAR(20) NOT NULL DEFAULT 'Assigned', -- 'Assigned', 'In Progress', 'Completed', 'Cancelled'
        IsActive CHAR(1) NOT NULL DEFAULT 'Y',
        CONSTRAINT FK_SurveyAssignments_Survey FOREIGN KEY (SurveyId) 
            REFERENCES Surveys(Id) ON DELETE CASCADE
    );

    CREATE INDEX IX_SurveyAssignments_SurveyId ON SurveyAssignments(SurveyId);
    CREATE INDEX IX_SurveyAssignments_AssignedBy ON SurveyAssignments(AssignedBy);
    CREATE INDEX IX_SurveyAssignments_Status ON SurveyAssignments(Status);
    
    PRINT 'Table SurveyAssignments created successfully';
END
ELSE
    PRINT 'Table SurveyAssignments already exists';
GO

-- =============================================
-- 2. Survey Team Members Table (Many-to-Many)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'SurveyTeamMembers')
BEGIN
    CREATE TABLE SurveyTeamMembers (
        Id INT PRIMARY KEY IDENTITY(1,1),
        AssignmentId INT NOT NULL,
        UserId VARCHAR(50) NOT NULL,
        UserName VARCHAR(100) NOT NULL,
        UserRole VARCHAR(50) NOT NULL, -- 'Admin', 'User', 'Surveyor'
        AssignedDate DATETIME NOT NULL DEFAULT GETDATE(),
        IsActive CHAR(1) NOT NULL DEFAULT 'Y',
        CONSTRAINT FK_SurveyTeamMembers_Assignment FOREIGN KEY (AssignmentId) 
            REFERENCES SurveyAssignments(Id) ON DELETE CASCADE,
        CONSTRAINT UQ_SurveyTeamMembers UNIQUE (AssignmentId, UserId)
    );

    CREATE INDEX IX_SurveyTeamMembers_AssignmentId ON SurveyTeamMembers(AssignmentId);
    CREATE INDEX IX_SurveyTeamMembers_UserId ON SurveyTeamMembers(UserId);
    
    PRINT 'Table SurveyTeamMembers created successfully';
END
ELSE
    PRINT 'Table SurveyTeamMembers already exists';
GO

-- =============================================
-- 3. Stored Procedure: Create Survey Assignment with Team
-- =============================================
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

PRINT 'Stored Procedure SpCreateSurveyAssignment created successfully';
GO

-- =============================================
-- 4. Stored Procedure: Get Survey Assignments with Team
-- =============================================
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'SpGetSurveyAssignments')
    DROP PROCEDURE SpGetSurveyAssignments;
GO

CREATE PROCEDURE SpGetSurveyAssignments
    @UserId VARCHAR(50) = NULL,
    @UserRole VARCHAR(50) = NULL,
    @Status VARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Get assignments
    SELECT 
        sa.Id AS AssignmentId,
        sa.SurveyId,
        s.SurveyNumber,
        s.Status AS SurveyStatus,
        s.CreatedBy,
        s.CreatedDate,
        sa.AssignedBy,
        sa.AssignedDate,
        sa.DueDate,
        sa.Priority,
        sa.Notes,
        sa.Status AS AssignmentStatus,
        s.CompletedSteps,
        s.TotalSteps,
        CAST(ROUND((s.CompletedSteps * 100.0 / s.TotalSteps), 0) AS INT) AS ProgressPercentage
    FROM SurveyAssignments sa
    INNER JOIN Surveys s ON sa.SurveyId = s.Id
    WHERE sa.IsActive = 'Y'
        AND (@Status IS NULL OR sa.Status = @Status)
        AND (
            @UserRole = '100' -- Super Admin sees all
            OR @UserId = sa.AssignedBy -- Creator sees their assignments
            OR EXISTS (SELECT 1 FROM SurveyTeamMembers WHERE AssignmentId = sa.Id AND UserId = @UserId AND IsActive = 'Y') -- Team members see their assignments
        )
    ORDER BY sa.AssignedDate DESC;
    
    -- Get team members for each assignment
    SELECT 
        stm.AssignmentId,
        stm.UserId,
        stm.UserName,
        stm.UserRole,
        stm.AssignedDate
    FROM SurveyTeamMembers stm
    WHERE stm.IsActive = 'Y'
    ORDER BY stm.AssignmentId, stm.UserName;
END
GO

PRINT 'Stored Procedure SpGetSurveyAssignments created successfully';
GO

-- =============================================
-- 5. Stored Procedure: Get Available Surveys for Assignment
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
    WHERE s.IsActive = 1 -- Changed from 'Y' to 1 (BIT comparison)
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
            WHERE SurveyId = s.Id AND IsActive = 'Y'
        )
    ORDER BY s.CreatedDate DESC;
END
GO

PRINT 'Stored Procedure SpGetAvailableSurveysForAssignment created successfully';
GO

-- =============================================
-- 6. Stored Procedure: Get Active Users for Team Selection
-- =============================================
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'SpGetActiveUsersForTeam')
    DROP PROCEDURE SpGetActiveUsersForTeam;
GO

CREATE PROCEDURE SpGetActiveUsersForTeam
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        CAST(u.UserId AS VARCHAR(50)) AS UserId,
        u.LoginName AS UserName,
        CAST(u.RoleId AS VARCHAR(50)) AS UserRole,
        ur.RoleName AS RoleDescription
    FROM Users u
    INNER JOIN UserRoles ur ON u.RoleId = ur.RoleId
    WHERE u.ISActive = 'Y'
        AND u.RoleId IN (101, 102, 103) -- Admin, Supervisor, Surveyor can be assigned
    ORDER BY u.LoginName;
END
GO

PRINT 'Stored Procedure SpGetActiveUsersForTeam created successfully';
GO

-- =============================================
-- 7. Stored Procedure: Update Assignment Status
-- =============================================
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'SpUpdateAssignmentStatus')
    DROP PROCEDURE SpUpdateAssignmentStatus;
GO

CREATE PROCEDURE SpUpdateAssignmentStatus
    @AssignmentId INT,
    @Status VARCHAR(20),
    @Notes NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE SurveyAssignments
    SET Status = @Status,
        Notes = ISNULL(@Notes, Notes)
    WHERE Id = @AssignmentId;
    
    SELECT @@ROWCOUNT AS RowsAffected;
END
GO

PRINT 'Stored Procedure SpUpdateAssignmentStatus created successfully';
GO

-- =============================================
-- 8. Stored Procedure: Get Survey List with Status
-- =============================================
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'SpGetSurveyListWithStatus')
    DROP PROCEDURE SpGetSurveyListWithStatus;
GO

CREATE PROCEDURE SpGetSurveyListWithStatus
    @UserId VARCHAR(50),
    @UserRole VARCHAR(50),
    @FilterStatus VARCHAR(20) = NULL -- 'Ongoing', 'Completed', 'Missed', NULL (All)
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        s.Id,
        s.SurveyNumber,
        s.CreatedBy,
        s.CreatedDate,
        s.Status,
        s.CompletedSteps,
        s.TotalSteps,
        CAST(ROUND((s.CompletedSteps * 100.0 / s.TotalSteps), 0) AS INT) AS ProgressPercentage,
        sa.Id AS AssignmentId,
        sa.DueDate,
        sa.Priority,
        sa.AssignedBy,
        sa.AssignedDate,
        -- Determine display status based on assignment and completion
        CASE 
            WHEN s.Status = 'Completed' THEN 'Completed'
            WHEN sa.DueDate IS NOT NULL AND sa.DueDate < GETDATE() AND s.Status != 'Completed' THEN 'Missed'
            WHEN s.CompletedSteps > 0 AND s.Status = 'Pending' THEN 'Ongoing'
            ELSE 'Ongoing'
        END AS DisplayStatus,
        -- Get team member count
        (SELECT COUNT(*) FROM SurveyTeamMembers WHERE AssignmentId = sa.Id AND IsActive = 'Y') AS TeamMemberCount,
        -- Check if current user is team member
        CASE 
            WHEN EXISTS (SELECT 1 FROM SurveyTeamMembers WHERE AssignmentId = sa.Id AND UserId = @UserId AND IsActive = 'Y') 
            THEN 1 
            ELSE 0 
        END AS IsTeamMember
    FROM Surveys s
    LEFT JOIN SurveyAssignments sa ON s.Id = sa.SurveyId AND sa.IsActive = 'Y'
    WHERE s.IsActive = 1 -- Changed from 'Y' to 1 (BIT comparison)
        AND (
            @UserRole = '100' -- Super Admin sees all
            OR s.CreatedBy = @UserId -- Creator sees their surveys
            OR EXISTS (SELECT 1 FROM SurveyTeamMembers WHERE AssignmentId = sa.Id AND UserId = @UserId AND IsActive = 'Y') -- Team members see assigned surveys
        )
        AND (
            @FilterStatus IS NULL 
            OR (@FilterStatus = 'Completed' AND s.Status = 'Completed')
            OR (@FilterStatus = 'Missed' AND sa.DueDate IS NOT NULL AND sa.DueDate < GETDATE() AND s.Status != 'Completed')
            OR (@FilterStatus = 'Ongoing' AND s.CompletedSteps > 0 AND s.Status = 'Pending')
        )
    ORDER BY 
        CASE 
            WHEN @FilterStatus = 'Missed' AND sa.DueDate < GETDATE() AND s.Status != 'Completed' THEN 1
            ELSE 2
        END,
        s.CreatedDate DESC;
END
GO

PRINT 'Stored Procedure SpGetSurveyListWithStatus created successfully';
GO

-- =============================================
-- 9. Stored Procedure: Get Survey Status Counts
-- =============================================
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'SpGetSurveyStatusCounts')
    DROP PROCEDURE SpGetSurveyStatusCounts;
GO

CREATE PROCEDURE SpGetSurveyStatusCounts
    @UserId VARCHAR(50),
    @UserRole VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        COUNT(CASE WHEN s.CompletedSteps > 0 AND s.Status = 'Pending' THEN 1 END) AS OngoingCount,
        COUNT(CASE WHEN s.Status = 'Completed' THEN 1 END) AS CompletedCount,
        COUNT(CASE WHEN sa.DueDate IS NOT NULL AND sa.DueDate < GETDATE() AND s.Status != 'Completed' THEN 1 END) AS MissedCount
    FROM Surveys s
    LEFT JOIN SurveyAssignments sa ON s.Id = sa.SurveyId AND sa.IsActive = 'Y'
    WHERE s.IsActive = 1 -- Changed from 'Y' to 1 (BIT comparison)
        AND (
            @UserRole = '100' -- Super Admin sees all
            OR s.CreatedBy = @UserId -- Creator sees their surveys
            OR EXISTS (SELECT 1 FROM SurveyTeamMembers WHERE AssignmentId = sa.Id AND UserId = @UserId AND IsActive = 'Y')
        );
END
GO

PRINT 'Stored Procedure SpGetSurveyStatusCounts created successfully';
GO

-- =============================================
-- Test Data / Sample Queries
-- =============================================
PRINT '';
PRINT '===========================================';
PRINT 'Survey Assignment System created successfully!';
PRINT '===========================================';
PRINT '';
PRINT 'Available Procedures:';
PRINT '1. SpCreateSurveyAssignment - Assign survey to team';
PRINT '2. SpGetSurveyAssignments - Get assignments for user';
PRINT '3. SpGetAvailableSurveysForAssignment - Get surveys ready to assign';
PRINT '4. SpGetActiveUsersForTeam - Get users for team selection';
PRINT '5. SpUpdateAssignmentStatus - Update assignment status';
PRINT '';
GO
