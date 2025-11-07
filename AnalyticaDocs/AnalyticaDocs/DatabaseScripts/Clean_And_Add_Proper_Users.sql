-- Clean up and add proper dummy users with correct role hierarchy
-- First, remove the existing dummy users (keep original users)
DELETE FROM Users WHERE LoginId IN (
    'admin_john', 'admin_sarah', 'super_mike', 'super_lisa', 'super_david', 'super_anna',
    'team_raj', 'team_priya', 'team_arun', 'team_neha', 'team_ravi', 'team_kavya',
    'team_vikash', 'team_pooja', 'team_rohit', 'team_lakshmi', 'team_suresh', 'team_divya',
    'field_engineer1', 'field_engineer2', 'field_engineer3', 'field_engineer4'
);

PRINT 'Cleaned up existing dummy users. Adding new users with proper role hierarchy...';

-- Super Admin Users (RoleId = 100) - Full system access across all regions
INSERT INTO Users (LoginId, LoginName, LoginPassword, RoleId, RegionId, MobileNo, EmailID, ISActive, CreatedBy, CreatedDate)
VALUES 
('admin_john', 'John Super Admin', '@dmin123', 100, NULL, '9876543210', 'john.admin@vlaccess.com', 'Y', 10002, GETDATE()),
('admin_sarah', 'Sarah Williams', '@dmin123', 100, NULL, '9876543211', 'sarah.admin@vlaccess.com', 'Y', 10002, GETDATE());

-- Regional Admins (RoleId = 101) - One per region
INSERT INTO Users (LoginId, LoginName, LoginPassword, RoleId, RegionId, MobileNo, EmailID, ISActive, CreatedBy, CreatedDate)
VALUES 
('admin_east', 'Mike Johnson', 'admin123', 101, 1, '9876543212', 'mike.admin@vlaccess.com', 'Y', 10002, GETDATE()),
('admin_west', 'Lisa Davis', 'admin123', 101, 2, '9876543213', 'lisa.admin@vlaccess.com', 'Y', 10002, GETDATE()),
('admin_north', 'David Wilson', 'admin123', 101, 3, '9876543214', 'david.admin@vlaccess.com', 'Y', 10002, GETDATE()),
('admin_south', 'Anna Brown', 'admin123', 101, 4, '9876543215', 'anna.admin@vlaccess.com', 'Y', 10002, GETDATE());

-- Supervisors (RoleId = 102) - 2-3 per region to supervise surveyors
INSERT INTO Users (LoginId, LoginName, LoginPassword, RoleId, RegionId, MobileNo, EmailID, ISActive, CreatedBy, CreatedDate)
VALUES 
-- East Region Supervisors
('supervisor_raj', 'Raj Kumar Singh', 'super123', 102, 1, '9876543216', 'raj.supervisor@vlaccess.com', 'Y', 10002, GETDATE()),
('supervisor_priya', 'Priya Sharma', 'super123', 102, 1, '9876543217', 'priya.supervisor@vlaccess.com', 'Y', 10002, GETDATE()),

-- West Region Supervisors  
('supervisor_neha', 'Neha Gupta', 'super123', 102, 2, '9876543218', 'neha.supervisor@vlaccess.com', 'Y', 10002, GETDATE()),
('supervisor_ravi', 'Ravi Verma', 'super123', 102, 2, '9876543219', 'ravi.supervisor@vlaccess.com', 'Y', 10002, GETDATE()),

-- North Region Supervisors
('supervisor_vikash', 'Vikash Kumar', 'super123', 102, 3, '9876543220', 'vikash.supervisor@vlaccess.com', 'Y', 10002, GETDATE()),
('supervisor_pooja', 'Pooja Joshi', 'super123', 102, 3, '9876543221', 'pooja.supervisor@vlaccess.com', 'Y', 10002, GETDATE()),

-- South Region Supervisors
('supervisor_lakshmi', 'Lakshmi Nair', 'super123', 102, 4, '9876543222', 'lakshmi.supervisor@vlaccess.com', 'Y', 10002, GETDATE()),
('supervisor_suresh', 'Suresh Menon', 'super123', 102, 4, '9876543223', 'suresh.supervisor@vlaccess.com', 'Y', 10002, GETDATE());

