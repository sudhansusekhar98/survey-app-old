using System;
using System.Collections.Generic;

namespace AnalyticaDocs.Models
{
    /// <summary>
    /// Model for Survey Assignment
    /// </summary>
    public class SurveyAssignmentModel
    {
        public int AssignmentId { get; set; }
        public int SurveyId { get; set; }
        public string SurveyNumber { get; set; } = string.Empty;
        public string SurveyStatus { get; set; } = string.Empty;
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public string AssignedBy { get; set; } = string.Empty;
        public DateTime AssignedDate { get; set; }
        public DateTime? DueDate { get; set; }
        public string Priority { get; set; } = "Medium";
        public string Notes { get; set; } = string.Empty;
        public string AssignmentStatus { get; set; } = "Assigned";
        public int CompletedSteps { get; set; }
        public int TotalSteps { get; set; }
        public int ProgressPercentage { get; set; }
        
        // Navigation properties
        public List<SurveyTeamMemberModel> TeamMembers { get; set; } = new List<SurveyTeamMemberModel>();
    }

    /// <summary>
    /// Model for Survey Team Member
    /// </summary>
    public class SurveyTeamMemberModel
    {
        public int Id { get; set; }
        public int AssignmentId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string UserRole { get; set; } = string.Empty;
        public DateTime AssignedDate { get; set; }
    }

    /// <summary>
    /// Model for creating a new survey assignment
    /// </summary>
    public class CreateSurveyAssignmentModel
    {
        public int SurveyId { get; set; }
        public string AssignedBy { get; set; } = string.Empty;
        public DateTime? DueDate { get; set; }
        public string Priority { get; set; } = "Medium";
        public string Notes { get; set; } = string.Empty;
        public List<TeamMemberSelection> TeamMembers { get; set; } = new List<TeamMemberSelection>();
    }

    /// <summary>
    /// Model for team member selection
    /// </summary>
    public class TeamMemberSelection
    {
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string UserRole { get; set; } = string.Empty;
    }

    /// <summary>
    /// Model for available survey (ready for assignment)
    /// </summary>
    public class AvailableSurveyModel
    {
        public int Id { get; set; }
        public string SurveyNumber { get; set; } = string.Empty;
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public int CompletedSteps { get; set; }
        public int TotalSteps { get; set; }
        public int ProgressPercentage { get; set; }
    }

    /// <summary>
    /// Model for user selection in team
    /// </summary>
    public class UserForTeamModel
    {
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string UserRole { get; set; } = string.Empty;
        public string RoleDescription { get; set; } = string.Empty;
    }

    /// <summary>
    /// View model for assignment page
    /// </summary>
    public class AssignSurveyViewModel
    {
        public List<AvailableSurveyModel> AvailableSurveys { get; set; } = new List<AvailableSurveyModel>();
        public List<UserForTeamModel> AvailableUsers { get; set; } = new List<UserForTeamModel>();
        public CreateSurveyAssignmentModel Assignment { get; set; } = new CreateSurveyAssignmentModel();
    }

    /// <summary>
    /// View model for viewing assignments
    /// </summary>
    public class SurveyAssignmentsViewModel
    {
        public List<SurveyAssignmentModel> Assignments { get; set; } = new List<SurveyAssignmentModel>();
        public string CurrentUserId { get; set; } = string.Empty;
        public string CurrentUserRole { get; set; } = string.Empty;
        public bool IsSuperAdmin { get; set; }
    }

    /// <summary>
    /// Model for survey list with status
    /// </summary>
    public class SurveyListItemModel
    {
        public int Id { get; set; }
        public string SurveyNumber { get; set; } = string.Empty;
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public int CompletedSteps { get; set; }
        public int TotalSteps { get; set; }
        public int ProgressPercentage { get; set; }
        public int? AssignmentId { get; set; }
        public DateTime? DueDate { get; set; }
        public string Priority { get; set; } = string.Empty;
        public string AssignedBy { get; set; } = string.Empty;
        public DateTime? AssignedDate { get; set; }
        public string DisplayStatus { get; set; } = string.Empty;
        public int TeamMemberCount { get; set; }
        public bool IsTeamMember { get; set; }
    }

