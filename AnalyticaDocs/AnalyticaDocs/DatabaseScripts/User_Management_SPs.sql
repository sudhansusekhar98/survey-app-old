-- =============================================
-- User Management Stored Procedures
-- Created: October 23, 2025
-- Description: Complete CRUD operations and permissions for User Management
-- =============================================

USE VLAccess;
GO

-- =============================================
-- 1. Stored Procedure: Create New User
-- =============================================
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'SpCreateUser')
    DROP PROCEDURE SpCreateUser;
GO

CREATE PROCEDURE SpCreateUser
    @LoginId VARCHAR(50),
    @LoginName VARCHAR(100),
    @LoginPassword VARCHAR(255),
    @RoleId INT,
    @RegionId INT = NULL,
    @MobileNo VARCHAR(15) = NULL,
    @EmailID VARCHAR(100) = NULL,
    @CreatedBy INT,
    @UserId INT OUTPUT,
    @Success BIT OUTPUT,
    @Message VARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Validate creator has permission
        IF NOT EXISTS (
            SELECT 1 FROM Users u
            INNER JOIN UserRoles ur ON u.RoleId = ur.RoleId
            WHERE u.UserId = @CreatedBy 
            AND ur.CanCreateUsers = 1
            AND u.ISActive = 'Y'
        )
        BEGIN
            SET @Success = 0;
            SET @Message = 'You do not have permission to create users';
            ROLLBACK TRANSACTION;
            RETURN;
        END
        
        -- Check for duplicate LoginId
        IF EXISTS (SELECT 1 FROM Users WHERE LoginId = @LoginId)
        BEGIN
            SET @Success = 0;
            SET @Message = 'Login ID already exists';
            ROLLBACK TRANSACTION;
            RETURN;
        END
        
        -- Validate role exists
        IF NOT EXISTS (SELECT 1 FROM UserRoles WHERE RoleId = @RoleId AND IsActive = 'Y')
        BEGIN
            SET @Success = 0;
            SET @Message = 'Invalid role specified';
            ROLLBACK TRANSACTION;
            RETURN;
        END
        
        -- Super Admin (RoleId 100) should have NULL region
        IF @RoleId = 100
            SET @RegionId = NULL;
        
        -- Other roles must have a region
        IF @RoleId != 100 AND @RegionId IS NULL
        BEGIN
            SET @Success = 0;
            SET @Message = 'Region is required for this role';
            ROLLBACK TRANSACTION;
            RETURN;
        END
        
        -- Insert user
        INSERT INTO Users (LoginId, LoginName, LoginPassword, RoleId, RegionId, MobileNo, EmailID, ISActive, CreatedBy)
        VALUES (@LoginId, @LoginName, @LoginPassword, @RoleId, @RegionId, @MobileNo, @EmailID, 'Y', @CreatedBy);
        
        SET @UserId = SCOPE_IDENTITY();
        SET @Success = 1;
        SET @Message = 'User created successfully';
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        SET @Success = 0;
        SET @Message = ERROR_MESSAGE();
    END CATCH
END
GO

PRINT 'Stored Procedure SpCreateUser created successfully';
GO

-- =============================================
-- 2. Stored Procedure: Update User
-- =============================================
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'SpUpdateUser')
    DROP PROCEDURE SpUpdateUser;
GO

CREATE PROCEDURE SpUpdateUser
    @UserId INT,
    @LoginName VARCHAR(100) = NULL,
    @RoleId INT = NULL,
    @RegionId INT = NULL,
    @MobileNo VARCHAR(15) = NULL,
    @EmailID VARCHAR(100) = NULL,
    @ISActive CHAR(1) = NULL,
    @ModifiedBy INT,
    @Success BIT OUTPUT,
    @Message VARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Validate modifier has permission
        IF NOT EXISTS (
            SELECT 1 FROM Users u
            INNER JOIN UserRoles ur ON u.RoleId = ur.RoleId
            WHERE u.UserId = @ModifiedBy 
            AND ur.CanCreateUsers = 1 -- Same permission as create
            AND u.ISActive = 'Y'
        )
        BEGIN
            SET @Success = 0;
            SET @Message = 'You do not have permission to update users';
            ROLLBACK TRANSACTION;
            RETURN;
        END
        
        -- Check user exists
        IF NOT EXISTS (SELECT 1 FROM Users WHERE UserId = @UserId)
        BEGIN
            SET @Success = 0;
            SET @Message = 'User not found';
            ROLLBACK TRANSACTION;
            RETURN;
        END
        
        -- Update user (only update fields that are provided)
        UPDATE Users
        SET 
            LoginName = COALESCE(@LoginName, LoginName),
            RoleId = COALESCE(@RoleId, RoleId),
            RegionId = CASE 
                WHEN @RoleId = 100 THEN NULL 
                WHEN @RegionId IS NOT NULL THEN @RegionId 
                ELSE RegionId 
            END,
            MobileNo = COALESCE(@MobileNo, MobileNo),
            EmailID = COALESCE(@EmailID, EmailID),
            ISActive = COALESCE(@ISActive, ISActive),
            ModifiedBy = @ModifiedBy,
            ModifiedDate = GETDATE()
        WHERE UserId = @UserId;
        
        SET @Success = 1;
        SET @Message = 'User updated successfully';
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        SET @Success = 0;
        SET @Message = ERROR_MESSAGE();
    END CATCH
