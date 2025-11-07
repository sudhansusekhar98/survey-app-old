using AnalyticaDocs.Models;
using AnalyticaDocs.Repo;
using AnalyticaDocs.Util;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using System.Text.Json;

namespace AnalyticaDocs.Controllers
{
    public class SurveyAssignmentController : Controller
    {
        private readonly ISurveyAssignment _surveyAssignment;
        private readonly IDeviceModules _deviceModules;
        private readonly ISurveyTracking _surveyTracking;

        public SurveyAssignmentController(ISurveyAssignment surveyAssignment, IDeviceModules deviceModules, ISurveyTracking surveyTracking)
        {
            _surveyAssignment = surveyAssignment;
            _deviceModules = deviceModules;
            _surveyTracking = surveyTracking;
        }

        /// <summary>
        /// Display assignment page for super admin
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Check if user is logged in
            if (HttpContext.Session.GetString("UserID").IsNullOrEmpty())
            {
                return View("~/Views/Shared/SessionTimeout.cshtml");
            }

            // Check if user is super admin (RoleId = 100)
            var userRole = HttpContext.Session.GetString("RoleId");
            if (userRole != "100")
            {
                TempData["ErrorMessage"] = "Access denied. Only Super Admin can assign surveys.";
                return RedirectToAction("Index", "Home");
            }

            var userId = HttpContext.Session.GetString("UserID") ?? "";

            var allAssignments = await _surveyAssignment.GetAssignmentsAsync(userId, userRole ?? "", null);
            
            // Filter out assignments that haven't been configured yet (no steps completed)
            // These are surveys created by StartNew but haven't gone through Implementation Type & General Info
            var configuredAssignments = allAssignments.Where(a => a.CompletedSteps > 0).ToList();

            var viewModel = new SurveyAssignmentsViewModel
            {
                Assignments = configuredAssignments,
                CurrentUserId = userId,
                CurrentUserRole = userRole ?? "",
                IsSuperAdmin = userRole == "100"
            };

            return View(viewModel);
        }

        /// <summary>
        /// Display form to create new assignment
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            // Check if user is logged in
            if (HttpContext.Session.GetString("UserID").IsNullOrEmpty())
            {
                return View("~/Views/Shared/SessionTimeout.cshtml");
            }

            // Check if user is super admin
            var userRole = HttpContext.Session.GetString("RoleId");
            if (userRole != "100")
            {
                TempData["ErrorMessage"] = "Access denied. Only Super Admin can assign surveys.";
                return RedirectToAction("Index", "Home");
            }

            var viewModel = new AssignSurveyViewModel
            {
                AvailableSurveys = await _surveyAssignment.GetAvailableSurveysAsync(),
                AvailableUsers = await _surveyAssignment.GetActiveUsersForTeamAsync()
            };