    /// <summary>
    /// View model for surveys page
    /// </summary>
    public class SurveysListViewModel
    {
        public List<SurveyListItemModel> Surveys { get; set; } = new List<SurveyListItemModel>();
        public int OngoingCount { get; set; }
        public int CompletedCount { get; set; }
        public int MissedCount { get; set; }
        public string CurrentFilter { get; set; } = "Ongoing";
        public bool IsSuperAdmin { get; set; }
    }

    /// <summary>
    /// Implementation Type Option (from Database)
    /// </summary>
    public class ImplementationTypeOption
    {
        public int DeviceId { get; set; }
        public string TypeName { get; set; } = string.Empty;
        public string TypeCode { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    /// <summary>
    /// View model for Implementation Type selection
    /// </summary>
    public class SurveyImplementationTypeViewModel
    {
        public int AssignmentId { get; set; }
        public List<ImplementationTypeOption> ImplementationTypes { get; set; } = new List<ImplementationTypeOption>();
        public int SelectedImplementationType { get; set; }
    }

    /// <summary>
    /// View model for General Information
    /// </summary>
    public class SurveyGeneralInfoViewModel
    {
        public int AssignmentId { get; set; }
        
        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Date of Survey is required")]
        public DateTime? DateOfSurvey { get; set; }
        
        // Project Information Fields
        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Project Name is required")]
        [System.ComponentModel.DataAnnotations.StringLength(300, ErrorMessage = "Project Name cannot exceed 300 characters")]
        public string ProjectName { get; set; } = string.Empty;
        
        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Client Contact Name is required")]
        [System.ComponentModel.DataAnnotations.StringLength(200, ErrorMessage = "Client Contact Name cannot exceed 200 characters")]
        public string ClientContactName { get; set; } = string.Empty;
        
        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Client Contact Number is required")]
        [System.ComponentModel.DataAnnotations.StringLength(20, ErrorMessage = "Client Contact Number cannot exceed 20 characters")]
        [System.ComponentModel.DataAnnotations.RegularExpression(@"^[\d\-\+\(\)\s]+$", ErrorMessage = "Please enter a valid phone number")]
        public string ClientContactNumber { get; set; } = string.Empty;
        
        [System.ComponentModel.DataAnnotations.StringLength(100, ErrorMessage = "Client Email cannot exceed 100 characters")]
        [System.ComponentModel.DataAnnotations.EmailAddress(ErrorMessage = "Please enter a valid email address")]
        public string? ClientEmail { get; set; }
        
        [System.ComponentModel.DataAnnotations.StringLength(100, ErrorMessage = "Project Reference Number cannot exceed 100 characters")]
        public string? ProjectReferenceNumber { get; set; }
        
        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Survey Team Name is required")]
        [System.ComponentModel.DataAnnotations.StringLength(200, ErrorMessage = "Survey Team Name cannot exceed 200 characters")]
        public string SurveyTeamName { get; set; } = string.Empty;
        
        [System.ComponentModel.DataAnnotations.StringLength(50, ErrorMessage = "Survey Team Contact cannot exceed 50 characters")]
        public string? SurveyTeamContact { get; set; }
        
        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Implementation Agency Name is required")]
        [System.ComponentModel.DataAnnotations.StringLength(200, ErrorMessage = "Implementation Agency Name cannot exceed 200 characters")]
        public string ImplementationAgencyName { get; set; } = string.Empty;
        
        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Location/Site Name is required")]
        [System.ComponentModel.DataAnnotations.StringLength(200, ErrorMessage = "Location/Site Name cannot exceed 200 characters")]
        public string LocationSiteName { get; set; } = string.Empty;
        
        [System.ComponentModel.DataAnnotations.StringLength(100, ErrorMessage = "City/District cannot exceed 100 characters")]
        public string? CityDistrict { get; set; }
        
        [System.ComponentModel.DataAnnotations.StringLength(100, ErrorMessage = "Zone/Sector/Ward Number cannot exceed 100 characters")]
        public string? ZoneSectorWardNumber { get; set; }
        
        public string? ScopeOfWork { get; set; }
        
        [System.ComponentModel.DataAnnotations.StringLength(50, ErrorMessage = "Latitude cannot exceed 50 characters")]
        public string? Latitude { get; set; }
        
        [System.ComponentModel.DataAnnotations.StringLength(50, ErrorMessage = "Longitude cannot exceed 50 characters")]
        public string? Longitude { get; set; }
        
        public string? MapMarking { get; set; }
        
        public string CreatedBy { get; set; } = string.Empty;
    }

    public class FinalizeAssignmentViewModel
    {
        public int AssignmentId { get; set; }
        public string SurveyNumber { get; set; } = string.Empty;
        public DateTime AssignedDate { get; set; }
        public string AssignmentStatus { get; set; } = string.Empty;
        public int CompletedSteps { get; set; }
        public int TotalSteps { get; set; }
        public int TeamMemberCount { get; set; }
        public string? Notes { get; set; }
        
        // Validation properties
        public bool IsReadyForAssignment { get; set; }
        public string ValidationMessage { get; set; } = string.Empty;
        public List<string> CompletedRequirements { get; set; } = new List<string>();
        public List<string> MissingRequirements { get; set; } = new List<string>();
        
        // Assignment details for confirmation
        public string? ImplementationType { get; set; }
        public string? ProjectName { get; set; }
        public string? SiteAddress { get; set; }
        public List<string> TeamMemberNames { get; set; } = new List<string>();
    }

    public class EditAssignmentViewModel
    {
        public int AssignmentId { get; set; }
        public int SurveyId { get; set; }
        public string SurveyNumber { get; set; } = string.Empty;
        
        [System.ComponentModel.DisplayName("Due Date")]
        public DateTime? DueDate { get; set; }
        
        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Priority is required")]
        [System.ComponentModel.DisplayName("Priority")]
        public string Priority { get; set; } = "Medium";
        
        [System.ComponentModel.DataAnnotations.StringLength(1000, ErrorMessage = "Notes cannot exceed 1000 characters")]
        [System.ComponentModel.DisplayName("Notes")]
        public string? Notes { get; set; }
        
        [System.ComponentModel.DisplayName("Status")]
        public string AssignmentStatus { get; set; } = "Active";
        
        public List<EditTeamMemberModel> TeamMembers { get; set; } = new List<EditTeamMemberModel>();
        public List<UserForTeamModel> AvailableUsers { get; set; } = new List<UserForTeamModel>();
        
        // Property to handle selected team members from the form
        public List<string> SelectedTeamMembers { get; set; } = new List<string>();
    }

    public class EditTeamMemberModel
    {
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string UserRole { get; set; } = string.Empty;
        public bool IsSelected { get; set; }
    }

    public class SurveyDetailsViewModel
    {
        public int Id { get; set; }
        public string SurveyNumber { get; set; } = string.Empty;
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public int CompletedSteps { get; set; }
        public int TotalSteps { get; set; }
        public int ProgressPercentage { get; set; }
        public DateTime? DueDate { get; set; }
        public string Priority { get; set; } = string.Empty;
        public string AssignedBy { get; set; } = string.Empty;
        public DateTime? AssignedDate { get; set; }
        public int? AssignmentId { get; set; }
        public List<SurveyTeamMemberModel> TeamMembers { get; set; } = new List<SurveyTeamMemberModel>();
        public bool IsTeamMember { get; set; }
        public bool CanViewDetails { get; set; }
        public string Notes { get; set; } = string.Empty;
        
        // Survey Configuration Details
        public string? ImplementationType { get; set; }
        public SurveyGeneralInfoData? GeneralInfo { get; set; }
    }

    public class SurveyGeneralInfoData
    {
        public DateTime? DateOfSurvey { get; set; }
        public string SurveyTeamName { get; set; } = string.Empty;
        public string? SurveyTeamContact { get; set; }
        public string ImplementationAgencyName { get; set; } = string.Empty;
        public string LocationSiteName { get; set; } = string.Empty;
        public string? CityDistrict { get; set; }
        public string? ZoneSectorWardNumber { get; set; }
        public string? ScopeOfWork { get; set; }
        public string? Latitude { get; set; }
        public string? Longitude { get; set; }
        public string? MapMarking { get; set; }
    }

    /// <summary>
    /// Model for Step 3: Team Assignment and Deadline
    /// </summary>
    public class TeamAssignmentViewModel
    {
        public int AssignmentId { get; set; }
        public string SurveyNumber { get; set; } = string.Empty;
        public DateTime? DueDate { get; set; }
        public List<string> SelectedUserIds { get; set; } = new List<string>();
        public List<SurveyTeamMemberModel> CurrentTeamMembers { get; set; } = new List<SurveyTeamMemberModel>();
        public List<UserForTeamModel> AvailableUsers { get; set; } = new List<UserForTeamModel>();
    }
}
