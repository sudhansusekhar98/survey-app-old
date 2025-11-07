using AnalyticaDocs.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AnalyticaDocs.Repo
{
    /// <summary>
    /// Interface for Survey Assignment operations
    /// </summary>
    public interface ISurveyAssignment
    {
        /// <summary>
        /// Create a new survey assignment with team members
        /// </summary>
        Task<(bool Success, string Message, int AssignmentId)> CreateAssignmentAsync(CreateSurveyAssignmentModel model);

        /// <summary>
        /// Create a new empty assignment for starting a survey (returns assignmentId)
        /// </summary>
        Task<int> CreateNewAssignmentAsync(string userId, string userName);

        /// <summary>
        /// Get all assignments for a user based on their role
        /// </summary>
        Task<List<SurveyAssignmentModel>> GetAssignmentsAsync(string userId, string userRole, string? status = null);

        /// <summary>
        /// Get surveys available for assignment (Implementation and General Info completed)
        /// </summary>
        Task<List<AvailableSurveyModel>> GetAvailableSurveysAsync();

        /// <summary>
        /// Get active users for team selection
        /// </summary>
        Task<List<UserForTeamModel>> GetActiveUsersForTeamAsync();

        /// <summary>
        /// Update assignment status
        /// </summary>
        Task<bool> UpdateAssignmentStatusAsync(int assignmentId, string status, string? notes = null);

        /// <summary>
        /// Get assignment by ID with team members
        /// </summary>
        Task<SurveyAssignmentModel?> GetAssignmentByIdAsync(int assignmentId);

        /// <summary>
        /// Get survey list with status filtering
        /// </summary>
        Task<List<SurveyListItemModel>> GetSurveyListAsync(string userId, string userRole, string? filterStatus = null);

        /// <summary>
        /// Get survey status counts
        /// </summary>
        Task<(int Ongoing, int Completed, int Missed)> GetSurveyStatusCountsAsync(string userId, string userRole);

        /// <summary>
        /// Save Implementation Type for survey assignment
        /// </summary>
        Task<bool> SaveImplementationTypeAsync(int assignmentId, int implementationTypeDeviceId);

        /// <summary>
        /// Save General Information for survey assignment
        /// </summary>
        Task<bool> SaveGeneralInfoAsync(SurveyGeneralInfoViewModel model);

        /// <summary>
        /// Get detailed survey information for viewing
        /// </summary>
        Task<SurveyDetailsViewModel?> GetSurveyDetailsAsync(int surveyId, string userId, string userRole);

        /// <summary>
        /// Update assignment details including due date, priority, notes, status, and team members
        /// </summary>
        Task<bool> UpdateAssignmentDetailsAsync(EditAssignmentViewModel model);

        /// <summary>
        /// Check if a survey is ready for assignment (all required steps completed)
        /// </summary>
        Task<(bool IsReady, string MissingRequirements)> IsSurveyReadyForAssignmentAsync(int assignmentId);

        /// <summary>
        /// Validate and confirm survey assignment with all requirements
        /// </summary>
        Task<(bool IsValid, string ValidationMessage)> ValidateSurveyAssignmentAsync(int assignmentId);

        /// <summary>
        /// Save team assignment and deadline for Step 3
        /// </summary>
        Task<bool> SaveTeamAssignmentAndDeadlineAsync(int assignmentId, List<string> userIds, DateTime dueDate);

    }
}
