using Microsoft.AspNetCore.Mvc;
using AnalyticaDocs.Models.SurveyorFormModels;
using AnalyticaDocs.Repository;
using AnalyticaDocs.Repo;
using AnalyticaDocs.Services;
using System.Text.Json;

namespace AnalyticaDocs.Controllers.SurveyorFormControllers
{
    public class SublocationController : BaseSurveyController
    {
        private readonly ISublocationManagement _sublocationRepo;
        private readonly ISurveyTracking _surveyTracking;

        private readonly ISurveyReportService _surveyReportService;

        public SublocationController(
            ISurveyDraftService draftService,
            ICommonUtil commonUtil,
            IWebHostEnvironment webHostEnvironment,
            ISublocationManagement sublocationRepo,
            ISurveyTracking surveyTracking,
            ISurveyReportService surveyReportService) 
            : base(draftService, commonUtil, webHostEnvironment)
        {
            _sublocationRepo = sublocationRepo;
            _surveyTracking = surveyTracking;
            _surveyReportService = surveyReportService;
        }

        /// <summary>
        /// Display list of sublocations for a survey
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Index(int? surveyId = null)
        {
            var result = _commonUtil.CheckAuthorization(this, "101", "102", "103");
            if (result != null) return result;

            var currentSurveyId = surveyId ?? GetCurrentSurveyId();
            if (currentSurveyId <= 0)
            {
                TempData["ErrorMessage"] = "No active survey found. Please start by creating a survey.";
                return RedirectToAction("Index", "ImplementationType");
            }

            try
            {
                var viewModel = await _sublocationRepo.GetSublocationListViewModelAsync(currentSurveyId);
                return View(viewModel);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error loading sublocations: {ex.Message}";
                return RedirectToAction("Index", "Home");
            }
        }

        /// <summary>
        /// Display form to create a new sublocation
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Create(int? surveyId = null)
        {
            var result = _commonUtil.CheckAuthorization(this, "101", "102", "103");
            if (result != null) return result;

            var currentSurveyId = surveyId ?? GetCurrentSurveyId();
            if (currentSurveyId <= 0)
            {
                TempData["ErrorMessage"] = "No active survey found. Please start by creating a survey.";
                return RedirectToAction("Index", "ImplementationType");
            }

            try
            {
                // Get survey details
                var survey = await _surveyTracking.GetSurveyByIdAsync(currentSurveyId);
                if (survey == null)
                {
                    TempData["ErrorMessage"] = "Survey not found.";
                    return RedirectToAction("Index", "Home");
                }

                // Get available devices grouped by modules
                var deviceModules = await _sublocationRepo.GetDeviceModuleGroupsAsync();

                var model = new CreateSublocationViewModel
                {
                    SurveyId = currentSurveyId,
                    SurveyNumber = survey.SurveyNumber,
                    DeviceModules = deviceModules
                };

                return View(model);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error loading create form: {ex.Message}";
                return RedirectToAction("Index", new { surveyId = currentSurveyId });
            }
        }

        /// <summary>
        /// Create a new sublocation
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create(CreateSublocationViewModel model)
        {
            var result = _commonUtil.CheckAuthorization(this, "101", "102", "103");
            if (result != null) return result;

            if (!ModelState.IsValid)
            {
                // Reload device modules if validation fails
                model.DeviceModules = await _sublocationRepo.GetDeviceModuleGroupsAsync();
                return View(model);
            }

            try
            {
                var userId = GetCurrentUserId();

                // Create location details JSON
                var locationDetails = JsonSerializer.Serialize(new
                {
                    Address = model.LocationAddress,
                    City = model.LocationCity,
                    Area = model.LocationArea,
                    Latitude = model.LocationLatitude,
                    Longitude = model.LocationLongitude
                });

                // Create sublocation
                var (sublocationId, sublocationNumber) = await _sublocationRepo.CreateSublocationAsync(
                    model.SurveyId,
                    model.SublocationName,
                    model.Description,
                    locationDetails,
                    userId
                );

                // Add selected devices to sublocation
                if (model.SelectedDeviceIds?.Any() == true)
                {
                    var availableDevices = await _sublocationRepo.GetAvailableDevicesAsync();
                    var selectedDevices = availableDevices.Where(d => model.SelectedDeviceIds.Contains(d.DeviceId)).ToList();

                    foreach (var device in selectedDevices)
                    {
                        await _sublocationRepo.AddDeviceToSublocationAsync(
                            sublocationId,
                            device.DeviceId,
                            device.DeviceModuleId,
                            device.DeviceName,
                            device.DeviceCategory ?? "General",
                            userId
                        );
                    }
                }

                TempData["SuccessMessage"] = $"Sublocation {sublocationNumber} - {model.SublocationName} created successfully!";
                
                // Redirect to sublocation details or back to list
                return RedirectToAction("SurveyCompletion", new { surveyId = model.SurveyId });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error creating sublocation: {ex.Message}";
                model.DeviceModules = await _sublocationRepo.GetDeviceModuleGroupsAsync();
                return View(model);
            }
        }

        [HttpGet]
        public IActionResult SurveyCompletion(int surveyId)
        {
            var model = new SurveyCompletionViewModel { SurveyId = surveyId };
            return View("~/Views/Sublocation/SurveyCompletion.cshtml", model);
        }

        [HttpPost]
        public async Task<IActionResult> SurveyCompletionDecision(int surveyId, string decision)
        {
            if (decision == "AddSublocation")
            {
                return RedirectToAction("Create", new { surveyId });
            }
            else if (decision == "FinalSubmission")
            {
                await _surveyTracking.CompleteSurvey(surveyId);
                return RedirectToAction("CompletedSurvey", new { surveyId });
            }

            return RedirectToAction("Index", new { surveyId });
        }

        [HttpGet]
        public IActionResult CompletedSurvey(int surveyId)
        {
            ViewBag.SurveyId = surveyId;
            return View("~/Views/Sublocation/CompletedSurvey.cshtml");
        }

        [HttpGet]
        public async Task<IActionResult> GenerateReport(int surveyId)
        {
            var reportData = await _surveyTracking.GetSurveyReportData(surveyId);
            var fileBytes = await _surveyReportService.GenerateExcelReport(reportData);
            string surveyNumber = reportData.Tables[0].Rows[0]["SurveyNumber"]?.ToString() ?? $"Survey_{surveyId}";
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Survey_Report_{surveyNumber}.xlsx");
        }

        /// <summary>
        /// AJAX endpoint to get available devices for a module
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetDevicesByModule(int moduleId)
        {
            try
            {
                var devices = await _sublocationRepo.GetAvailableDevicesAsync();
                var moduleDevices = devices.Where(d => d.DeviceModuleId == moduleId).ToList();
                
                return Json(new { success = true, devices = moduleDevices });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// AJAX endpoint to add a device to sublocation
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> AddDevice(int sublocationId, int deviceId)
        {
            try
            {
                var devices = await _sublocationRepo.GetAvailableDevicesAsync();
                var device = devices.FirstOrDefault(d => d.DeviceId == deviceId);
                
                if (device == null)
                {
                    return Json(new { success = false, message = "Device not found." });
                }

                var userId = GetCurrentUserId();
                var success = await _sublocationRepo.AddDeviceToSublocationAsync(
                    sublocationId, deviceId, device.DeviceModuleId, 
                    device.DeviceName, device.DeviceCategory ?? "General", userId);

                if (success)
                {
                    return Json(new { success = true, message = "Device added successfully." });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to add device." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}