-- Field Surveyors (RoleId = 103) - Multiple per region for field work
INSERT INTO Users (LoginId, LoginName, LoginPassword, RoleId, RegionId, MobileNo, EmailID, ISActive, CreatedBy, CreatedDate)
VALUES 
-- East Region Surveyors
('surveyor_arun', 'Arun Patel', 'survey123', 103, 1, '9876543224', 'arun.surveyor@vlaccess.com', 'Y', 10002, GETDATE()),
('surveyor_kavya', 'Kavya Reddy', 'survey123', 103, 1, '9876543225', 'kavya.surveyor@vlaccess.com', 'Y', 10002, GETDATE()),
('surveyor_rohit', 'Rohit Agarwal', 'survey123', 103, 1, '9876543226', 'rohit.surveyor@vlaccess.com', 'Y', 10002, GETDATE()),

-- West Region Surveyors
('surveyor_divya', 'Divya Krishnan', 'survey123', 103, 2, '9876543227', 'divya.surveyor@vlaccess.com', 'Y', 10002, GETDATE()),
('surveyor_sandeep', 'Sandeep Kumar', 'survey123', 103, 2, '9876543228', 'sandeep.surveyor@vlaccess.com', 'Y', 10002, GETDATE()),
('surveyor_meena', 'Meena Sharma', 'survey123', 103, 2, '9876543229', 'meena.surveyor@vlaccess.com', 'Y', 10002, GETDATE()),

-- North Region Surveyors
('surveyor_arjun', 'Arjun Singh', 'survey123', 103, 3, '9876543230', 'arjun.surveyor@vlaccess.com', 'Y', 10002, GETDATE()),
('surveyor_swati', 'Swati Gupta', 'survey123', 103, 3, '9876543231', 'swati.surveyor@vlaccess.com', 'Y', 10002, GETDATE()),
('surveyor_amit', 'Amit Mishra', 'survey123', 103, 3, '9876543232', 'amit.surveyor@vlaccess.com', 'Y', 10002, GETDATE()),

-- South Region Surveyors
('surveyor_kiran', 'Kiran Rao', 'survey123', 103, 4, '9876543233', 'kiran.surveyor@vlaccess.com', 'Y', 10002, GETDATE()),
('surveyor_ramesh', 'Ramesh Iyer', 'survey123', 103, 4, '9876543234', 'ramesh.surveyor@vlaccess.com', 'Y', 10002, GETDATE()),
('surveyor_sita', 'Sita Devi', 'survey123', 103, 4, '9876543235', 'sita.surveyor@vlaccess.com', 'Y', 10002, GETDATE());

PRINT 'Successfully added dummy users with the proper role hierarchy:';
PRINT '- 2 Super Admin users (RoleId = 100) - Full system access';
PRINT '- 4 Regional Admin users (RoleId = 101) - One per region'; 
PRINT '- 8 Supervisor users (RoleId = 102) - 2 per region to supervise surveyors';
PRINT '- 12 Field Surveyor users (RoleId = 103) - 3 per region for field work';
PRINT 'Total: 26 new dummy users added with proper role hierarchy';

-- Display summary of users by role with proper role names
PRINT '';
PRINT 'User Summary by Role:';
SELECT 
    ur.RoleName,
    ur.RoleId,
    COUNT(u.UserId) as UserCount
FROM UserRoles ur
LEFT JOIN Users u ON ur.RoleId = u.RoleId AND u.ISActive = 'Y'
GROUP BY ur.RoleId, ur.RoleName
ORDER BY ur.RoleId;

-- Display users by region with role breakdown
PRINT '';
PRINT 'User Summary by Region and Role:';
SELECT 
    CASE 
        WHEN u.RegionId IS NULL THEN 'All Regions'
        ELSE r.RegionName
    END as Region,
    ur.RoleName,
    COUNT(u.UserId) as UserCount
FROM Users u
LEFT JOIN Regions r ON u.RegionId = r.Id
LEFT JOIN UserRoles ur ON u.RoleId = ur.RoleId
WHERE u.ISActive = 'Y'
GROUP BY u.RegionId, r.RegionName, ur.RoleName, ur.RoleId
ORDER BY u.RegionId, ur.RoleId;