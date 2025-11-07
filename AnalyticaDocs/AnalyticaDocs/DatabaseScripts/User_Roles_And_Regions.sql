-- =============================================
-- User Roles and Regions Management System
-- Created: October 23, 2025
-- Description: Complete user role hierarchy with regional management
-- =============================================

USE VLAccess;
GO

-- =============================================
-- 1. Regions Table
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Regions')
BEGIN
    CREATE TABLE Regions (
        Id INT PRIMARY KEY IDENTITY(1,1),
        RegionName VARCHAR(50) NOT NULL UNIQUE,
        RegionCode VARCHAR(10) NOT NULL UNIQUE,
        Description VARCHAR(500) NULL,
        IsActive CHAR(1) NOT NULL DEFAULT 'Y',
        CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
        CreatedBy VARCHAR(50) NOT NULL,
        ModifiedDate DATETIME NULL,
        ModifiedBy VARCHAR(50) NULL,
        CONSTRAINT CHK_Region_IsActive CHECK (IsActive IN ('Y', 'N'))
    );

    CREATE INDEX IX_Regions_RegionCode ON Regions(RegionCode);
    CREATE INDEX IX_Regions_IsActive ON Regions(IsActive);
    
    PRINT 'Table Regions created successfully';
END
ELSE
    PRINT 'Table Regions already exists';
GO

-- =============================================
-- 2. User Roles Table (Updated Structure)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'UserRoles')
BEGIN
    CREATE TABLE UserRoles (
        RoleId INT PRIMARY KEY,
        RoleName VARCHAR(50) NOT NULL UNIQUE,
        RoleCode VARCHAR(20) NOT NULL UNIQUE,
        Description VARCHAR(500) NULL,
        CanManageAllRegions BIT NOT NULL DEFAULT 0,
        CanManageOwnRegion BIT NOT NULL DEFAULT 0,
        CanCreateUsers BIT NOT NULL DEFAULT 0,
        CanManageDevices BIT NOT NULL DEFAULT 0,
        CanManageModules BIT NOT NULL DEFAULT 0,
        CanApproveSurveys BIT NOT NULL DEFAULT 0,
        CanRequestSurveys BIT NOT NULL DEFAULT 0,
        CanViewAllSurveys BIT NOT NULL DEFAULT 0,
        CanViewRegionalSurveys BIT NOT NULL DEFAULT 0,
        CanGenerateReports BIT NOT NULL DEFAULT 0,
        ReportScope VARCHAR(50) NULL, -- 'All', 'Regional', 'Own'
        IsActive CHAR(1) NOT NULL DEFAULT 'Y',
        CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
        CreatedBy VARCHAR(50) NOT NULL DEFAULT 'System',
        CONSTRAINT CHK_UserRoles_IsActive CHECK (IsActive IN ('Y', 'N'))
    );
    
    PRINT 'Table UserRoles created successfully';
END
ELSE
    PRINT 'Table UserRoles already exists';
GO

-- =============================================
-- 3. Enhanced Users Table
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Users')
BEGIN
    CREATE TABLE Users (
        UserId INT PRIMARY KEY IDENTITY(1,1),
        LoginId VARCHAR(50) NOT NULL UNIQUE,
        LoginName VARCHAR(100) NOT NULL,
        LoginPassword VARCHAR(255) NOT NULL, -- Should be hashed
        RoleId INT NOT NULL,
        RegionId INT NULL, -- NULL for Super Admin (manages all regions)
        MobileNo VARCHAR(15) NULL,
        EmailID VARCHAR(100) NULL,
        ISActive CHAR(1) NOT NULL DEFAULT 'Y',
        CreatedBy INT NULL,
        CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
        ModifiedDate DATETIME NULL,
        ModifiedBy INT NULL,
        LastLoginDate DATETIME NULL,
        CONSTRAINT FK_Users_Role FOREIGN KEY (RoleId) REFERENCES UserRoles(RoleId),
        CONSTRAINT FK_Users_Region FOREIGN KEY (RegionId) REFERENCES Regions(Id),
        CONSTRAINT FK_Users_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES Users(UserId),
        CONSTRAINT FK_Users_ModifiedBy FOREIGN KEY (ModifiedBy) REFERENCES Users(UserId),
        CONSTRAINT CHK_Users_IsActive CHECK (ISActive IN ('Y', 'N'))
    );

    CREATE INDEX IX_Users_LoginId ON Users(LoginId);
    CREATE INDEX IX_Users_RoleId ON Users(RoleId);
    CREATE INDEX IX_Users_RegionId ON Users(RegionId);
    CREATE INDEX IX_Users_ISActive ON Users(ISActive);
    
    PRINT 'Table Users created successfully';
