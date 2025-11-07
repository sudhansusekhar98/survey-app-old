# Project Fields Enhancement for Survey System

This document outlines the changes made to enhance the survey general information form with project-specific fields to support project surveys with client contact information.

## Overview

The enhancement adds comprehensive project information fields to the survey assignment workflow, allowing users to capture project details and client contact information as part of the survey setup process.

## Changes Made

### 1. Database Schema Updates

**File:** `DatabaseScripts/Add_Project_Fields_Migration.sql`

Added the following new columns to `SurveyData_GeneralInfo` table:
- `ProjectName` (NVARCHAR(300)) - Required field for project name
- `ClientContactName` (NVARCHAR(200)) - Required field for client contact person
- `ClientContactNumber` (NVARCHAR(20)) - Required field for client phone number
- `ClientEmail` (NVARCHAR(100)) - Optional field for client email address
- `ProjectReferenceNumber` (NVARCHAR(100)) - Optional field for project reference/ID

**File:** `DatabaseScripts/Execute_Project_Fields_Migration.bat`

Batch file to execute the migration script safely with user confirmation.

### 2. Model Updates

**File:** `Models/SurveyorFormModels/GeneralInfoSurveyorFormModel.cs`

Enhanced the model with new project fields:
- Added 5 new properties with appropriate validation attributes
- Added regex validation for phone number format
- Added email validation for client email field

**File:** `Models/SurveyAssignmentModels.cs`

Updated `SurveyGeneralInfoViewModel` with:
- Matching project fields with comprehensive validation
- Detailed error messages for user guidance
- Proper data type definitions and constraints

### 3. Database Layer Updates

**File:** `DatabaseScripts/Add_Project_Fields_Migration.sql`

Updated stored procedures:
- **SpSaveSurveyGeneralInfo**: Enhanced to handle new project fields in both INSERT and UPDATE operations
- **SpGetSurveyDetails**: Updated to return project information fields
- Maintained existing transaction handling and error management

**File:** `Repo/SurveyAssignmentRepo.cs`

Updated repository method:
- **SaveGeneralInfoAsync**: Added parameters for all new project fields
- Maintained null value handling for optional fields
- Preserved existing error handling and success logic

### 4. User Interface Updates

**File:** `Views/SurveyAssignment/GeneralInfo.cshtml`

Enhanced the view with:
- **New Project Information Section**: Added as the first section with professional styling
- **Form Fields**: 
  - Project Name (required)
  - Project Reference Number (optional)
  - Client Contact Name (required)
  - Client Contact Number (required with phone formatting)
  - Client Email Address (optional with email validation)
- **JavaScript Enhancements**:
  - Phone number auto-formatting for both survey team and client contact numbers
  - Enhanced validation for all new fields
  - Maintained existing GPS and form functionality

### 5. Controller Updates

**File:** `Controllers/SurveyAssignmentController.cs`

Enhanced controller methods:
- **GeneralInfo GET**: Updated draft restoration to include project fields
- **Draft Detection**: Enhanced to recognize project field data for restoration notifications
- Maintained session management and validation logic

## Field Specifications

| Field Name | Type | Length | Required | Validation |
|------------|------|--------|----------|------------|
| ProjectName | NVARCHAR | 300 | Yes | StringLength validation |
| ClientContactName | NVARCHAR | 200 | Yes | StringLength validation |
| ClientContactNumber | NVARCHAR | 20 | Yes | Phone number regex |
| ClientEmail | NVARCHAR | 100 | No | Email address format |
| ProjectReferenceNumber | NVARCHAR | 100 | No | StringLength validation |

## User Experience Improvements

### 1. Form Organization
- **Project Information**: New section at the top for project details
- **Survey Information**: Existing survey team and date fields
- **Location Information**: GPS and location details
- **Additional Information**: Scope of work and notes

### 2. Validation & Formatting
- Real-time phone number formatting with (XXX) XXX-XXXX pattern
- Email validation with proper error messages
- Required field indicators with red asterisks
- Comprehensive error messages for user guidance

### 3. Draft Functionality
- All project fields are included in draft saving
- Draft restoration works across all new fields
- Visual notification when draft data is restored

## Implementation Benefits

1. **Complete Project Tracking**: Captures essential project information from the start
2. **Client Contact Management**: Maintains client contact details within survey context
3. **Professional Documentation**: Proper project reference numbering and documentation
4. **Data Integrity**: Comprehensive validation ensures data quality
5. **User Experience**: Intuitive form organization and helpful validation

## Migration Instructions

1. **Database Update**:
   ```cmd
   cd DatabaseScripts
   Execute_Project_Fields_Migration.bat
   ```

2. **Verification**:
   - Verify all new columns exist in `SurveyData_GeneralInfo` table
   - Test stored procedure `SpSaveSurveyGeneralInfo` with new parameters
   - Confirm application compiles without errors

3. **Testing**:
   - Create a new survey assignment
   - Fill in project information fields
   - Verify data saving and draft functionality
   - Test validation rules and error handling

## Backward Compatibility

- All new fields are optional at the database level (nullable)
- Required validation is handled at the application level
- Existing surveys without project data will continue to function
- Migration script is safe and includes rollback capability

## Technical Notes

- Used NVARCHAR for Unicode support (international characters)
- Phone number validation allows various formats with regex
- Email validation uses built-in ASP.NET Core validation
- Session-based draft management maintains user workflow
- Bootstrap styling ensures consistent UI appearance

## Future Enhancements

Potential areas for future development:
1. Project dropdown for recurring clients
2. Client contact auto-complete
3. Project template system
4. Integration with external project management systems
5. Advanced reporting by project categories

---

**Implementation Date**: October 25, 2025  
**Version**: 2.0 Project Enhancement  
**Status**: Ready for Production