END
GO

PRINT 'Stored Procedure SpUpdateUser created successfully';
GO

-- =============================================
-- 3. Stored Procedure: Authenticate User
-- =============================================
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'SpAuthenticateUser')
    DROP PROCEDURE SpAuthenticateUser;
GO

CREATE PROCEDURE SpAuthenticateUser
    @LoginId VARCHAR(50),
    @LoginPassword VARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Update last login date
    UPDATE Users 
    SET LastLoginDate = GETDATE()
    WHERE LoginId = @LoginId 
    AND LoginPassword = @LoginPassword 
    AND ISActive = 'Y';
    
    -- Return user details with role and region
    SELECT 
        u.UserId,
        u.LoginId,
        u.LoginName,
        u.RoleId,
        ur.RoleName,
        ur.RoleCode,
        u.RegionId,
        r.RegionName,
        r.RegionCode,
        u.MobileNo,
        u.EmailID,
        u.ISActive,
        -- Role Permissions
        ur.CanManageAllRegions,
        ur.CanManageOwnRegion,
        ur.CanCreateUsers,
        ur.CanManageDevices,
        ur.CanManageModules,
        ur.CanApproveSurveys,
        ur.CanRequestSurveys,
        ur.CanViewAllSurveys,
        ur.CanViewRegionalSurveys,
        ur.CanGenerateReports,
        ur.ReportScope
    FROM Users u
    INNER JOIN UserRoles ur ON u.RoleId = ur.RoleId
    LEFT JOIN Regions r ON u.RegionId = r.Id
    WHERE u.LoginId = @LoginId 
    AND u.LoginPassword = @LoginPassword 
    AND u.ISActive = 'Y'
    AND ur.IsActive = 'Y';
END
GO

PRINT 'Stored Procedure SpAuthenticateUser created successfully';
GO

-- =============================================
-- 4. Stored Procedure: Get All Active Regions
-- =============================================
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'SpGetActiveRegions')
    DROP PROCEDURE SpGetActiveRegions;
GO

CREATE PROCEDURE SpGetActiveRegions
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        Id,
        RegionName,
        RegionCode,
        Description,
        IsActive,
        CreatedDate
    FROM Regions
    WHERE IsActive = 'Y'
    ORDER BY RegionName;
END
GO

PRINT 'Stored Procedure SpGetActiveRegions created successfully';
GO

-- =============================================
-- 5. Stored Procedure: Get All Active User Roles
-- =============================================
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'SpGetActiveUserRoles')
    DROP PROCEDURE SpGetActiveUserRoles;
GO

CREATE PROCEDURE SpGetActiveUserRoles
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        RoleId,
        RoleName,
        RoleCode,
        Description,
        CanManageAllRegions,
        CanManageOwnRegion,
        CanCreateUsers,
        CanManageDevices,
        CanManageModules,
        CanApproveSurveys,
        CanRequestSurveys,
        CanViewAllSurveys,
        CanViewRegionalSurveys,
        CanGenerateReports,
        ReportScope
    FROM UserRoles
    WHERE IsActive = 'Y'
    ORDER BY RoleId;
END
GO

PRINT 'Stored Procedure SpGetActiveUserRoles created successfully';
GO

-- =============================================
-- 6. Stored Procedure: Get Pending Survey Requests for Admin
-- =============================================
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'SpGetPendingSurveyRequests')
    DROP PROCEDURE SpGetPendingSurveyRequests;
GO