END
ELSE
    PRINT 'Table Users already exists';
GO

-- =============================================
-- 4. Survey Requests Table (for Supervisor/Surveyor approval workflow)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'SurveyRequests')
BEGIN
    CREATE TABLE SurveyRequests (
        Id INT PRIMARY KEY IDENTITY(1,1),
        RequestedBy INT NOT NULL,
        RequestedDate DATETIME NOT NULL DEFAULT GETDATE(),
        RegionId INT NOT NULL,
        SurveyPurpose VARCHAR(500) NULL,
        EstimatedDuration VARCHAR(50) NULL,
        RequestStatus VARCHAR(20) NOT NULL DEFAULT 'Pending', -- 'Pending', 'Approved', 'Rejected'
        ApprovedBy INT NULL,
        ApprovedDate DATETIME NULL,
        RejectionReason VARCHAR(500) NULL,
        SurveyId INT NULL, -- Populated when survey is created after approval
        IsActive CHAR(1) NOT NULL DEFAULT 'Y',
        CONSTRAINT FK_SurveyRequests_RequestedBy FOREIGN KEY (RequestedBy) REFERENCES Users(UserId),
        CONSTRAINT FK_SurveyRequests_Region FOREIGN KEY (RegionId) REFERENCES Regions(Id),
        CONSTRAINT FK_SurveyRequests_ApprovedBy FOREIGN KEY (ApprovedBy) REFERENCES Users(UserId),
        CONSTRAINT CHK_SurveyRequests_Status CHECK (RequestStatus IN ('Pending', 'Approved', 'Rejected')),
        CONSTRAINT CHK_SurveyRequests_IsActive CHECK (IsActive IN ('Y', 'N'))
    );

    CREATE INDEX IX_SurveyRequests_RequestedBy ON SurveyRequests(RequestedBy);
    CREATE INDEX IX_SurveyRequests_Status ON SurveyRequests(RequestStatus);
    CREATE INDEX IX_SurveyRequests_RegionId ON SurveyRequests(RegionId);
    
    PRINT 'Table SurveyRequests created successfully';
END
ELSE
    PRINT 'Table SurveyRequests already exists';
GO

-- =============================================
-- 5. Insert Default Regions
-- =============================================
IF NOT EXISTS (SELECT 1 FROM Regions WHERE RegionCode IN ('EAST', 'WEST', 'NORTH', 'SOUTH'))
BEGIN
    INSERT INTO Regions (RegionName, RegionCode, Description, IsActive, CreatedBy)
    VALUES 
        ('East Region', 'EAST', 'Eastern region coverage', 'Y', 'System'),
        ('West Region', 'WEST', 'Western region coverage', 'Y', 'System'),
        ('North Region', 'NORTH', 'Northern region coverage', 'Y', 'System'),
        ('South Region', 'SOUTH', 'Southern region coverage', 'Y', 'System');
    
    PRINT 'Default regions inserted successfully';
END
ELSE
    PRINT 'Default regions already exist';
GO

-- =============================================
-- 6. Insert/Update User Roles
-- =============================================
-- Super Admin (RoleId = 100)
IF NOT EXISTS (SELECT 1 FROM UserRoles WHERE RoleId = 100)
BEGIN
    INSERT INTO UserRoles (RoleId, RoleName, RoleCode, Description, 
                           CanManageAllRegions, CanManageOwnRegion, CanCreateUsers, 
                           CanManageDevices, CanManageModules, CanApproveSurveys, 
                           CanRequestSurveys, CanViewAllSurveys, CanViewRegionalSurveys, 
                           CanGenerateReports, ReportScope, IsActive, CreatedBy)
    VALUES (100, 'Super Admin', 'SUPER_ADMIN', 
            'Full system access across all regions. Can manage all data, users, devices, and modules.',
            1, 1, 1, 1, 1, 1, 0, 1, 1, 1, 'All', 'Y', 'System');
    PRINT 'Super Admin role created';
