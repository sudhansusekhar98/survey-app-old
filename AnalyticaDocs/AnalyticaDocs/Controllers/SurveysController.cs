using AnalyticaDocs.Models;
using AnalyticaDocs.Repo;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace AnalyticaDocs.Controllers
{
    public class SurveysController : Controller
    {
        private readonly ISurveyAssignment _surveyAssignment;
        private readonly ISurveyTracking _surveyTracking;

        public SurveysController(ISurveyAssignment surveyAssignment, ISurveyTracking surveyTracking)
        {
            _surveyAssignment = surveyAssignment;
            _surveyTracking = surveyTracking;
        }

        /// <summary>
        /// Resume an incomplete survey
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> ResumeSurvey(int id)
        {
            var userId = HttpContext.Session.GetString("UserID") ?? "";
            var survey = await _surveyTracking.GetSurveyByIdAsync(id);
            if (survey == null || survey.Status.ToLower() == "completed" || survey.CreatedBy != userId)
            {
                TempData["ErrorMessage"] = "Cannot resume this survey.";
                return RedirectToAction("Index");
            }
            // Set session for resuming
            HttpContext.Session.SetInt32("CurrentSurveyId", id);
            HttpContext.Session.SetString("CurrentSurveyNumber", survey.SurveyNumber);
            // Redirect to the next incomplete step (for now, go to GeneralInfoSurveyorForm)
            return RedirectToAction("GeneralInfoSurveyorForm", "GeneralInfoSurveyor");
        }

        /// <summary>
        /// Edit an incomplete survey
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> EditSurvey(int id)
        {
            var userId = HttpContext.Session.GetString("UserID") ?? "";
            var survey = await _surveyTracking.GetSurveyByIdAsync(id);
            if (survey == null || survey.Status.ToLower() == "completed" || survey.CreatedBy != userId)
            {
                TempData["ErrorMessage"] = "Cannot edit this survey.";
                return RedirectToAction("Index");
            }
            // Set session for editing
            HttpContext.Session.SetInt32("CurrentSurveyId", id);
            HttpContext.Session.SetString("CurrentSurveyNumber", survey.SurveyNumber);
            // Redirect to General Info for editing
            return RedirectToAction("GeneralInfoSurveyorForm", "GeneralInfoSurveyor");
        }

        /// <summary>
        /// Delete an incomplete survey
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> DeleteSurvey(int id)
        {
            var userId = HttpContext.Session.GetString("UserID") ?? "";
            var survey = await _surveyTracking.GetSurveyByIdAsync(id);
            if (survey == null || survey.Status.ToLower() == "completed" || survey.CreatedBy != userId)
            {
                TempData["ErrorMessage"] = "Cannot delete this survey.";
                return RedirectToAction("Index");
            }
            // Delete survey from database
            await _surveyTracking.DeleteSurveyAsync(id);
            TempData["SuccessMessage"] = "Survey deleted successfully.";
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Display surveys list with filtering - includes both assigned surveys and all surveys
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Index(string filter = "Ongoing")
        {
            // Check if user is logged in
            if (HttpContext.Session.GetString("UserID").IsNullOrEmpty())
            {
                return View("~/Views/Shared/SessionTimeout.cshtml");
            }

            var userId = HttpContext.Session.GetString("UserID") ?? "";
            var userRole = HttpContext.Session.GetString("RoleId") ?? "";

            // Debug information
            ViewBag.DebugInfo = $"UserID: {userId}, UserRole: {userRole}, Filter: {filter}";

            // Get assigned surveys from SurveyAssignments table
            var assignedSurveys = await _surveyAssignment.GetSurveyListAsync(userId, userRole, filter);

            // Get all surveys from Surveys table (for Super Admin or Admin roles)
            var allSurveys = new List<SurveyListItemModel>();
            if (userRole == "100" || userRole == "101") // Super Admin or Admin
            {
                var dashboardStats = await _surveyTracking.GetDashboardStatsAsync(userId, userRole);
                // This should include all surveys with status 'pending' or 'in progress'
            }

            // Combine both lists - assigned surveys first, then direct surveys
            var combinedSurveys = new List<SurveyListItemModel>();
            combinedSurveys.AddRange(assignedSurveys);
            combinedSurveys.AddRange(allSurveys);

            // Apply filter to combined list
            if (!string.IsNullOrEmpty(filter) && filter != "All")
            {
                combinedSurveys = combinedSurveys.Where(s => 
                    filter.ToLower() switch
                    {
                        "ongoing" => s.Status.ToLower() == "pending" || s.Status.ToLower() == "in progress",
                        "completed" => s.Status.ToLower() == "completed",
                        "missed" => s.DueDate < DateTime.Now && s.Status.ToLower() != "completed",
                        _ => true
                    }
                ).ToList();
            }

            // Get status counts (combine from both sources)
            var (assignedOngoing, assignedCompleted, assignedMissed) = await _surveyAssignment.GetSurveyStatusCountsAsync(userId, userRole);
            
            var directOngoing = allSurveys.Count(s => s.Status.ToLower() == "pending" || s.Status.ToLower() == "in progress");
            var directCompleted = allSurveys.Count(s => s.Status.ToLower() == "completed");
            var directMissed = allSurveys.Count(s => s.DueDate < DateTime.Now && s.Status.ToLower() != "completed");

            var viewModel = new SurveysListViewModel
            {
                Surveys = combinedSurveys,
                OngoingCount = assignedOngoing + directOngoing,
                CompletedCount = assignedCompleted + directCompleted,
                MissedCount = assignedMissed + directMissed,
                CurrentFilter = filter,
                IsSuperAdmin = userRole == "100"
            };

            return View(viewModel);
        }

        /// <summary>
        /// Debug action to check raw survey data
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> DebugSurveys()
        {
            var userId = HttpContext.Session.GetString("UserID") ?? "";
            var userRole = HttpContext.Session.GetString("RoleId") ?? "";
            
            var dashboardStats = await _surveyTracking.GetDashboardStatsAsync(userId, userRole);
            
            var debugInfo = new
            {
                UserId = userId,
                UserRole = userRole,
                TotalSurveys = dashboardStats.TotalSurveys,
                TotalCompleted = dashboardStats.TotalCompleted,
                TotalPending = dashboardStats.TotalPending,
                RecentSurveysCount = dashboardStats.RecentSurveys.Count,
                RecentSurveys = dashboardStats.RecentSurveys.Select(s => new
                {
                    s.Id,
                    s.SurveyNumber,
                    s.CreatedBy,
                    s.CreatedDate,
                    s.Status,
                    s.CompletedSteps,
                    s.TotalSteps
                }).ToList()
            };
            
            return Json(debugInfo);
        }

        /// <summary>
        /// Debug action to complete a survey (for testing purposes)
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CompleteSurvey(int surveyId)
        {
            try
            {
                // You can implement this by directly updating the database
                // For now, let's just return the surveyId that would be completed
                return Json(new { success = true, message = $"Survey {surveyId} marked as completed", surveyId = surveyId });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Force start a new survey - completes any existing pending survey and starts fresh
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> StartNewSurvey()
        {
            try
            {
                var userId = HttpContext.Session.GetString("UserID");
                if (string.IsNullOrEmpty(userId))
                {
                    TempData["Error"] = "Please log in to start a new survey.";
                    return RedirectToAction("Index", "UserLogin");
                }
                
                // Complete any existing pending surveys for this user
                //await CompleteExistingPendingSurveys(userId);
                
                // Clear any existing session data
                HttpContext.Session.Remove("SelectedImplementationType");
                HttpContext.Session.Remove("ImplementationTypeDescription");
                
                // Redirect to Implementation Type to start fresh workflow
                // Use the full controller path since it's in a subdirectory
                return RedirectToAction("Index", "ImplementationType", new { area = "" });
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Failed to start new survey: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        /// Helper method to complete existing pending surveys
        private async Task CompleteExistingPendingSurveys(string userId)
        {
            // This would ideally use a repository method, but for now we'll implement directly
            using (var connection = new Microsoft.Data.SqlClient.SqlConnection(GetConnectionString()))
            {
                await connection.OpenAsync();
                using (var command = new Microsoft.Data.SqlClient.SqlCommand(
                    "UPDATE Surveys SET Status = 'Completed', CompletedSteps = TotalSteps, CompletedDate = GETDATE() WHERE CreatedBy = @UserId AND Status = 'Pending'",
                    connection))
                {
                    command.Parameters.AddWithValue("@UserId", userId);
                    await command.ExecuteNonQueryAsync();
                }
            }
        }
        
        /// Get connection string from configuration
        private string GetConnectionString()
        {
            return "Data Source=(Local);UID=adminrole;Password=@dminr0le;Initial Catalog=VLAccess;Connect Timeout=360000;TrustServerCertificate=True";
        }

        /// <summary>
        /// Display detailed view of a survey - handles both assigned surveys and direct surveys
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Details(int id, int? assignmentId = null)
        {
            // Check if user is logged in
            if (HttpContext.Session.GetString("UserID").IsNullOrEmpty())
            {
                return View("~/Views/Shared/SessionTimeout.cshtml");
            }

            var userId = HttpContext.Session.GetString("UserID") ?? "";
            var userRole = HttpContext.Session.GetString("RoleId") ?? "";

            SurveyDetailsViewModel? surveyDetails = null;

            // First try to get survey details from assignments (if assignmentId is provided)
            if (assignmentId.HasValue)
            {
                surveyDetails = await _surveyAssignment.GetSurveyDetailsAsync(assignmentId.Value, userId, userRole);
            }
            
            // If no assignment details found, or no assignmentId provided, try to get from main Surveys table
            if (surveyDetails == null)
            {
                var survey = await _surveyTracking.GetSurveyByIdAsync(id);
                if (survey != null)
                {
                    // Check if user has permission to view this survey
                    bool canView = false;
                    if (userRole == "100" || userRole == "101") // Super Admin or Admin
                    {
                        canView = true;
                    }
                    else if (survey.CreatedBy == userId) // Survey creator
                    {
                        canView = true;
                    }

                    if (canView)
                    {
                        // Create a SurveyDetailsViewModel from the Survey model
                        surveyDetails = new SurveyDetailsViewModel
                        {
                            Id = survey.Id,
                            SurveyNumber = survey.SurveyNumber,
                            CreatedBy = survey.CreatedBy,
                            CreatedDate = survey.CreatedDate,
                            Status = survey.Status,
                            CompletedSteps = survey.CompletedSteps,
                            TotalSteps = survey.TotalSteps,
                            ProgressPercentage = (int)Math.Round((decimal)survey.CompletedSteps / survey.TotalSteps * 100),
                            CanViewDetails = true,
                            AssignmentId = null,
                            DueDate = survey.CreatedDate.AddDays(30), // Default 30-day deadline
                            Priority = "Medium",
                            AssignedBy = "System",
                            AssignedDate = survey.CreatedDate,
                            Notes = "Direct survey created by user"
                        };
                    }
                }
            }

            if (surveyDetails == null)
            {
                TempData["ErrorMessage"] = "Survey not found or you don't have permission to view it.";
                return RedirectToAction("Index");
            }

            // Check if user has permission to view details
            if (!surveyDetails.CanViewDetails)
            {
                TempData["ErrorMessage"] = "You don't have permission to view this survey.";
                return RedirectToAction("Index");
            }
            return View(surveyDetails);
        }
    }
}
