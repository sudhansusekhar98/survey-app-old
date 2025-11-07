using Microsoft.AspNetCore.Mvc;
using AnalyticaDocs.Services;
using AnalyticaDocs.Repository;
using System.Text.Json;

namespace AnalyticaDocs.Controllers.SurveyorFormControllers
{
    public abstract class BaseSurveyController : Controller
    {
        protected readonly ISurveyDraftService _draftService;
        protected readonly ICommonUtil _commonUtil;
        protected readonly IWebHostEnvironment _webHostEnvironment;

        protected BaseSurveyController(
            ISurveyDraftService draftService,
            ICommonUtil commonUtil,
            IWebHostEnvironment webHostEnvironment)
        {
            _draftService = draftService;
            _commonUtil = commonUtil;
            _webHostEnvironment = webHostEnvironment;
        }

        /// <summary>
        /// Get the current survey ID from session or query parameters
        /// </summary>
        protected int GetCurrentSurveyId()
        {
            // Try to get from query parameters first
            if (int.TryParse(Request.Query["surveyId"], out int surveyId) && surveyId > 0)
            {
                HttpContext.Session.SetInt32("CurrentSurveyId", surveyId);
                return surveyId;
            }

            // Try to get from session
            var sessionSurveyId = HttpContext.Session.GetInt32("CurrentSurveyId");
            if (sessionSurveyId.HasValue && sessionSurveyId.Value > 0)
            {
                return sessionSurveyId.Value;
            }

            // Return 0 if no survey exists - this will trigger survey creation
            return 0;
        }

        /// <summary>
        /// Get the current user ID from session
        /// </summary>
        protected string GetCurrentUserId()
        {
            return HttpContext.Session.GetString("UserID") ?? "Anonymous";
        }

        /// <summary>
        /// Get the page name for the current controller
        /// </summary>
        protected virtual string GetPageName()
        {
            var controllerName = ControllerContext.ActionDescriptor.ControllerName;
            return controllerName.Replace("Controller", "");
        }

        /// <summary>
        /// Create a new survey and return its ID
        /// </summary>
        protected virtual int CreateNewSurvey()
        {
            try
            {
                // This would typically call a survey service to create a new survey
                // For now, we'll generate a temporary ID and store it in session
                var newSurveyId = new Random().Next(10000, 99999);
                HttpContext.Session.SetInt32("CurrentSurveyId", newSurveyId);
                
                // Log the survey creation
                _draftService.LogActionAsync(newSurveyId, "Survey Created", 
                    "New survey started", GetCurrentUserId(), GetClientIpAddress(), GetUserAgent());
                
                return newSurveyId;
            }
            catch
            {
                return 1; // Default fallback
            }
        }

        /// <summary>
        /// Load draft data for the current page
        /// </summary>
        protected async Task<T?> LoadDraftAsync<T>() where T : class
        {
            var surveyId = GetCurrentSurveyId();
            var userId = GetCurrentUserId();
            var pageName = GetPageName();

            // Don't try to load drafts if no valid survey exists
            if (surveyId <= 0)
            {
                return null;
            }

            // Don't try to load drafts for Anonymous users unless they have a session
            if (userId == "Anonymous")
            {
                return null;
            }

            return await _draftService.LoadDraftAsync<T>(surveyId, pageName, userId);
        }

        /// <summary>
        /// Save draft data for the current page
        /// </summary>
        protected async Task<bool> SaveDraftAsync<T>(T model) where T : class
        {
            var surveyId = GetCurrentSurveyId();
            var userId = GetCurrentUserId();
            var pageName = GetPageName();

            // Don't save drafts if no valid survey exists
            if (surveyId <= 0)
            {
                return false;
            }

            // Don't save drafts for Anonymous users
            if (userId == "Anonymous")
            {
                return false;
            }

            return await _draftService.SaveDraftAsync(surveyId, pageName, model, userId);
        }

        /// <summary>
        /// Check if draft exists for the current page
        /// </summary>
        protected async Task<bool> HasDraftAsync()
        {
            var surveyId = GetCurrentSurveyId();
            var userId = GetCurrentUserId();
            var pageName = GetPageName();

            return await _draftService.HasDraftAsync(surveyId, pageName, userId);
        }

        /// <summary>
        /// Mark the current page as completed
        /// </summary>
        protected async Task<bool> MarkPageCompletedAsync()
        {
            var surveyId = GetCurrentSurveyId();
            var userId = GetCurrentUserId();
            var pageName = GetPageName();

            return await _draftService.MarkPageCompletedAsync(surveyId, pageName, userId);
        }

        /// <summary>
        /// Check if the current page is completed
        /// </summary>
        protected async Task<bool> IsPageCompletedAsync()
        {
            var surveyId = GetCurrentSurveyId();
            var userId = GetCurrentUserId();
            var pageName = GetPageName();

            return await _draftService.IsPageCompletedAsync(surveyId, pageName, userId);
        }

        /// <summary>
        /// Handle image uploads for the current page
        /// </summary>
        protected async Task<List<string>> HandleImageUploadsAsync(List<IFormFile>? images)
        {
            var savedImages = new List<string>();
            
            if (images == null || !images.Any())
                return savedImages;

            var surveyId = GetCurrentSurveyId();
            var userId = GetCurrentUserId();
            var pageName = GetPageName();

            foreach (var image in images)
            {
                if (image.Length > 0)
                {
                    var success = await _draftService.SaveImageAsync(surveyId, pageName, image, userId);
                    if (success)
                    {
                        savedImages.Add(image.FileName);
                    }
                }
            }

            return savedImages;
        }