END
ELSE
    PRINT 'Super Admin role already exists';
GO

-- Admin (RoleId = 101)
IF NOT EXISTS (SELECT 1 FROM UserRoles WHERE RoleId = 101)
BEGIN
    INSERT INTO UserRoles (RoleId, RoleName, RoleCode, Description, 
                           CanManageAllRegions, CanManageOwnRegion, CanCreateUsers, 
                           CanManageDevices, CanManageModules, CanApproveSurveys, 
                           CanRequestSurveys, CanViewAllSurveys, CanViewRegionalSurveys, 
                           CanGenerateReports, ReportScope, IsActive, CreatedBy)
    VALUES (101, 'Admin', 'ADMIN', 
            'Regional administrator. Manages surveys, creates users, approves requests in assigned region.',
            0, 1, 1, 1, 1, 1, 0, 0, 1, 1, 'Regional', 'Y', 'System');
    PRINT 'Admin role created';
END
ELSE
    PRINT 'Admin role already exists';
GO

-- Supervisor (RoleId = 102)
IF NOT EXISTS (SELECT 1 FROM UserRoles WHERE RoleId = 102)
BEGIN
    INSERT INTO UserRoles (RoleId, RoleName, RoleCode, Description, 
                           CanManageAllRegions, CanManageOwnRegion, CanCreateUsers, 
                           CanManageDevices, CanManageModules, CanApproveSurveys, 
                           CanRequestSurveys, CanViewAllSurveys, CanViewRegionalSurveys, 
                           CanGenerateReports, ReportScope, IsActive, CreatedBy)
    VALUES (102, 'Supervisor', 'SUPERVISOR', 
            'Supervises surveyors, can request surveys (requires Admin approval), reviews survey work.',
            0, 0, 0, 0, 0, 0, 1, 0, 0, 0, 'Own', 'Y', 'System');
    PRINT 'Supervisor role created';
END
ELSE
    PRINT 'Supervisor role already exists';
GO

-- Surveyor (RoleId = 103)
IF NOT EXISTS (SELECT 1 FROM UserRoles WHERE RoleId = 103)
BEGIN
    INSERT INTO UserRoles (RoleId, RoleName, RoleCode, Description, 
                           CanManageAllRegions, CanManageOwnRegion, CanCreateUsers, 
                           CanManageDevices, CanManageModules, CanApproveSurveys, 
                           CanRequestSurveys, CanViewAllSurveys, CanViewRegionalSurveys, 
                           CanGenerateReports, ReportScope, IsActive, CreatedBy)
    VALUES (103, 'Surveyor', 'SURVEYOR', 
            'Field surveyor. Can request surveys (requires Admin approval), conducts surveys, fills forms.',
            0, 0, 0, 0, 0, 0, 1, 0, 0, 0, 'Own', 'Y', 'System');
    PRINT 'Surveyor role created';
END
ELSE
    PRINT 'Surveyor role already exists';
GO

-- =============================================
-- 7. Stored Procedure: Get Users by Role and Region
-- =============================================
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'SpGetUsersByRoleAndRegion')
    DROP PROCEDURE SpGetUsersByRoleAndRegion;
GO

CREATE PROCEDURE SpGetUsersByRoleAndRegion
    @RoleId INT = NULL,
    @RegionId INT = NULL,
    @IsActive CHAR(1) = 'Y'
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
        u.LastLoginDate
    FROM Users u
    INNER JOIN UserRoles ur ON u.RoleId = ur.RoleId
    LEFT JOIN Regions r ON u.RegionId = r.Id
    WHERE 
        (@RoleId IS NULL OR u.RoleId = @RoleId)
        AND (@RegionId IS NULL OR u.RegionId = @RegionId OR u.RegionId IS NULL) -- Include Super Admins
        AND u.ISActive = @IsActive
    ORDER BY u.LoginName;
END
GO

PRINT 'Stored Procedure SpGetUsersByRoleAndRegion created successfully';
GO

-- =============================================
-- 8. Stored Procedure: Create Survey Request
-- =============================================
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'SpCreateSurveyRequest')
    DROP PROCEDURE SpCreateSurveyRequest;
GO

