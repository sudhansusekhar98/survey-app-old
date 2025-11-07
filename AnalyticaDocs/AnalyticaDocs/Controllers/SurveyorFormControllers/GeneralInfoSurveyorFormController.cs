using AnalyticaDocs.Models.SurveyorFormModels;
using AnalyticaDocs.Repository;
using AnalyticaDocs.Repo;
using AnalyticaDocs.Services;
using AnalyticaDocs.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace AnalyticaDocs.Controllers.SurveyorFormControllers
{
    public class GeneralInfoSurveyorController : BaseSurveyController
    {
        private readonly ISurveyTracking _surveyTracking;

        public GeneralInfoSurveyorController(
            ISurveyDraftService draftService,
            ICommonUtil commonUtil,
            IWebHostEnvironment webHostEnvironment,
            ISurveyTracking surveyTracking) 
            : base(draftService, commonUtil, webHostEnvironment)
        {
            _surveyTracking = surveyTracking;
        }
        
        [HttpGet]
        public async Task<IActionResult> GeneralInfoSurveyorForm()
        {
            var result = _commonUtil.CheckAuthorization(this, "101", "102", "103");
            if (result != null) return result;

            // Check if Implementation Type has been selected
            var selectedImplementationType = HttpContext.Session.GetString("SelectedImplementationType");
            if (string.IsNullOrEmpty(selectedImplementationType))
            {
                TempData["ErrorMessage"] = "Please select an Implementation Type first before proceeding to General Information.";
                return RedirectToAction("Index", "ImplementationType");
            }

            var userId = GetCurrentUserId();
            
            // If user is Anonymous, try to get a proper user ID from session or set a default
            if (userId == "Anonymous")
            {
                // Try common session keys for user ID
                var sessionUserId = HttpContext.Session.GetString("UserID") ?? 
                                  HttpContext.Session.GetString("UserId") ?? 
                                  HttpContext.Session.GetString("USER_ID");
                
                if (!string.IsNullOrEmpty(sessionUserId))
                {
                    userId = sessionUserId;
                }
                else
                {
                    // Set a default user for testing - in production, this should redirect to login
                    userId = "10002";
                    
                    // Set all possible session keys to ensure consistency
                    HttpContext.Session.SetString("UserID", userId);
                    HttpContext.Session.SetString("UserId", userId);
                    HttpContext.Session.SetString("USER_ID", userId);
                    HttpContext.Session.SetString("UserName", "Test User");
                    HttpContext.Session.SetString("RoleId", "100"); // Super Admin role to see all surveys
                    
                    TempData["WarningMessage"] = "Using default user for testing. Please log in properly.";
                }
            }
            else
            {
                // Ensure session is set for existing user
                HttpContext.Session.SetString("UserID", userId);
                HttpContext.Session.SetString("UserId", userId);
                HttpContext.Session.SetString("USER_ID", userId);
                if (string.IsNullOrEmpty(HttpContext.Session.GetString("RoleId")))
                {
                    HttpContext.Session.SetString("RoleId", "100"); // Super Admin role to see all surveys
                }
            }
            
            // Check if Implementation Type has been selected
            if (string.IsNullOrEmpty(selectedImplementationType))
            {
                TempData["ErrorMessage"] = "Please select an Implementation Type first before proceeding to General Information.";
                return RedirectToAction("Index", "ImplementationType");
            }
            
            var surveyId = GetCurrentSurveyId();

            // Note: Survey is not created yet - it will be created when this form is submitted
            // Show a message that survey will be created after completion
            if (surveyId <= 0)
            {
                TempData["InfoMessage"] = $"Selected Implementation Type: {selectedImplementationType}. Complete this form to create your survey.";
            }

            // Now we should have a valid survey ID, try to load existing draft data
            GeneralInfoSurveyorFormModel? existingModel = null;
            
            try 
            {
                if (surveyId > 0)
                {
                    var pageName = GetPageName();
                    
                    // Add debugging info
                    TempData["DebugInfo"] = $"Loading draft - SurveyId: {surveyId}, UserId: {userId}, PageName: {pageName}";
                    
                    existingModel = await LoadDraftAsync<GeneralInfoSurveyorFormModel>();
                    
                    if (existingModel != null)
                    {
                        TempData["InfoMessage"] = "Draft data loaded successfully!";
                    }
                    else
                    {
                        TempData["InfoMessage"] = "No previous draft found. Starting fresh.";
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["WarningMessage"] = $"Could not load draft data: {ex.Message}";
            }
            
            var model = existingModel ?? new GeneralInfoSurveyorFormModel
            {
                SurveyId = surveyId,
                DateOfSurvey = DateTime.Now
            };

            // Ensure basic model properties are set
            model.CreatedBy = userId;
            model.ModifiedBy = userId;
            model.CreatedDate = DateTime.Now;
            model.ModifiedDate = DateTime.Now;

            // Show selected implementation type in the view
            ViewBag.SelectedImplementationType = selectedImplementationType;
            ViewBag.ShowImplementationTypeInfo = true;

            return View("~/Views/SurveyorForm/GeneralInfoSurveyorForm.cshtml", model);
        }

        [HttpPost]
        public async Task<IActionResult> GeneralInfoSurveyorForm(GeneralInfoSurveyorFormModel model)
        {
            var result = _commonUtil.CheckAuthorization(this, "101", "102", "103");
            if (result != null) return result;

            try
            {
                var userId = GetCurrentUserId();

                // Ensure session is properly set
                if (userId != "Anonymous" && !string.IsNullOrEmpty(userId))
                {
                    HttpContext.Session.SetString("UserID", userId);
                    HttpContext.Session.SetString("UserId", userId);
                    HttpContext.Session.SetString("USER_ID", userId);
                    if (string.IsNullOrEmpty(HttpContext.Session.GetString("RoleId")))
                    {
                        HttpContext.Session.SetString("RoleId", "100"); // Super Admin role
                    }
                }

                // Check if Implementation Type has been selected
                var selectedImplementationType = HttpContext.Session.GetString("SelectedImplementationType");
                if (string.IsNullOrEmpty(selectedImplementationType))
                {
                    return Json(new { success = false, message = "Please select an Implementation Type first." });
                }

                // NOW CREATE THE SURVEY - both foundational steps are complete
                var (surveyId, surveyNumber) = await _surveyTracking.CreateNewSurvey(userId);
                
                if (surveyId <= 0)
                {
                    return Json(new { success = false, message = "Failed to create survey. Please try again." });
                }

                // Set survey ID in session and model
                HttpContext.Session.SetInt32("CurrentSurveyId", surveyId);
                HttpContext.Session.SetString("CurrentSurveyNumber", surveyNumber);
                model.SurveyId = surveyId;
                model.ModifiedDate = DateTime.Now;
                model.ModifiedBy = userId;

                // Save Implementation Type data first (Step 1)
                var implementationTypeData = JsonSerializer.Serialize(new 
                { 
                    ImplementationType = selectedImplementationType,
                    Description = HttpContext.Session.GetString("ImplementationTypeDescription") ?? "",
                    SavedAt = DateTime.Now
                });
                await _surveyTracking.UpdateSurveyStepAsync(surveyId, 1, "Implementation Type", implementationTypeData);

                // Save as draft for General Info
                var draftSaved = await SaveDraftAsync(model);
                if (!draftSaved)
                {
                    return Json(new { success = false, message = "Failed to save draft data." });
                }

                // Mark page as completed
                await MarkPageCompletedAsync();

                // Save General Info to survey tracking (Step 2)
                var formData = JsonSerializer.Serialize(new
                {
                    // Project Information
                    ProjectName = model.ProjectName,
                    ClientContactName = model.ClientContactName,
                    ClientContactNumber = model.ClientContactNumber,
                    ClientEmail = model.ClientEmail,
                    ProjectReferenceNumber = model.ProjectReferenceNumber,
                    
                    // Survey Information
                    DateOfSurvey = model.DateOfSurvey,
                    SurveyTeamName = model.SurveyTeamName,
                    SurveyTeamContact = model.SurveyTeamContact,
                    ImplementationAgencyName = model.ImplementationAgencyName,
                    
                    // Location Information
                    LocationSiteName = model.LocationSiteName,
                    CityDistrict = model.CityDistrict,
                    ZoneSectorWardNumber = model.ZoneSectorWardNumber,
                    Latitude = model.Latitude,
                    Longitude = model.Longitude,
                    
                    // Additional Information
                    ScopeOfWork = model.ScopeOfWork,
                    MapMarking = model.MapMarking,
                    SavedAt = DateTime.Now
                });

                // Update survey step 2 (General Information)
                await _surveyTracking.UpdateSurveyStepAsync(surveyId, 2, "General Information", formData);
                
                // Update survey status to "In Progress" since we now have substantial data
                await UpdateSurveyStatusAsync(surveyId, "In Progress");
                
                // Clear Implementation Type from session since it's now saved
                HttpContext.Session.Remove("SelectedImplementationType");
                HttpContext.Session.Remove("ImplementationTypeDescription");
                
                // Log form submission
                await _draftService.LogActionAsync(surveyId, "Survey Created", 
                    $"Survey {surveyNumber} created successfully with Implementation Type: {selectedImplementationType}", 
                    userId, GetClientIpAddress(), GetUserAgent());
                
                return Json(new 
                { 
                    success = true, 
                    message = $"Survey {surveyNumber} created successfully! Both Implementation Type and General Information have been saved. You can now continue to the next section.",
                    surveyId = surveyId,
                    surveyNumber = surveyNumber,
                    nextPage = GetNextPageUrl()
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error creating survey: {ex.Message}" });
            }
        }

        /// <summary>
        /// Get the URL for the next page in the survey workflow
        /// </summary>
        private string GetNextPageUrl()
        {
            var surveyId = GetCurrentSurveyId();
            return $"/DeviceModules?surveyId={surveyId}";
        }

        [HttpPost]
        public async Task<IActionResult> ClearGps()
        {
            try
            {
                var surveyId = GetCurrentSurveyId();
                var userId = GetCurrentUserId();

                if (surveyId <= 0)
                {
                    return Json(new { success = false, message = "No valid survey session found." });
                }

                // Try to load existing draft
                var existingModel = await LoadDraftAsync<GeneralInfoSurveyorFormModel>();
                if (existingModel != null)
                {
                    // Clear GPS data
                    existingModel.Latitude = string.Empty;
                    existingModel.Longitude = string.Empty;
                    existingModel.MapMarking = string.Empty;
                    existingModel.GpsMessage = "";
                    existingModel.GpsMessageColor = "";
                    existingModel.ModifiedDate = DateTime.Now;
                    existingModel.ModifiedBy = userId;

                    // Save updated draft
                    var saved = await SaveDraftAsync(existingModel);
                    if (saved)
                    {
                        await LogActionAsync("GPS Cleared", "GPS coordinates cleared from form");
                        return Json(new { success = true, message = "GPS coordinates cleared successfully." });
                    }
                }

                return Json(new { success = false, message = "Could not clear GPS data." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error clearing GPS: {ex.Message}" });
            }
        }

        /// <summary>
        /// Update survey status
        /// </summary>
        private async Task UpdateSurveyStatusAsync(int surveyId, string status)
        {
            try
            {
                using (var connection = new Microsoft.Data.SqlClient.SqlConnection(GetConnectionString()))
                {
                    await connection.OpenAsync();
                    using (var command = new Microsoft.Data.SqlClient.SqlCommand(
                        "UPDATE Surveys SET Status = @Status, LastModifiedDate = GETDATE() WHERE Id = @SurveyId", 
                        connection))
                    {
                        command.Parameters.AddWithValue("@Status", status);
                        command.Parameters.AddWithValue("@SurveyId", surveyId);
                        await command.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                // Log error but don't throw to avoid breaking the main flow
                Console.WriteLine($"Failed to update survey status: {ex.Message}");
            }
        }

        /// <summary>
        /// Get connection string
        /// </summary>
        private string GetConnectionString()
        {
            return "Data Source=(Local);UID=adminrole;Password=@dminr0le;Initial Catalog=VLAccess;Connect Timeout=360000;TrustServerCertificate=True";
        }
    }
}