        /// <summary>
        /// Get uploaded images for the current page
        /// </summary>
        protected async Task<List<Models.SurveyImage>> GetUploadedImagesAsync()
        {
            var surveyId = GetCurrentSurveyId();
            var pageName = GetPageName();

            return await _draftService.GetImagesAsync(surveyId, pageName);
        }

        /// <summary>
        /// Log an action for the current survey
        /// </summary>
        protected async Task LogActionAsync(string action, string description = "")
        {
            var surveyId = GetCurrentSurveyId();
            var userId = GetCurrentUserId();
            var ipAddress = GetClientIpAddress();
            var userAgent = GetUserAgent();

            await _draftService.LogActionAsync(surveyId, action, description, userId, ipAddress, userAgent);
        }

        /// <summary>
        /// Get the client IP address
        /// </summary>
        protected string GetClientIpAddress()
        {
            return HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
        }

        /// <summary>
        /// Get the user agent string
        /// </summary>
        protected string GetUserAgent()
        {
            return HttpContext.Request.Headers["User-Agent"].ToString();
        }

        /// <summary>
        /// Set ViewBag data for the survey context
        /// </summary>
        protected async Task SetSurveyContextAsync()
        {
            var surveyId = GetCurrentSurveyId();
            var userId = GetCurrentUserId();
            var pageName = GetPageName();

            ViewBag.SurveyId = surveyId;
            ViewBag.UserId = userId;
            ViewBag.PageName = pageName;
            ViewBag.HasDraft = await HasDraftAsync();
            ViewBag.IsCompleted = await IsPageCompletedAsync();
            ViewBag.UploadedImages = await GetUploadedImagesAsync();
        }

        /// <summary>
        /// Standard authorization check
        /// </summary>
        protected IActionResult? CheckAuthorization(params string[] allowedRoles)
        {
            return _commonUtil.CheckAuthorization(this, allowedRoles);
        }

        /// <summary>
        /// Save draft via AJAX
        /// </summary>
        [HttpPost]
        public virtual async Task<IActionResult> SaveDraft([FromBody] JsonElement data)
        {
            try
            {
                var surveyId = GetCurrentSurveyId();
                var userId = GetCurrentUserId();
                var pageName = GetPageName();

                // Don't save drafts if no valid survey exists
                if (surveyId <= 0)
                {
                    return Json(new { success = false, message = "No valid survey found. Cannot save draft." });
                }

                // Don't save drafts for Anonymous users
                if (userId == "Anonymous")
                {
                    return Json(new { success = false, message = "User not logged in. Cannot save draft." });
                }

                var success = await _draftService.SaveDraftAsync(surveyId, pageName, data, userId);

                if (success)
                {
                    await LogActionAsync("Draft Saved", $"Auto-save for page {pageName}");
                    return Json(new { success = true, message = "Draft saved successfully" });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to save draft" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        /// <summary>
        /// Delete image via AJAX
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> DeleteImage(int imageId)
        {
            try
            {
                var userId = GetCurrentUserId();
                var success = await _draftService.DeleteImageAsync(imageId, userId);

                if (success)
                {
                    await LogActionAsync("Image Deleted", $"Image ID: {imageId}");
                    return Json(new { success = true, message = "Image deleted successfully" });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to delete image" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        /// <summary>
        /// Get image for preview
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetImage(int imageId)
        {
            try
            {
                var image = await _draftService.GetImageAsync(imageId);
                if (image == null)
                {
                    return NotFound();
                }

                var physicalPath = Path.Combine(_webHostEnvironment.WebRootPath, image.FilePath.TrimStart('/'));
                if (!System.IO.File.Exists(physicalPath))
                {
                    return NotFound();
                }

                var fileBytes = await System.IO.File.ReadAllBytesAsync(physicalPath);
                return File(fileBytes, image.ContentType, image.OriginalFileName);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Navigate to the next page in the survey workflow
        /// </summary>
        protected IActionResult NavigateToNextPage(string? nextPageController = null)
        {
            // This should be implemented based on your survey workflow
            // For now, redirect to a default next page
            if (!string.IsNullOrEmpty(nextPageController))
            {
                return RedirectToAction("Index", nextPageController, new { surveyId = GetCurrentSurveyId() });
            }

            // Default navigation logic
            return RedirectToAction("Index", "GeneralInfoSurveyorForm", new { surveyId = GetCurrentSurveyId() });
        }

        /// <summary>
        /// Navigate to the previous page in the survey workflow
        /// </summary>
        protected IActionResult NavigateToPreviousPage(string? previousPageController = null)
        {
            // This should be implemented based on your survey workflow
            if (!string.IsNullOrEmpty(previousPageController))
            {
                return RedirectToAction("Index", previousPageController, new { surveyId = GetCurrentSurveyId() });
            }

            // Default back navigation
            return RedirectToAction("Index", "ImplementationType", new { surveyId = GetCurrentSurveyId() });
        }
    }
}