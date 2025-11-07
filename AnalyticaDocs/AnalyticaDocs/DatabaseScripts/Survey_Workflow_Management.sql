
-- Stored Procedure to create a new survey record
CREATE OR ALTER PROCEDURE Sp_CreateNewSurvey
    @CreatedBy NVARCHAR(100),
    @SurveyId INT OUTPUT,
    @SurveyNumber NVARCHAR(50) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    -- Generate a unique survey number
    DECLARE @Today NVARCHAR(8) = FORMAT(GETDATE(), 'yyyyMMdd');
    DECLARE @MaxId INT;

    SELECT @MaxId = ISNULL(MAX(Id), 0) + 1 FROM Surveys;
    SET @SurveyNumber = 'SRV' + @Today + CAST(@MaxId AS NVARCHAR(10));

    -- Insert the new survey record
    INSERT INTO Surveys (SurveyNumber, CreatedBy, Status, TotalSteps, CompletedSteps)
    VALUES (@SurveyNumber, @CreatedBy, 'Pending', 14, 0);

    -- Get the new SurveyId
    SET @SurveyId = SCOPE_IDENTITY();
END
GO

-- Stored Procedure to mark a survey as complete
CREATE OR ALTER PROCEDURE Sp_CompleteSurvey
    @SurveyId INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Update the survey status to Completed
    UPDATE Surveys
    SET 
        Status = 'Completed',
        CompletedDate = GETDATE(),
        CompletedSteps = TotalSteps -- Mark all steps as complete
    WHERE Id = @SurveyId;
END
GO

