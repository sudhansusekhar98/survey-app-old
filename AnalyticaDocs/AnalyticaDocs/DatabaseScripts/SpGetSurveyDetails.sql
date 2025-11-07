-- ============================================= 
-- Create Stored Procedure: SpGetSurveyDetails
-- Description: Get detailed survey information for viewing
-- ============================================= 

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SpGetSurveyDetails]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[SpGetSurveyDetails]
GO

CREATE PROCEDURE [dbo].[SpGetSurveyDetails]
    @SurveyId INT,
    @UserId NVARCHAR(50),
    @UserRole NVARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @CanViewDetails BIT = 0;
    DECLARE @IsTeamMember BIT = 0;
    DECLARE @AssignmentId INT = NULL;
    
    -- Get assignment ID if exists
    SELECT TOP 1 @AssignmentId = Id 
    FROM SurveyAssignments 
    WHERE SurveyId = @SurveyId AND (IsActive = 'Y' OR IsActive = 1);
    
    -- Check if user can view details
    -- Super admin can view all
    -- Team members can view assigned surveys
    -- Survey creator can view their surveys
    IF @UserRole = '100' -- Super Admin
    BEGIN
        SET @CanViewDetails = 1;
    END
    ELSE
    BEGIN
        -- Check if user is survey creator
        IF EXISTS (SELECT 1 FROM Surveys WHERE Id = @SurveyId AND CreatedBy = @UserId)
        BEGIN
            SET @CanViewDetails = 1;
        END
        
        -- Check if user is team member
        IF @AssignmentId IS NOT NULL AND EXISTS (
            SELECT 1 FROM SurveyTeamMembers 
            WHERE AssignmentId = @AssignmentId AND UserId = @UserId
        )
        BEGIN
            SET @CanViewDetails = 1;
            SET @IsTeamMember = 1;
        END
    END
    
    -- Return survey details (First Result Set)
    SELECT 
        s.Id,
        s.SurveyNumber,
        s.CreatedBy,
        s.CreatedDate,
        s.Status,
        ISNULL(TRY_CAST(s.CompletedSteps AS INT), 0) AS CompletedSteps,
        ISNULL(TRY_CAST(s.TotalSteps AS INT), 0) AS TotalSteps,
        CASE 
            WHEN ISNULL(TRY_CAST(s.TotalSteps AS INT), 0) > 0 
            THEN (ISNULL(TRY_CAST(s.CompletedSteps AS INT), 0) * 100 / ISNULL(TRY_CAST(s.TotalSteps AS INT), 1))
            ELSE 0 
        END AS ProgressPercentage,
        sa.Id AS AssignmentId,
        sa.DueDate,
        sa.Priority,
        sa.AssignedBy,
        sa.AssignedDate,
        sa.Notes,
        @IsTeamMember AS IsTeamMember,
        @CanViewDetails AS CanViewDetails
    FROM Surveys s
    LEFT JOIN SurveyAssignments sa ON s.Id = sa.SurveyId AND (sa.IsActive = 'Y' OR sa.IsActive = 1)
    WHERE s.Id = @SurveyId;
    
    -- Return team members (Second Result Set)
    IF @AssignmentId IS NOT NULL
    BEGIN
        SELECT 
            tm.Id,
            tm.AssignmentId,
            tm.UserId,
            tm.UserName,
            tm.UserRole
        FROM SurveyTeamMembers tm
        WHERE tm.AssignmentId = @AssignmentId;
    END
    ELSE
    BEGIN
        -- Return empty result set
        SELECT 
            0 AS Id,
            0 AS AssignmentId,
            '' AS UserId,
            '' AS UserName,
            '' AS UserRole
        WHERE 1 = 0;
    END
    
    -- Return general information (Third Result Set)
    SELECT 
        gi.DateOfSurvey,
        gi.SurveyTeamName,
        gi.SurveyTeamContact,
        gi.ImplementationAgencyName,
        gi.LocationSiteName,
        gi.CityDistrict,
        gi.ZoneSectorWardNumber,
        gi.ScopeOfWork,
        gi.Latitude,
        gi.Longitude,
        gi.MapMarking
    FROM SurveyData_GeneralInfo gi
    WHERE gi.SurveyId = @SurveyId;
END
GO

PRINT 'Created: SpGetSurveyDetails';