CREATE PROCEDURE SpCreateSurveyRequest
    @RequestedBy INT,
    @RegionId INT,
    @SurveyPurpose VARCHAR(500),
    @EstimatedDuration VARCHAR(50),
    @RequestId INT OUTPUT,
    @Success BIT OUTPUT,
    @Message VARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Validate user exists and can request surveys
        IF NOT EXISTS (
            SELECT 1 FROM Users u
            INNER JOIN UserRoles ur ON u.RoleId = ur.RoleId
            WHERE u.UserId = @RequestedBy 
            AND u.ISActive = 'Y'
            AND ur.CanRequestSurveys = 1
        )
        BEGIN
            SET @Success = 0;
            SET @Message = 'User not authorized to request surveys or inactive';
            ROLLBACK TRANSACTION;
            RETURN;
        END
        
        -- Create request
        INSERT INTO SurveyRequests (RequestedBy, RegionId, SurveyPurpose, EstimatedDuration, RequestStatus, IsActive)
        VALUES (@RequestedBy, @RegionId, @SurveyPurpose, @EstimatedDuration, 'Pending', 'Y');
        
        SET @RequestId = SCOPE_IDENTITY();
        SET @Success = 1;
        SET @Message = 'Survey request submitted successfully. Awaiting Admin approval.';
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        SET @Success = 0;
        SET @Message = ERROR_MESSAGE();
    END CATCH
END
GO

PRINT 'Stored Procedure SpCreateSurveyRequest created successfully';
GO

-- =============================================
-- 9. Stored Procedure: Approve/Reject Survey Request
-- =============================================
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'SpApproveSurveyRequest')
    DROP PROCEDURE SpApproveSurveyRequest;
GO

CREATE PROCEDURE SpApproveSurveyRequest
    @RequestId INT,
    @ApprovedBy INT,
    @Action VARCHAR(20), -- 'Approve' or 'Reject'
    @RejectionReason VARCHAR(500) = NULL,
    @Success BIT OUTPUT,
    @Message VARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Validate approver is Admin
        IF NOT EXISTS (
            SELECT 1 FROM Users u
            INNER JOIN UserRoles ur ON u.RoleId = ur.RoleId
            WHERE u.UserId = @ApprovedBy 
            AND ur.CanApproveSurveys = 1
            AND u.ISActive = 'Y'
        )
        BEGIN
            SET @Success = 0;
            SET @Message = 'Only Admin can approve/reject survey requests';
            ROLLBACK TRANSACTION;
            RETURN;
        END
        
        -- Update request
        UPDATE SurveyRequests
        SET 
            RequestStatus = CASE WHEN @Action = 'Approve' THEN 'Approved' ELSE 'Rejected' END,
            ApprovedBy = @ApprovedBy,
            ApprovedDate = GETDATE(),
            RejectionReason = @RejectionReason
        WHERE Id = @RequestId AND RequestStatus = 'Pending';
        
        IF @@ROWCOUNT = 0
        BEGIN
            SET @Success = 0;
            SET @Message = 'Request not found or already processed';
            ROLLBACK TRANSACTION;
            RETURN;
        END
        
        SET @Success = 1;
        SET @Message = 'Survey request ' + LOWER(@Action) + 'd successfully';
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        SET @Success = 0;
        SET @Message = ERROR_MESSAGE();
    END CATCH
END
GO

PRINT 'Stored Procedure SpApproveSurveyRequest created successfully';
GO

-- =============================================
-- Success Message
-- =============================================
PRINT '';
PRINT '===========================================';
PRINT 'User Roles and Regions System created successfully!';
PRINT '===========================================';
PRINT '';
PRINT 'Tables Created:';
PRINT '1. Regions (East, West, North, South)';
PRINT '2. UserRoles (Super Admin, Admin, Supervisor, Surveyor)';
PRINT '3. Users (Enhanced with RegionId)';
PRINT '4. SurveyRequests (Approval workflow)';
PRINT '';
PRINT 'Roles Created:';
PRINT '- Super Admin (100): Manages all regions, full control';
PRINT '- Admin (101): Manages own region, creates users, approves requests';
PRINT '- Supervisor (102): Requests surveys, supervises surveyors';
PRINT '- Surveyor (103): Requests surveys, conducts field work';
PRINT '';
GO