            return View(viewModel);
        }

        /// <summary>
        /// Start a new survey assignment (creates assignment and redirects to Implementation Type)
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> StartNew()
        {
            // Redirect to the proper Create workflow instead of the old StartNew workflow
            TempData["InfoMessage"] = "Please select a survey to begin the assignment process.";
            return RedirectToAction("Create");
        }

        /// <summary>
        /// Start the assignment process to create a new survey
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> StartAssignment()
        {
            // Check if user is logged in
            if (HttpContext.Session.GetString("UserID").IsNullOrEmpty())
            {
                return View("~/Views/Shared/SessionTimeout.cshtml");
            }

            // Check if user is super admin
            var userRole = HttpContext.Session.GetString("RoleId");
            if (userRole != "100")
            {
                TempData["ErrorMessage"] = "Access denied. Only Super Admin can create survey assignments.";
                return RedirectToAction("Index", "Home");
            }

            // Initialize a new survey assignment workflow
            // No survey ID needed since we'll create a new survey through the process
            HttpContext.Session.Remove("SelectedSurveyId"); // Clear any existing survey ID
            HttpContext.Session.Remove("DraftSurveyAssignment"); // Clear any existing draft
            
            TempData["SuccessMessage"] = "New survey assignment process started! Please select the implementation type.";
            
            // Redirect to Step 1: Implementation Type (without surveyId since we're creating new)
            return RedirectToAction("ImplementationType");
        }

        /// <summary>
        /// Step 1: Select Implementation Type for the new survey assignment
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> ImplementationType(int surveyId = 0)
        {
            // Check if user is logged in
            if (HttpContext.Session.GetString("UserID").IsNullOrEmpty())
            {
                return View("~/Views/Shared/SessionTimeout.cshtml");
            }

            // Check if user is super admin
            var userRole = HttpContext.Session.GetString("RoleId");
            if (userRole != "100")
            {
                TempData["ErrorMessage"] = "Access denied. Only Super Admin can create survey assignments.";
                return RedirectToAction("Index", "Home");
            }

            // Create the model with implementation types from the database
            var model = new AnalyticaDocs.Models.SurveyorFormModels.ImplementationTypeModel
            {
                SurveyId = surveyId,
                CreatedBy = HttpContext.Session.GetString("UserID") ?? "",
                CreatedDate = DateTime.Now,
                IsActive = true
            };

            // Restore previous selection from session (draft functionality)
            var draftData = HttpContext.Session.GetString("DraftSurveyAssignment");
            if (!string.IsNullOrEmpty(draftData))
            {
                try
                {
                    var draft = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object>>(draftData);
                    if (draft != null && draft.ContainsKey("ImplementationType"))
                    {
                        model.ImplementationType = draft["ImplementationType"]?.ToString();
                    }
                    if (draft != null && draft.ContainsKey("ImplementationDescription"))
                    {
                        model.Description = draft["ImplementationDescription"]?.ToString();
                    }
                }
                catch (Exception)
                {
                    // Ignore deserialization errors and continue with empty model
                }
            }

            try
            {
                // Get Implementation Type module
                var implementationModule = _deviceModules.GetActiveModules()
                    .FirstOrDefault(m => m.ModuleName == "Implementation Type");
                
                if (implementationModule != null)
                {
                    // Load implementation types from database
                    var implementationDevices = await _deviceModules.GetDevicesByModuleIdAsync(implementationModule.Id);
                    model.ImplementationTypes = implementationDevices
                        .Where(d => d.IsActive) // Only active devices
                        .Select(d => d.DeviceName)
                        .ToList();
                }
                else
                {
                    // Fallback to default types if module not found
                    model.ImplementationTypes = new List<string>
                    {
                        "New Implementation",
                        "Upgrade Implementation", 
                        "Replacement Implementation",
                        "Maintenance Implementation"
                    };
                    TempData["Warning"] = "Implementation Type module not found. Using default options.";
                }
            }
            catch (Exception)
            {
                // Fallback in case of database error
                model.ImplementationTypes = new List<string>
                {
                    "New Implementation",
                    "Upgrade Implementation", 
                    "Replacement Implementation",
                    "Maintenance Implementation"
                };
                TempData["Warning"] = $"Error loading implementation types from database. Using default options.";
            }

            // Pass the surveyId (if any) to the view for form submission
            ViewBag.SurveyId = surveyId;

            return View(model);
        }

        /// <summary>
        /// Step 1: Save Implementation Type
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ImplementationType(int surveyId, string implementationType, string implementationDescription = "")
        {
            // Check if user is logged in
            if (HttpContext.Session.GetString("UserID").IsNullOrEmpty())
            {
                return View("~/Views/Shared/SessionTimeout.cshtml");
            }

            // Check if user is super admin
            var userRole = HttpContext.Session.GetString("RoleId");
            if (userRole != "100")
            {
                TempData["ErrorMessage"] = "Access denied.";
                return RedirectToAction("Index", "Home");
            }

            if (string.IsNullOrEmpty(implementationType))
            {
                TempData["ErrorMessage"] = "Please select an implementation type.";
                ViewBag.SurveyId = surveyId;
                return View();
            }

            // Store draft assignment data in session for new survey creation
            var draftAssignment = new CreateSurveyAssignmentModel
            {
                SurveyId = 0, // Will be set after survey creation
                AssignedBy = HttpContext.Session.GetString("UserID") ?? "",
                TeamMembers = new List<TeamMemberSelection>(), // Empty list - will be populated in Step 3
                Priority = "Medium",
                Notes = implementationDescription
            };

            // Create comprehensive draft data including implementation type
            var draftData = new Dictionary<string, object>
            {
                ["SurveyId"] = 0,
                ["AssignedBy"] = HttpContext.Session.GetString("UserID") ?? "",
                ["Priority"] = "Medium",
                ["Notes"] = implementationDescription ?? "",
                ["ImplementationType"] = implementationType,
                ["ImplementationDescription"] = implementationDescription ?? "",
                ["TeamMembers"] = new List<TeamMemberSelection>()
            };

            // Store in session for the workflow (comprehensive draft data)
            var draftJson = JsonSerializer.Serialize(draftData);
            HttpContext.Session.SetString("DraftSurveyAssignment", draftJson);
            
            // Also store individual values for backward compatibility
            HttpContext.Session.SetString("ImplementationType", implementationType);
            HttpContext.Session.SetString("ImplementationDescription", implementationDescription ?? "");

            TempData["SuccessMessage"] = "Implementation type selected successfully!";
            // Redirect to General Info page (no surveyId needed since we're creating new)
            return RedirectToAction("GeneralInfo");
        }

        /// <summary>
        /// Save Implementation Type as Draft (AJAX endpoint)
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveImplementationTypeDraft(int surveyId, string implementationType, string implementationDescription = "", bool isDraft = false)
        {
            try
            {
                // Check if user is logged in
                if (HttpContext.Session.GetString("UserID").IsNullOrEmpty())
                {
                    return Json(new { success = false, message = "Session expired. Please log in again." });
                }

                // Check if user is super admin
                var userRole = HttpContext.Session.GetString("RoleId");
                if (userRole != "100")
                {
                    return Json(new { success = false, message = "Access denied." });
                }

                if (string.IsNullOrEmpty(implementationType))
                {
                    return Json(new { success = false, message = "Please select an implementation type." });
                }

                // Create comprehensive draft data including implementation type
                var draftData = new Dictionary<string, object>
                {
                    ["SurveyId"] = 0,
                    ["AssignedBy"] = HttpContext.Session.GetString("UserID") ?? "",
                    ["Priority"] = "Medium",
                    ["Notes"] = implementationDescription ?? "",
                    ["ImplementationType"] = implementationType,
                    ["ImplementationDescription"] = implementationDescription ?? "",
                    ["TeamMembers"] = new List<TeamMemberSelection>(),
                    ["IsDraft"] = true,
                    ["LastSaved"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                };

                // Store in session for the workflow
                var draftJson = JsonSerializer.Serialize(draftData);
                HttpContext.Session.SetString("DraftSurveyAssignment", draftJson);
                
                // Also store individual values for backward compatibility
                HttpContext.Session.SetString("ImplementationType", implementationType);
                HttpContext.Session.SetString("ImplementationDescription", implementationDescription ?? "");

                return Json(new { success = true, message = "Draft saved successfully!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error saving draft: {ex.Message}" });
            }
        }

        /// <summary>
        /// Step 2: Enter General Information about the survey project
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GeneralInfo(int surveyId = 0)
        {
            // Check if user is logged in
            if (HttpContext.Session.GetString("UserID").IsNullOrEmpty())
            {
                return View("~/Views/Shared/SessionTimeout.cshtml");
            }

            // Check if user is super admin
            var userRole = HttpContext.Session.GetString("RoleId");
            if (userRole != "100")
            {
                TempData["ErrorMessage"] = "Access denied. Only Super Admin can configure survey projects.";
                return RedirectToAction("Index", "Home");
            }

            // Create view model
            var viewModel = new SurveyGeneralInfoViewModel
            {
                AssignmentId = surveyId // Using surveyId as temporary identifier
            };

            // Restore previous data from session (draft functionality)
            var draftData = HttpContext.Session.GetString("DraftSurveyAssignment");
            if (!string.IsNullOrEmpty(draftData))
            {
                try
                {
                    var draft = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object>>(draftData);
                    if (draft != null)
                    {
                        // Restore general info fields if they exist
                        if (draft.ContainsKey("DateOfSurvey"))
                        {
                            if (DateTime.TryParse(draft["DateOfSurvey"]?.ToString(), out DateTime surveyDate))
                                viewModel.DateOfSurvey = surveyDate;
                        }
                        
                        // Project Information Fields
                        if (draft.ContainsKey("ProjectName"))
                            viewModel.ProjectName = draft["ProjectName"]?.ToString() ?? "";
                        if (draft.ContainsKey("ClientContactName"))
                            viewModel.ClientContactName = draft["ClientContactName"]?.ToString() ?? "";
                        if (draft.ContainsKey("ClientContactNumber"))
                            viewModel.ClientContactNumber = draft["ClientContactNumber"]?.ToString() ?? "";
                        if (draft.ContainsKey("ClientEmail"))
                            viewModel.ClientEmail = draft["ClientEmail"]?.ToString();
                        if (draft.ContainsKey("ProjectReferenceNumber"))
                            viewModel.ProjectReferenceNumber = draft["ProjectReferenceNumber"]?.ToString();
                        
                        // Survey Team Fields
                        if (draft.ContainsKey("SurveyTeamName"))
                            viewModel.SurveyTeamName = draft["SurveyTeamName"]?.ToString() ?? "";
                        if (draft.ContainsKey("SurveyTeamContact"))
                            viewModel.SurveyTeamContact = draft["SurveyTeamContact"]?.ToString();
                        if (draft.ContainsKey("ImplementationAgencyName"))
                            viewModel.ImplementationAgencyName = draft["ImplementationAgencyName"]?.ToString() ?? "";
                            
                        // Location Fields
                        if (draft.ContainsKey("LocationSiteName"))
                            viewModel.LocationSiteName = draft["LocationSiteName"]?.ToString() ?? "";
                        if (draft.ContainsKey("CityDistrict"))
                            viewModel.CityDistrict = draft["CityDistrict"]?.ToString();
                        if (draft.ContainsKey("ZoneSectorWardNumber"))
                            viewModel.ZoneSectorWardNumber = draft["ZoneSectorWardNumber"]?.ToString();
                        if (draft.ContainsKey("ScopeOfWork"))
                            viewModel.ScopeOfWork = draft["ScopeOfWork"]?.ToString();
                        if (draft.ContainsKey("Latitude"))
                            viewModel.Latitude = draft["Latitude"]?.ToString();
                        if (draft.ContainsKey("Longitude"))
                            viewModel.Longitude = draft["Longitude"]?.ToString();
                        if (draft.ContainsKey("MapMarking"))
                            viewModel.MapMarking = draft["MapMarking"]?.ToString();
                    }
                }
                catch (Exception)
                {
                    // Ignore deserialization errors and continue with empty model
                }
            }

            // Check if there's any draft data to indicate restoration
            if (!string.IsNullOrEmpty(viewModel.ProjectName) || !string.IsNullOrEmpty(viewModel.SurveyTeamName) || 
                !string.IsNullOrEmpty(viewModel.LocationSiteName) || !string.IsNullOrEmpty(viewModel.ClientContactName))
            {
                ViewBag.DraftRestored = true;
            }

            return View(viewModel);
        }

        /// <summary>
        /// Step 2: Save General Information
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GeneralInfo(SurveyGeneralInfoViewModel model)
        {
            // Check if user is logged in
            if (HttpContext.Session.GetString("UserID").IsNullOrEmpty())
            {
                return View("~/Views/Shared/SessionTimeout.cshtml");
            }

            // Check if user is super admin
            var userRole = HttpContext.Session.GetString("RoleId");
            if (userRole != "100")
            {
                TempData["ErrorMessage"] = "Access denied.";
                return RedirectToAction("Index", "Home");
            }

            // Validate
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Update comprehensive draft data with general info
            var existingDraftData = HttpContext.Session.GetString("DraftSurveyAssignment");
            var draftData = new Dictionary<string, object>();
            
            // Restore existing draft data if available
            if (!string.IsNullOrEmpty(existingDraftData))
            {
                try
                {
                    var existingDraft = JsonSerializer.Deserialize<Dictionary<string, object>>(existingDraftData);
                    if (existingDraft != null)
                    {
                        draftData = existingDraft;
                    }
                }
                catch (Exception)
                {
                    // Start fresh if existing data is corrupted
                }
            }

            // Update with general info data
            draftData["AssignmentId"] = model.AssignmentId;
            draftData["DateOfSurvey"] = model.DateOfSurvey?.ToString("yyyy-MM-dd") ?? "";
            draftData["SurveyTeamName"] = model.SurveyTeamName ?? "";
            draftData["SurveyTeamContact"] = model.SurveyTeamContact ?? "";
            draftData["ImplementationAgencyName"] = model.ImplementationAgencyName ?? "";
            draftData["LocationSiteName"] = model.LocationSiteName ?? "";
            draftData["CityDistrict"] = model.CityDistrict ?? "";
            draftData["ZoneSectorWardNumber"] = model.ZoneSectorWardNumber ?? "";
            draftData["ScopeOfWork"] = model.ScopeOfWork ?? "";
            draftData["Latitude"] = model.Latitude ?? "";
            draftData["Longitude"] = model.Longitude ?? "";
            draftData["MapMarking"] = model.MapMarking ?? "";
            draftData["CreatedBy"] = model.CreatedBy ?? HttpContext.Session.GetString("UserID") ?? "";
            draftData["LastSaved"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            // Store updated draft data
            var updatedDraftJson = JsonSerializer.Serialize(draftData);
            HttpContext.Session.SetString("DraftSurveyAssignment", updatedDraftJson);

            // Also store general info separately for backward compatibility
            var generalInfoJson = JsonSerializer.Serialize(model);
            HttpContext.Session.SetString("SurveyGeneralInfo", generalInfoJson);

            TempData["SuccessMessage"] = "Survey general information saved successfully!";
            // Proceed to Step 3: Team Assignment and Deadline
            return RedirectToAction("TeamAssignment", new { surveyId = model.AssignmentId });
        }

        /// <summary>
        /// Save General Info as Draft (AJAX endpoint)
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveGeneralInfoDraft(SurveyGeneralInfoViewModel model, bool isDraft = false)
        {
            try
            {
                // Check if user is logged in
                if (HttpContext.Session.GetString("UserID").IsNullOrEmpty())
                {
                    return Json(new { success = false, message = "Session expired. Please log in again." });
                }

                // Update comprehensive draft data with general info
                var existingDraftData = HttpContext.Session.GetString("DraftSurveyAssignment");
                var draftData = new Dictionary<string, object>();
                
                // Restore existing draft data if available
                if (!string.IsNullOrEmpty(existingDraftData))
                {
                    try
                    {
                        var existingDraft = JsonSerializer.Deserialize<Dictionary<string, object>>(existingDraftData);
                        if (existingDraft != null)
                        {
                            draftData = existingDraft;
                        }
                    }
                    catch (Exception)
                    {
                        // Start fresh if existing data is corrupted
                    }
                }

                // Update with general info data
                draftData["AssignmentId"] = model.AssignmentId;
                draftData["DateOfSurvey"] = model.DateOfSurvey?.ToString("yyyy-MM-dd") ?? "";
                draftData["SurveyTeamName"] = model.SurveyTeamName ?? "";
                draftData["SurveyTeamContact"] = model.SurveyTeamContact ?? "";
                draftData["ImplementationAgencyName"] = model.ImplementationAgencyName ?? "";
                draftData["LocationSiteName"] = model.LocationSiteName ?? "";
                draftData["CityDistrict"] = model.CityDistrict ?? "";
                draftData["ZoneSectorWardNumber"] = model.ZoneSectorWardNumber ?? "";
                draftData["ScopeOfWork"] = model.ScopeOfWork ?? "";
                draftData["Latitude"] = model.Latitude ?? "";
                draftData["Longitude"] = model.Longitude ?? "";
                draftData["MapMarking"] = model.MapMarking ?? "";
                draftData["CreatedBy"] = HttpContext.Session.GetString("UserID") ?? "";
                draftData["IsDraft"] = true;
                draftData["LastSaved"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                // Store updated draft data
                var updatedDraftJson = JsonSerializer.Serialize(draftData);
                HttpContext.Session.SetString("DraftSurveyAssignment", updatedDraftJson);

                return Json(new { success = true, message = "Draft saved successfully!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error saving draft: {ex.Message}" });
            }
        }

        /// <summary>
        /// Step 3: Team Assignment and Deadline Selection
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> TeamAssignment(int surveyId = 0)
        {
            // Check if user is logged in
            if (HttpContext.Session.GetString("UserID").IsNullOrEmpty())
            {
                return View("~/Views/Shared/SessionTimeout.cshtml");
            }

            // Check if user is super admin
            var userRole = HttpContext.Session.GetString("RoleId");
            if (userRole != "100")
            {
                TempData["ErrorMessage"] = "Access denied.";
                return RedirectToAction("Index", "Home");
            }

            // Get all users for team selection
            var allUsers = await _surveyAssignment.GetActiveUsersForTeamAsync();

            var viewModel = new TeamAssignmentViewModel
            {
                AssignmentId = surveyId, // Using surveyId as temporary identifier
                SurveyNumber = $"SURVEY-{surveyId}",
                CurrentTeamMembers = new List<SurveyTeamMemberModel>(),
                AvailableUsers = allUsers,
                DueDate = DateTime.Now.Date.AddDays(7)
            };

            // Restore previous data from session (draft functionality)
            var draftData = HttpContext.Session.GetString("DraftSurveyAssignment");
            if (!string.IsNullOrEmpty(draftData))
            {
                try
                {
                    var draft = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object>>(draftData);
                    if (draft != null)
                    {
                        // Restore team assignment fields if they exist
                        if (draft.ContainsKey("DueDate"))
                        {
                            if (DateTime.TryParse(draft["DueDate"]?.ToString(), out DateTime dueDate))
                                viewModel.DueDate = dueDate;
                        }
                        if (draft.ContainsKey("SelectedUserIds"))
                        {
                            var userIdsString = draft["SelectedUserIds"]?.ToString();
                            if (!string.IsNullOrEmpty(userIdsString))
                            {
                                try
                                {
                                    viewModel.SelectedUserIds = JsonSerializer.Deserialize<List<string>>(userIdsString) ?? new List<string>();
                                }
                                catch
                                {
                                    // If parsing fails, keep empty list
                                    viewModel.SelectedUserIds = new List<string>();
                                }
                            }
                        }
                    }
                }
                catch (Exception)
                {
                    // Ignore deserialization errors and continue with empty model
                }
            }

            // Check if there's any draft data to indicate restoration
            if (viewModel.SelectedUserIds.Any() || viewModel.DueDate != DateTime.Now.Date.AddDays(7))
            {
                ViewBag.DraftRestored = true;
            }

            return View(viewModel);
        }

        /// <summary>
        /// Step 3: Save Team Assignment and Deadline
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> TeamAssignment(TeamAssignmentViewModel model)
        {
            // Check if user is logged in
            if (HttpContext.Session.GetString("UserID").IsNullOrEmpty())
            {
                return View("~/Views/Shared/SessionTimeout.cshtml");
            }

            // Check if user is super admin
            var userRole = HttpContext.Session.GetString("RoleId");
            if (userRole != "100")
            {
                TempData["ErrorMessage"] = "Access denied.";
                return RedirectToAction("Index", "Home");
            }

            // Validate required fields
            if (model.DueDate == null)
            {
                TempData["ErrorMessage"] = "Please select a due date for the survey.";
                return View(model);
            }

            if (model.SelectedUserIds == null || model.SelectedUserIds.Count == 0)
            {
                TempData["ErrorMessage"] = "Please select at least one team member.";
                return View(model);
            }

            if (model.DueDate <= DateTime.Now)
            {
                TempData["ErrorMessage"] = "Due date must be in the future.";
                return View(model);
            }

            // Update comprehensive draft data with team assignment
            var existingDraftData = HttpContext.Session.GetString("DraftSurveyAssignment");
            var draftData = new Dictionary<string, object>();
            
            // Restore existing draft data if available
            if (!string.IsNullOrEmpty(existingDraftData))
            {
                try
                {
                    var existingDraft = JsonSerializer.Deserialize<Dictionary<string, object>>(existingDraftData);
                    if (existingDraft != null)
                    {
                        draftData = existingDraft;
                    }
                }
                catch (Exception)
                {
                    // Start fresh if existing data is corrupted
                }
            }

            // Update with team assignment data
            draftData["SelectedUserIds"] = JsonSerializer.Serialize(model.SelectedUserIds);
            draftData["DueDate"] = model.DueDate?.ToString("yyyy-MM-dd") ?? "";
            draftData["AssignmentId"] = model.AssignmentId;
            draftData["LastSaved"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            // Store updated draft data
            var updatedDraftJson = JsonSerializer.Serialize(draftData);
            HttpContext.Session.SetString("DraftSurveyAssignment", updatedDraftJson);

            // Also store team assignment data separately for backward compatibility
            var teamAssignmentData = new
            {
                SelectedUserIds = model.SelectedUserIds,
                DueDate = model.DueDate ?? DateTime.Now.AddDays(7),
                AssignmentId = model.AssignmentId
            };

            var teamDataJson = JsonSerializer.Serialize(teamAssignmentData);
            HttpContext.Session.SetString("TeamAssignmentData", teamDataJson);

            TempData["SuccessMessage"] = "Team assignment and deadline saved successfully!";
            return RedirectToAction("FinalizeAssignment", new { surveyId = model.AssignmentId });
        }

        /// <summary>
        /// Save Team Assignment as Draft (AJAX endpoint)
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveTeamAssignmentDraft(TeamAssignmentViewModel model, bool isDraft = false)
        {
            try
            {
                // Check if user is logged in
                if (HttpContext.Session.GetString("UserID").IsNullOrEmpty())
                {
                    return Json(new { success = false, message = "Session expired. Please log in again." });
                }

                // Update comprehensive draft data with team assignment
                var existingDraftData = HttpContext.Session.GetString("DraftSurveyAssignment");
                var draftData = new Dictionary<string, object>();
                
                // Restore existing draft data if available
                if (!string.IsNullOrEmpty(existingDraftData))
                {
                    try
                    {
                        var existingDraft = JsonSerializer.Deserialize<Dictionary<string, object>>(existingDraftData);
                        if (existingDraft != null)
                        {
                            draftData = existingDraft;
                        }
                    }
                    catch (Exception)
                    {
                        // Start fresh if existing data is corrupted
                    }
                }

                // Update with team assignment data
                draftData["SelectedUserIds"] = JsonSerializer.Serialize(model.SelectedUserIds ?? new List<string>());
                draftData["DueDate"] = model.DueDate?.ToString("yyyy-MM-dd") ?? "";
                draftData["AssignmentId"] = model.AssignmentId;
                draftData["IsDraft"] = true;
                draftData["LastSaved"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                // Store updated draft data
                var updatedDraftJson = JsonSerializer.Serialize(draftData);
                HttpContext.Session.SetString("DraftSurveyAssignment", updatedDraftJson);

                return Json(new { success = true, message = "Draft saved successfully!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error saving draft: {ex.Message}" });
            }
        }

        /// <summary>
        /// Helper method to validate Step 1 completion
        /// </summary>
        private async Task<(bool IsComplete, string Message)> ValidateStep1Complete(int assignmentId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(DBConnection.ConnectionString))
                {
                    await conn.OpenAsync();
                    using (SqlCommand cmd = new SqlCommand(@"
                        SELECT ImplementationTypeDeviceId 
                        FROM SurveyAssignments 
                        WHERE AssignmentId = @AssignmentId", conn))
                    {
                        cmd.Parameters.AddWithValue("@AssignmentId", assignmentId);
                        var result = await cmd.ExecuteScalarAsync();
                        bool isComplete = result != null && result != DBNull.Value;
                        return (isComplete, isComplete ? "Step 1 completed" : "Implementation Type not selected");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error validating Step 1: {ex.Message}");
                return (false, "Error validating Step 1");
            }
        }

        /// <summary>
        /// Helper method to validate Step 2 completion
        /// </summary>
        private async Task<(bool IsComplete, string Message)> ValidateStep2Complete(int assignmentId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(DBConnection.ConnectionString))
                {
                    await conn.OpenAsync();
                    using (SqlCommand cmd = new SqlCommand(@"
                        SELECT COUNT(*) 
                        FROM SurveyGeneralInfo 
                        WHERE AssignmentId = @AssignmentId 
                        AND ProjectName IS NOT NULL 
                        AND ProjectName != ''
                        AND SiteAddress IS NOT NULL 
                        AND SiteAddress != ''", conn))
                    {
                        cmd.Parameters.AddWithValue("@AssignmentId", assignmentId);
                        var count = (int)(await cmd.ExecuteScalarAsync() ?? 0);
                        bool isComplete = count > 0;
                        return (isComplete, isComplete ? "Step 2 completed" : "General Information not completed");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error validating Step 2: {ex.Message}");
                return (false, "Error validating Step 2");
            }
        }

        /// <summary>
        /// Step 3: Finalize Assignment - Review and validate all requirements before activation
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> FinalizeAssignment(int surveyId)
        {
            // Check if user is logged in
            if (HttpContext.Session.GetString("UserID").IsNullOrEmpty())
            {
                return View("~/Views/Shared/SessionTimeout.cshtml");
            }

            // Check if user is super admin
            var userRole = HttpContext.Session.GetString("RoleId");
            if (userRole != "100")
            {
                TempData["ErrorMessage"] = "Access denied.";
                return RedirectToAction("Index", "Home");
            }

            // Get all session data to validate completion
            var draftAssignmentJson = HttpContext.Session.GetString("DraftSurveyAssignment");
            var generalInfoJson = HttpContext.Session.GetString("GeneralInfoDraft");
            var teamDataJson = HttpContext.Session.GetString("TeamAssignmentDraft");
            var implementationTypeJson = HttpContext.Session.GetString("ImplementationType");

            if (string.IsNullOrEmpty(draftAssignmentJson))
            {
                TempData["ErrorMessage"] = "No draft assignment found. Please start the assignment process again.";
                return RedirectToAction("ImplementationType");
            }

            var completedRequirements = new List<string>();
            var missingRequirements = new List<string>();

            // Check completion of each step
            // Check implementation type from session or from draft data
            bool hasImplementationType = false;
            string selectedImplementationType = "";
            
            if (!string.IsNullOrEmpty(implementationTypeJson))
            {
                hasImplementationType = true;
                selectedImplementationType = implementationTypeJson;
            }
            else if (!string.IsNullOrEmpty(draftAssignmentJson))
            {
                try
                {
                    var draftData = JsonSerializer.Deserialize<Dictionary<string, object>>(draftAssignmentJson);
                    if (draftData != null && draftData.ContainsKey("ImplementationType"))
                    {
                        var implType = draftData["ImplementationType"]?.ToString();
                        if (!string.IsNullOrEmpty(implType))
                        {
                            hasImplementationType = true;
                            selectedImplementationType = implType;
                        }
                    }
                }
                catch { }
            }

            if (hasImplementationType)
                completedRequirements.Add($"✓ Implementation Type Selected: {selectedImplementationType}");
            else
                missingRequirements.Add("✗ Implementation Type Not Selected");

            if (!string.IsNullOrEmpty(generalInfoJson))
                completedRequirements.Add("✓ General Information Completed");
            else
            {
                // Also check if general info is in the main draft data
                bool hasGeneralInfo = false;
                if (!string.IsNullOrEmpty(draftAssignmentJson))
                {
                    try
                    {
                        var draftData = JsonSerializer.Deserialize<Dictionary<string, object>>(draftAssignmentJson);
                        if (draftData != null && 
                            (draftData.ContainsKey("SurveyTeamName") || 
                             draftData.ContainsKey("LocationSiteName") || 
                             draftData.ContainsKey("DateOfSurvey")))
                        {
                            hasGeneralInfo = true;
                        }
                    }
                    catch { }
                }
                
                if (hasGeneralInfo)
                    completedRequirements.Add("✓ General Information Completed");
                else
                    missingRequirements.Add("✗ General Information Not Completed");
            }

            if (!string.IsNullOrEmpty(teamDataJson))
                completedRequirements.Add("✓ Team Members Assigned");
            else
            {
                // Also check if team data is in the main draft data
                bool hasTeamData = false;
                if (!string.IsNullOrEmpty(draftAssignmentJson))
                {
                    try
                    {
                        var draftData = JsonSerializer.Deserialize<Dictionary<string, object>>(draftAssignmentJson);
                        if (draftData != null && 
                            (draftData.ContainsKey("SelectedUserIds") || 
                             draftData.ContainsKey("DueDate")))
                        {
                            hasTeamData = true;
                        }
                    }
                    catch { }
                }
                
                if (hasTeamData)
                    completedRequirements.Add("✓ Team Members Assigned");
                else
                    missingRequirements.Add("✗ Team Members Not Assigned");
            }

            var isReady = missingRequirements.Count == 0;

            // Create view model for finalization
            var viewModel = new FinalizeAssignmentViewModel
            {
                AssignmentId = surveyId,
                SurveyNumber = $"SURVEY-{surveyId}",
                AssignedDate = DateTime.Now,
                AssignmentStatus = "Draft",
                CompletedSteps = completedRequirements.Count,
                TotalSteps = 3,
                TeamMemberCount = 0, // Will be set from session data
                IsReadyForAssignment = isReady,
                ValidationMessage = isReady ? "All requirements completed. Ready to finalize assignment." : "Please complete all required steps.",
                CompletedRequirements = completedRequirements,
                MissingRequirements = missingRequirements,
                ImplementationType = selectedImplementationType ?? "Not Selected",
                ProjectName = "Draft Project",
                SiteAddress = "To Be Configured",
                TeamMemberNames = new List<string>()
            };

            return View(viewModel);
        }

        /// <summary>
        /// Finalize and activate the survey assignment with strict validation
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> FinalizeAssignment(FinalizeAssignmentViewModel model)
        {
            // Check if user is logged in
            if (HttpContext.Session.GetString("UserID").IsNullOrEmpty())
            {
                return View("~/Views/Shared/SessionTimeout.cshtml");
            }

            // Check if user is super admin
            var userRole = HttpContext.Session.GetString("RoleId");
            if (userRole != "100")
            {
                TempData["ErrorMessage"] = "Access denied.";
                return RedirectToAction("Index", "Home");
            }

            // Get all session data to create the final assignment
            var draftAssignmentJson = HttpContext.Session.GetString("DraftSurveyAssignment");
            var generalInfoJson = HttpContext.Session.GetString("GeneralInfoDraft");
            var teamDataJson = HttpContext.Session.GetString("TeamAssignmentDraft");
            var implementationTypeString = HttpContext.Session.GetString("ImplementationType");

            // Check for implementation type in session or draft data
            bool hasImplementationType = false;
            if (!string.IsNullOrEmpty(implementationTypeString))
            {
                hasImplementationType = true;
            }
            else if (!string.IsNullOrEmpty(draftAssignmentJson))
            {
                try
                {
                    var draftData = JsonSerializer.Deserialize<Dictionary<string, object>>(draftAssignmentJson);
                    if (draftData != null && draftData.ContainsKey("ImplementationType"))
                    {
                        var implType = draftData["ImplementationType"]?.ToString();
                        hasImplementationType = !string.IsNullOrEmpty(implType);
                    }
                }
                catch { }
            }

            // Validate all required data is present
            if (string.IsNullOrEmpty(draftAssignmentJson) || !hasImplementationType)
            {
                TempData["ErrorMessage"] = "Missing required data. Please complete all steps.";
                return RedirectToAction("FinalizeAssignment", new { surveyId = model.AssignmentId });
            }

            try
            {
                // Deserialize session data
                var draftAssignment = JsonSerializer.Deserialize<CreateSurveyAssignmentModel>(draftAssignmentJson);
                
                SurveyGeneralInfoViewModel? generalInfo = null;
                if (!string.IsNullOrEmpty(generalInfoJson))
                {
                    generalInfo = JsonSerializer.Deserialize<SurveyGeneralInfoViewModel>(generalInfoJson);
                }

                if (draftAssignment == null)
                {
                    TempData["ErrorMessage"] = "Invalid session data. Please start the assignment process again.";
                    return RedirectToAction("ImplementationType");
                }

                // Step 1: Create a new survey first
                var userId = HttpContext.Session.GetString("UserID") ?? "";
                var surveyResult = await _surveyTracking.CreateOrGetSurveyAsync(userId);
                
                if (surveyResult.SurveyId <= 0)
                {
                    TempData["ErrorMessage"] = "Failed to create survey. Please try again.";
                    return RedirectToAction("FinalizeAssignment", new { surveyId = model.AssignmentId });
                }

                // Step 2: Update the draft assignment with the new survey ID
                draftAssignment.SurveyId = surveyResult.SurveyId;

                // Step 3: Create the assignment in database
                var result = await _surveyAssignment.CreateAssignmentAsync(draftAssignment);
                
                if (result.Success && result.AssignmentId > 0)
                {
                    var assignmentId = result.AssignmentId;
                    
                    // Save implementation type from session or draft data
                    string? implementationType = implementationTypeString;
                    if (string.IsNullOrEmpty(implementationType) && !string.IsNullOrEmpty(draftAssignmentJson))
                    {
                        try
                        {
                            var draftData = JsonSerializer.Deserialize<Dictionary<string, object>>(draftAssignmentJson);
                            implementationType = draftData?["ImplementationType"]?.ToString();
                        }
                        catch { }
                    }
                    
                    if (!string.IsNullOrEmpty(implementationType))
                    {
                        // For now, save as implementation type 1 since the API expects an integer
                        // This should be updated to properly map implementation type strings to IDs
                        await _surveyAssignment.SaveImplementationTypeAsync(assignmentId, 1);
                    }
                    
                    // Save general info if available
                    if (generalInfo != null)
                    {
                        generalInfo.AssignmentId = assignmentId;
                        await _surveyAssignment.SaveGeneralInfoAsync(generalInfo);
                    }
                    
                    // Save team assignment if available
                    if (!string.IsNullOrEmpty(teamDataJson))
                    {
                        var teamAssignmentData = JsonSerializer.Deserialize<Dictionary<string, object>>(teamDataJson);
                        if (teamAssignmentData != null && 
                            teamAssignmentData.ContainsKey("SelectedUserIds") && 
                            teamAssignmentData.ContainsKey("DueDate"))
                        {
                            var selectedUserIdsJson = teamAssignmentData["SelectedUserIds"].ToString();
                            var dueDateStr = teamAssignmentData["DueDate"].ToString();
                            
                            if (!string.IsNullOrEmpty(selectedUserIdsJson) && !string.IsNullOrEmpty(dueDateStr))
                            {
                                var selectedUserIds = JsonSerializer.Deserialize<List<int>>(selectedUserIdsJson);
                                var dueDate = DateTime.Parse(dueDateStr);
                                
                                if (selectedUserIds != null)
                                {
                                    // Convert List<int> to List<string> for the API
                                    var userIdStrings = selectedUserIds.Select(id => id.ToString()).ToList();
                                    await _surveyAssignment.SaveTeamAssignmentAndDeadlineAsync(assignmentId, userIdStrings, dueDate);
                                }
                            }
                        }
                    }
                    
                    // Clear session data after successful creation
                    HttpContext.Session.Remove("DraftSurveyAssignment");
                    HttpContext.Session.Remove("GeneralInfoDraft");
                    HttpContext.Session.Remove("TeamAssignmentDraft");
                    HttpContext.Session.Remove("ImplementationType");
                    HttpContext.Session.Remove("ImplementationDescription");

                    TempData["SuccessMessage"] = $"Survey assignment created successfully! Survey Number: {surveyResult.SurveyNumber}, Assignment ID: {assignmentId}";
                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["ErrorMessage"] = $"Failed to create the assignment: {result.Message}";
                    return RedirectToAction("FinalizeAssignment", new { surveyId = model.AssignmentId });
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error creating assignment: {ex.Message}";
                return RedirectToAction("FinalizeAssignment", new { surveyId = model.AssignmentId });
            }
        }

        /// <summary>
        /// View assigned surveys (for team members)
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> MyAssignments()
        {
            // Check if user is logged in
            if (HttpContext.Session.GetString("UserID").IsNullOrEmpty())
            {
                return View("~/Views/Shared/SessionTimeout.cshtml");
            }

            var userId = HttpContext.Session.GetString("UserID") ?? "";
            var userRole = HttpContext.Session.GetString("RoleId") ?? "";

            var viewModel = new SurveyAssignmentsViewModel
            {
                Assignments = await _surveyAssignment.GetAssignmentsAsync(userId, userRole, null),
                CurrentUserId = userId,
                CurrentUserRole = userRole,
                IsSuperAdmin = userRole == "100"
            };

            return View(viewModel);
        }

        /// <summary>
        /// Update assignment status
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int assignmentId, string status, string? notes)
        {
            // Check if user is logged in
            if (HttpContext.Session.GetString("UserID").IsNullOrEmpty())
            {
                return Json(new { success = false, message = "Session expired" });
            }

            var success = await _surveyAssignment.UpdateAssignmentStatusAsync(assignmentId, status, notes);

            if (success)
            {
                return Json(new { success = true, message = "Status updated successfully" });
            }
            else
            {
                return Json(new { success = false, message = "Failed to update status" });
            }
        }

        /// <summary>
        /// View assignment details with CRUD options
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> ViewAssignment(int assignmentId)
        {
            // Check if user is logged in
            if (HttpContext.Session.GetString("UserID").IsNullOrEmpty())
            {
                return View("~/Views/Shared/SessionTimeout.cshtml");
            }

            var userId = HttpContext.Session.GetString("UserID") ?? "";
            var userRole = HttpContext.Session.GetString("RoleId") ?? "";

            // Get assignment details
            var assignments = await _surveyAssignment.GetAssignmentsAsync(userId, userRole);
            var assignment = assignments.FirstOrDefault(a => a.AssignmentId == assignmentId);

            if (assignment == null)
            {
                TempData["ErrorMessage"] = "Assignment not found or you don't have permission to view it.";
                return RedirectToAction("Index");
            }

            // Check permissions
            bool canEdit = userRole == "100" || assignment.AssignedBy == userId; // Super admin or assignment creator
            bool canCancel = userRole == "100" || assignment.AssignedBy == userId; // Super admin or assignment creator

            ViewBag.CanEdit = canEdit;
            ViewBag.CanCancel = canCancel;
            ViewBag.CurrentUserId = userId;

            return View(assignment);
        }

        /// <summary>
        /// Edit assignment - GET
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> EditAssignment(int assignmentId)
        {
            // Check if user is logged in
            if (HttpContext.Session.GetString("UserID").IsNullOrEmpty())
            {
                return View("~/Views/Shared/SessionTimeout.cshtml");
            }

            var userId = HttpContext.Session.GetString("UserID") ?? "";
            var userRole = HttpContext.Session.GetString("RoleId") ?? "";

            // Get assignment details
            var assignments = await _surveyAssignment.GetAssignmentsAsync(userId, userRole);
            var assignment = assignments.FirstOrDefault(a => a.AssignmentId == assignmentId);

            if (assignment == null)
            {
                TempData["ErrorMessage"] = "Assignment not found or you don't have permission to edit it.";
                return RedirectToAction("Index");
            }

            // Check permissions - only super admin or assignment creator can edit
            if (userRole != "100" && assignment.AssignedBy != userId)
            {
                TempData["ErrorMessage"] = "You don't have permission to edit this assignment.";
                return RedirectToAction("ViewAssignment", new { assignmentId });
            }

            // Get available users for team member updates
            var availableUsers = await _surveyAssignment.GetActiveUsersForTeamAsync();

            var viewModel = new EditAssignmentViewModel
            {
                AssignmentId = assignment.AssignmentId,
                SurveyId = assignment.SurveyId,
                SurveyNumber = assignment.SurveyNumber,
                DueDate = assignment.DueDate,
                Priority = assignment.Priority,
                Notes = assignment.Notes,
                AssignmentStatus = assignment.AssignmentStatus,
                TeamMembers = assignment.TeamMembers.Select(tm => new EditTeamMemberModel
                {
                    UserId = tm.UserId,
                    UserName = tm.UserName,
                    UserRole = tm.UserRole,
                    IsSelected = true
                }).ToList(),
                AvailableUsers = availableUsers
            };

            return View(viewModel);
        }

        /// <summary>
        /// Edit assignment - POST
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditAssignment(EditAssignmentViewModel model)
        {
            // Check if user is logged in
            if (HttpContext.Session.GetString("UserID").IsNullOrEmpty())
            {
                return View("~/Views/Shared/SessionTimeout.cshtml");
            }

            var userId = HttpContext.Session.GetString("UserID") ?? "";
            var userRole = HttpContext.Session.GetString("RoleId") ?? "";

            // Check permissions
            var assignments = await _surveyAssignment.GetAssignmentsAsync(userId, userRole);
            var assignment = assignments.FirstOrDefault(a => a.AssignmentId == model.AssignmentId);

            if (assignment == null || (userRole != "100" && assignment.AssignedBy != userId))
            {
                TempData["ErrorMessage"] = "You don't have permission to edit this assignment.";
                return RedirectToAction("Index");
            }

            if (!ModelState.IsValid)
            {
                // Reload available users
                model.AvailableUsers = await _surveyAssignment.GetActiveUsersForTeamAsync();
                return View(model);
            }

            try
            {
                // Update assignment details using repository method
                var success = await UpdateAssignmentDetails(model);

                if (success)
                {
                    TempData["SuccessMessage"] = "Assignment updated successfully!";
                    return RedirectToAction("ViewAssignment", new { assignmentId = model.AssignmentId });
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to update assignment. Please try again.";
                    model.AvailableUsers = await _surveyAssignment.GetActiveUsersForTeamAsync();
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error updating assignment: {ex.Message}";
                model.AvailableUsers = await _surveyAssignment.GetActiveUsersForTeamAsync();
                return View(model);
            }
        }

        /// <summary>
        /// Cancel assignment (sets status to Cancelled but keeps records)
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelAssignment(int assignmentId, string? cancelReason)
        {
            // Check if user is logged in
            if (HttpContext.Session.GetString("UserID").IsNullOrEmpty())
            {
                return Json(new { success = false, message = "Session expired" });
            }

            var userId = HttpContext.Session.GetString("UserID") ?? "";
            var userRole = HttpContext.Session.GetString("RoleId") ?? "";

            // Get assignment details to check permissions
            var assignments = await _surveyAssignment.GetAssignmentsAsync(userId, userRole);
            var assignment = assignments.FirstOrDefault(a => a.AssignmentId == assignmentId);

            if (assignment == null)
            {
                return Json(new { success = false, message = "Assignment not found" });
            }

            // Check permissions - only super admin or assignment creator can cancel
            if (userRole != "100" && assignment.AssignedBy != userId)
            {
                return Json(new { success = false, message = "You don't have permission to cancel this assignment" });
            }

            // Prevent canceling already completed assignments
            if (assignment.AssignmentStatus == "Completed")
            {
                return Json(new { success = false, message = "Cannot cancel a completed assignment" });
            }

            try
            {
                var notes = string.IsNullOrEmpty(cancelReason) ? "Assignment cancelled" : $"Assignment cancelled: {cancelReason}";
                var success = await _surveyAssignment.UpdateAssignmentStatusAsync(assignmentId, "Cancelled", notes);

                if (success)
                {
                    return Json(new { success = true, message = "Assignment cancelled successfully" });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to cancel assignment" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        /// <summary>
        /// Helper method to update assignment details
        /// </summary>
        private async Task<bool> UpdateAssignmentDetails(EditAssignmentViewModel model)
        {
            try
            {
                // Use the new comprehensive update method
                var success = await _surveyAssignment.UpdateAssignmentDetailsAsync(model);
                return success;
            }
            catch (Exception ex)
            {
                // Log the exception with more details
                Console.WriteLine($"Error updating assignment {model.AssignmentId}: {ex.Message}");
                Console.WriteLine($"Model details - Priority: {model.Priority}, Status: {model.AssignmentStatus}, DueDate: {model.DueDate}, Notes: {model.Notes}");
                Console.WriteLine($"Selected team members: {string.Join(", ", model.SelectedTeamMembers ?? new List<string>())}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                
                // Store error in TempData for user feedback
                TempData["ErrorMessage"] = $"Update failed: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// Delete assignment and associated survey - Only accessible by assignment creator or super admin
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAssignment(int assignmentId)
        {
            try
            {
                // Check if user is logged in
                if (HttpContext.Session.GetString("UserID").IsNullOrEmpty())
                {
                    return Json(new { success = false, message = "Session expired. Please login again." });
                }

                var userId = HttpContext.Session.GetString("UserID") ?? "";
                var userRole = HttpContext.Session.GetString("RoleId") ?? "";
                bool isSuperAdmin = userRole == "100";

                // Get assignment details to check permissions and get survey ID
                var assignments = await _surveyAssignment.GetAssignmentsAsync(userId, userRole);
                var assignment = assignments.FirstOrDefault(a => a.AssignmentId == assignmentId);

                if (assignment == null)
                {
                    return Json(new { success = false, message = "Assignment not found." });
                }

                // Check permissions - only assignment creator or super admin can delete
                bool canDelete = isSuperAdmin || assignment.AssignedBy == userId;
                if (!canDelete)
                {
                    return Json(new { success = false, message = "Access denied. You can only delete assignments you created." });
                }

                // Use direct SQL to delete the assignment and associated survey
                using (var connection = new SqlConnection(DBConnection.ConnectionString))
                {
                    await connection.OpenAsync();
                    
                    using (var transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            // Delete related records in proper order (maintain referential integrity)
                            string[] deleteQueries = {
                                "DELETE FROM SurveyAssignmentTeamMembers WHERE AssignmentId = @AssignmentId",
                                "DELETE FROM SurveyTeamMembers WHERE AssignmentId = @AssignmentId",
                                "DELETE FROM SurveyGeneralInfo WHERE SurveyId = @SurveyId",
                                "DELETE FROM SurveyImplementationType WHERE SurveyId = @SurveyId",
                                "DELETE FROM SurveyAssignments WHERE Id = @AssignmentId",
                                "DELETE FROM Surveys WHERE Id = @SurveyId"
                            };

                            foreach (var query in deleteQueries)
                            {
                                using (var deleteCmd = new SqlCommand(query, connection, transaction))
                                {
                                    deleteCmd.Parameters.AddWithValue("@AssignmentId", assignmentId);
                                    deleteCmd.Parameters.AddWithValue("@SurveyId", assignment.SurveyId);
                                    await deleteCmd.ExecuteNonQueryAsync();
                                }
                            }

                            transaction.Commit();

                            return Json(new { 
                                success = true, 
                                message = $"Assignment and survey {assignment.SurveyNumber} have been deleted successfully." 
                            });
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            return Json(new { 
                                success = false, 
                                message = $"Error deleting assignment and survey: {ex.Message}" 
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        /// <summary>
        /// Delete entire survey - Only accessible by survey creator or super admin
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteSurvey(int surveyId)
        {
            try
            {
                // Check if user is logged in
                if (HttpContext.Session.GetString("UserID").IsNullOrEmpty())
                {
                    return Json(new { success = false, message = "Session expired. Please login again." });
                }

                var userId = HttpContext.Session.GetString("UserID") ?? "";
                var userRole = HttpContext.Session.GetString("RoleId") ?? "";
                bool isSuperAdmin = userRole == "100";

                // Get survey details to check ownership and status
                var survey = await _surveyAssignment.GetSurveyDetailsAsync(surveyId, userId, userRole);
                if (survey == null)
                {
                    return Json(new { success = false, message = "Survey not found." });
                }

                // Check permissions - only survey creator or super admin can delete
                bool canDelete = isSuperAdmin || survey.CreatedBy == userId;
                if (!canDelete)
                {
                    return Json(new { success = false, message = "Access denied. You can only delete surveys you created." });
                }

                // Use direct SQL to delete the survey
                using (var connection = new SqlConnection(DBConnection.ConnectionString))
                {
                    await connection.OpenAsync();
                    
                    using (var transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            // First check if there are any active assignments
                            string checkAssignmentsQuery = @"
                                SELECT COUNT(*) FROM SurveyAssignments 
                                WHERE SurveyId = @SurveyId 
                                AND AssignmentStatus NOT IN ('Cancelled', 'Completed')";
                            
                            using (var checkCmd = new SqlCommand(checkAssignmentsQuery, connection, transaction))
                            {
                                checkCmd.Parameters.AddWithValue("@SurveyId", surveyId);
                                var result = await checkCmd.ExecuteScalarAsync();
                                var activeCount = result != null ? Convert.ToInt32(result) : 0;
                                
                                if (activeCount > 0)
                                {
                                    return Json(new { 
                                        success = false, 
                                        message = "Cannot delete survey with active assignments. Please cancel all assignments first." 
                                    });
                                }
                            }

                            // Delete related records first (maintain referential integrity)
                            string[] deleteQueries = {
                                "DELETE FROM SurveyAssignmentTeamMembers WHERE AssignmentId IN (SELECT Id FROM SurveyAssignments WHERE SurveyId = @SurveyId)",
                                "DELETE FROM SurveyGeneralInfo WHERE SurveyId = @SurveyId",
                                "DELETE FROM SurveyImplementationType WHERE SurveyId = @SurveyId", 
                                "DELETE FROM SurveyAssignments WHERE SurveyId = @SurveyId",
                                "DELETE FROM Surveys WHERE Id = @SurveyId"
                            };

                            foreach (var query in deleteQueries)
                            {
                                using (var deleteCmd = new SqlCommand(query, connection, transaction))
                                {
                                    deleteCmd.Parameters.AddWithValue("@SurveyId", surveyId);
                                    await deleteCmd.ExecuteNonQueryAsync();
                                }
                            }

                            transaction.Commit();

                            return Json(new { 
                                success = true, 
                                message = $"Survey {survey.SurveyNumber} has been deleted successfully." 
                            });
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            return Json(new { success = false, message = $"Error deleting survey: {ex.Message}" });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error deleting survey: {ex.Message}" });
            }
        }
    }
}
