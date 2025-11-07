using Microsoft.AspNetCore.Mvc;
using AnalyticaDocs.Models.SurveyorFormModels;
using AnalyticaDocs.Repository;
using AnalyticaDocs.Repo;
using AnalyticaDocs.Services;

namespace AnalyticaDocs.Controllers.SurveyorFormControllers
{
    public class AnnouncementsController : BaseSurveyController
    {
        private readonly IDevices _devicesRepo;
        private readonly IDeviceModules _deviceModulesRepo;

        public AnnouncementsController(
            ISurveyDraftService draftService,
            ICommonUtil commonUtil,
            IWebHostEnvironment webHostEnvironment,
            IDevices devicesRepo,
            IDeviceModules deviceModulesRepo) 
            : base(draftService, commonUtil, webHostEnvironment)
        {
            _devicesRepo = devicesRepo;
            _deviceModulesRepo = deviceModulesRepo;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Authorization check
            var authResult = CheckAuthorization("101", "102", "103");
            if (authResult != null) return authResult;

            var model = new AnnouncementsModel();

            try
            {
                // Load existing draft data
                var draftModel = await LoadDraftAsync<AnnouncementsModel>();
                if (draftModel != null)
                {
                    model = draftModel;
                    ViewBag.DraftLoaded = true;
                }

                // Get Announcement module ID
                var announcementModule = _deviceModulesRepo.GetActiveModules()
                    .FirstOrDefault(m => m.ModuleName == "Announcement");
                
                if (announcementModule != null)
                {
                    // Load announcement devices from database
                    var announcementDevices = _devicesRepo.GetActiveDevicesByModuleId(announcementModule.Id);
                    model.AnnouncementTypes = announcementDevices.Select(d => d.DeviceName).ToList();
                    
                    // Initialize devices list with empty items for each type if not loaded from draft
                    if (draftModel == null)
                    {
                        model.Devices = announcementDevices.Select(d => new AnnouncementDevice
                        {
                            Id = d.Id,
                            DeviceName = d.DeviceName,
                            Quantity = 0
                        }).ToList();
                    }
                }

                // Set survey context
                await SetSurveyContextAsync();

                // Log page access
                await LogActionAsync("Page Accessed", "Announcements page viewed");

                return View("~/Views/SurveyorForm/Announcements.cshtml", model);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading announcements page: {ex.Message}";
                return View("~/Views/SurveyorForm/Announcements.cshtml", model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(AnnouncementsModel model)
        {
            // Authorization check
            var authResult = CheckAuthorization("101", "102", "103");
            if (authResult != null) return authResult;

            try
            {
                // Handle image uploads
                var uploadedImages = await HandleImageUploadsAsync(model.PublicAnnouncementImages);
                if (uploadedImages.Any())
                {
                    model.ImagePaths = string.Join(",", uploadedImages);
                }

                // Save as draft
                var draftSaved = await SaveDraftAsync(model);
                if (!draftSaved)
                {
                    TempData["Warning"] = "Failed to save draft, but continuing...";
                }

                // Mark page as completed
                await MarkPageCompletedAsync();

                // Log the action
                await LogActionAsync("Form Submitted", 
                    $"Announcements form submitted with {model.PublicAnnouncementQuantity} devices");

                TempData["Success"] = "Announcements configuration saved successfully!";
                
                // Navigate to next page
                return NavigateToNextPage("Camera"); // Next page in sequence
            }
            catch (Exception ex)
            {
                await LogActionAsync("Error", $"Error saving announcements: {ex.Message}");
                TempData["Error"] = $"Error saving announcements data: {ex.Message}";
            }

            // Reload model data on error
            await SetSurveyContextAsync();
            return View("~/Views/SurveyorForm/Announcements.cshtml", model);
        }

        /// <summary>
        /// Auto-save draft via AJAX
        /// </summary>
        [HttpPost]
        public override async Task<IActionResult> SaveDraft([FromBody] System.Text.Json.JsonElement data)
        {
            try
            {
                // Deserialize to AnnouncementsModel
                var model = System.Text.Json.JsonSerializer.Deserialize<AnnouncementsModel>(data.GetRawText());
                if (model != null)
                {
                    var success = await SaveDraftAsync(model);
                    
                    if (success)
                    {
                        await LogActionAsync("Auto-save", "Announcements draft auto-saved");
                        return Json(new { success = true, message = "Draft saved automatically" });
                    }
                }
                
                return Json(new { success = false, message = "Failed to save draft" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        /// <summary>
        /// Navigate back to previous page
        /// </summary>
        [HttpGet]
        public IActionResult Previous()
        {
            return NavigateToPreviousPage("ImplementationType");
        }

        /// <summary>
        /// Navigate to next page
        /// </summary>
        [HttpGet]
        public IActionResult Next()
        {
            return NavigateToNextPage("Camera");
        }
    }
}
