
CREATE OR ALTER PROCEDURE Sp_GetSurveyReportData
    @SurveyId INT
AS
BEGIN
    SET NOCOUNT ON;

    -- 1. Get General Information
    SELECT 
        s.SurveyNumber,
        s.Status,
        s.CreatedDate,
        s.CompletedDate,
        u.LoginName AS CreatedBy,
        gi.ProjectName,
        gi.ClientContactName,
        gi.ClientContactNumber,
        gi.ClientEmail,
        gi.ProjectReferenceNumber,
        gi.DateOfSurvey,
        gi.SurveyTeamName,
        gi.SurveyTeamContact,
        gi.ImplementationAgencyName,
        gi.LocationSiteName,
        gi.CityDistrict,
        gi.ZoneSectorWardNumber,
        gi.Latitude,
        gi.Longitude,
        gi.ScopeOfWork,
        gi.MapMarking
    FROM Surveys s
    LEFT JOIN SurveyData_GeneralInfo gi ON s.Id = gi.SurveyId
    LEFT JOIN Users u ON s.CreatedBy = u.UserId
    WHERE s.Id = @SurveyId;

    -- 2. Get Implementation Type
    SELECT 
        d.DeviceName AS ImplementationType
    FROM SurveyData_ImplementationType it
    LEFT JOIN Devices d ON it.ImplementationTypeDeviceId = d.Id
    WHERE it.SurveyId = @SurveyId;

    -- 3. Get Sublocations
    SELECT 
        SublocationName,
        Latitude AS SublocationLatitude,
        Longitude AS SublocationLongitude
    FROM SurveyData_Sublocations
    WHERE SurveyId = @SurveyId;

    -- 4. Get Device Details (this will be a union of all device tables)
    -- This is a placeholder and will need to be expanded with all device types
    SELECT 
        ss.SublocationName,
        'Camera' AS DeviceType,
        c.CameraType,
        c.LensType,
        c.Resolution
    FROM SurveyData_Cameras c
    JOIN SurveyData_Sublocations ss ON c.SublocationId = ss.Id
    WHERE ss.SurveyId = @SurveyId

    UNION ALL

    SELECT 
        ss.SublocationName,
        'Network Switch' AS DeviceType,
        ns.SwitchModel,
        ns.NumberOfPorts,
        ns.ManagedOrUnmanaged
    FROM SurveyData_NetworkSwitches ns
    JOIN SurveyData_Sublocations ss ON ns.SublocationId = ss.Id
    WHERE ss.SurveyId = @SurveyId;

    -- Add other device types here...

END
GO