CREATE PROCEDURE SpGetPendingSurveyRequests
    @AdminUserId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @AdminRegionId INT;
    DECLARE @IsSuperAdmin BIT;
    
    -- Get admin's region and check if Super Admin
    SELECT 
        @AdminRegionId = u.RegionId,
        @IsSuperAdmin = ur.CanManageAllRegions
    FROM Users u
    INNER JOIN UserRoles ur ON u.RoleId = ur.RoleId
    WHERE u.UserId = @AdminUserId;
    
    -- Return requests based on admin's scope
    SELECT 
        sr.Id AS RequestId,
        sr.RequestedDate,
        sr.SurveyPurpose,
        sr.EstimatedDuration,
        sr.RequestStatus,
        u.UserId AS RequestedByUserId,
        u.LoginName AS RequestedByUserName,
        ur.RoleName AS RequestedByRole,
        r.RegionName,
        r.RegionCode
    FROM SurveyRequests sr
    INNER JOIN Users u ON sr.RequestedBy = u.UserId
    INNER JOIN UserRoles ur ON u.RoleId = ur.RoleId
    INNER JOIN Regions r ON sr.RegionId = r.Id
    WHERE sr.RequestStatus = 'Pending'
    AND sr.IsActive = 'Y'
    AND (
        @IsSuperAdmin = 1  -- Super Admin sees all
        OR sr.RegionId = @AdminRegionId  -- Regional Admin sees own region
    )
    ORDER BY sr.RequestedDate ASC;
END
GO

PRINT 'Stored Procedure SpGetPendingSurveyRequests created successfully';
GO

-- =============================================
-- 7. Stored Procedure: Get User by ID with Full Details
-- =============================================
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'SpGetUserById')
    DROP PROCEDURE SpGetUserById;
GO

CREATE PROCEDURE SpGetUserById
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        u.UserId,
        u.LoginId,
        u.LoginName,
        u.RoleId,
        ur.RoleName,
        ur.RoleCode,
        u.RegionId,
        r.RegionName,
        r.RegionCode,
        u.MobileNo,
        u.EmailID,
        u.ISActive,
        u.CreatedDate,
        u.LastLoginDate,
        creator.LoginName AS CreatedByName,
        modifier.LoginName AS ModifiedByName,
        u.ModifiedDate
    FROM Users u
    INNER JOIN UserRoles ur ON u.RoleId = ur.RoleId
    LEFT JOIN Regions r ON u.RegionId = r.Id
    LEFT JOIN Users creator ON u.CreatedBy = creator.UserId
    LEFT JOIN Users modifier ON u.ModifiedBy = modifier.UserId
    WHERE u.UserId = @UserId;
END
GO

PRINT 'Stored Procedure SpGetUserById created successfully';
GO

-- =============================================
-- 8. Stored Procedure: Check User Permission
-- =============================================
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'SpCheckUserPermission')
    DROP PROCEDURE SpCheckUserPermission;
GO

CREATE PROCEDURE SpCheckUserPermission
    @UserId INT,
    @PermissionType VARCHAR(50), -- 'ManageAllRegions', 'CreateUsers', 'ApproveSurveys', etc.
    @HasPermission BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    SET @HasPermission = 0;
    
    SELECT @HasPermission = 
        CASE @PermissionType
            WHEN 'ManageAllRegions' THEN ur.CanManageAllRegions
            WHEN 'ManageOwnRegion' THEN ur.CanManageOwnRegion
            WHEN 'CreateUsers' THEN ur.CanCreateUsers
            WHEN 'ManageDevices' THEN ur.CanManageDevices
            WHEN 'ManageModules' THEN ur.CanManageModules
            WHEN 'ApproveSurveys' THEN ur.CanApproveSurveys
            WHEN 'RequestSurveys' THEN ur.CanRequestSurveys
            WHEN 'ViewAllSurveys' THEN ur.CanViewAllSurveys
            WHEN 'ViewRegionalSurveys' THEN ur.CanViewRegionalSurveys
            WHEN 'GenerateReports' THEN ur.CanGenerateReports
            ELSE 0
        END
    FROM Users u
    INNER JOIN UserRoles ur ON u.RoleId = ur.RoleId
    WHERE u.UserId = @UserId 
    AND u.ISActive = 'Y'
    AND ur.IsActive = 'Y';
END
GO

PRINT 'Stored Procedure SpCheckUserPermission created successfully';
GO

-- =============================================
-- Success Message
-- =============================================
PRINT '';
PRINT '===========================================';
PRINT 'User Management Stored Procedures created successfully!';
PRINT '===========================================';
PRINT '';
PRINT 'Stored Procedures Created:';
PRINT '1. SpCreateUser - Create new users with permission validation';
PRINT '2. SpUpdateUser - Update user details';
PRINT '3. SpAuthenticateUser - Login with role and permission details';
PRINT '4. SpGetActiveRegions - Get all active regions';
PRINT '5. SpGetActiveUserRoles - Get all active roles';
PRINT '6. SpGetPendingSurveyRequests - Get pending requests for Admin';
PRINT '7. SpGetUserById - Get user details by ID';
PRINT '8. SpCheckUserPermission - Check specific permission for user';
PRINT '';
GO
