using Microsoft.AspNetCore.Mvc;
using AnalyticaDocs.Services;
using AnalyticaDocs.Repository;
using AnalyticaDocs.Models;
using System.Text.Json;

namespace AnalyticaDocs.Controllers.SurveyorFormControllers
{
    public class SurveyPreviewController : BaseSurveyController
    {
        private readonly ISurveyReportService _reportService;

        public SurveyPreviewController(
            ISurveyDraftService draftService,
            ICommonUtil commonUtil,
            IWebHostEnvironment webHostEnvironment,
            ISurveyReportService reportService) 
            : base(draftService, commonUtil, webHostEnvironment)
        {
            _reportService = reportService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Authorization check
            var authResult = CheckAuthorization("101", "102", "103");
            if (authResult != null) return authResult;

            try
            {
                var surveyId = GetCurrentSurveyId();
                var userId = GetCurrentUserId();

                // Get all draft data
                var drafts = await _draftService.GetAllDraftsAsync(surveyId, userId);
                
                // Get completion status
                var completionStatus = await _draftService.GetCompletionStatusAsync(surveyId, userId);
                
                // Get all images
                var allImages = new List<SurveyImage>();
                var pageNames = drafts.Select(d => d.PageName).Distinct();
                
                foreach (var pageName in pageNames)
                {
                    var pageImages = await _draftService.GetImagesAsync(surveyId, pageName);
                    allImages.AddRange(pageImages);
                }

                var viewModel = new SurveyPreviewViewModel
                {
                    SurveyId = surveyId,
                    Drafts = drafts,
                    CompletionStatus = completionStatus,
                    Images = allImages,
                    TotalPages = GetTotalPageCount(),
                    CompletedPages = completionStatus.Count(c => c.IsCompleted),
                    IsReadyForSubmission = IsReadyForSubmission(completionStatus)
                };

                // Set survey context
                await SetSurveyContextAsync();

                // Log page access
                await LogActionAsync("Preview Accessed", "Survey preview page viewed");

                return View("~/Views/SurveyorForm/SurveyPreview.cshtml", viewModel);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading survey preview: {ex.Message}";
                return RedirectToAction("Index", "GeneralInfoSurveyorForm");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> FinalSubmit(string confirmSubmission)
        {
            // Authorization check
            var authResult = CheckAuthorization("101", "102", "103");
            if (authResult != null) return authResult;

            if (confirmSubmission != "confirmed")
            {
                TempData["Error"] = "Please confirm the submission by checking the confirmation box.";
                return RedirectToAction("Index");
            }

            try
            {
                var surveyId = GetCurrentSurveyId();
                var userId = GetCurrentUserId();

                // Check if ready for submission
                var completionStatus = await _draftService.GetCompletionStatusAsync(surveyId, userId);
                if (!IsReadyForSubmission(completionStatus))
                {
                    TempData["Error"] = "Survey is not ready for submission. Please complete all required pages.";
                    return RedirectToAction("Index");
                }

                // Finalize the draft
                var finalized = await _draftService.FinalizeDraftAsync(surveyId, userId);
                if (!finalized)
                {
                    TempData["Error"] = "Failed to finalize the survey. Please try again.";
                    return RedirectToAction("Index");
                }

                // TODO: Move data from drafts to final survey tables
                // This would involve calling a service to process all draft data
                // and save it to the main survey tables

                // Log the final submission
                await LogActionAsync("Survey Submitted", "Survey finalized and submitted");

                // Clear session data
                HttpContext.Session.Remove("CurrentSurveyId");

                TempData["Success"] = "Survey submitted successfully! Thank you for your submission.";
                return RedirectToAction("SubmissionConfirmation");
            }
            catch (Exception ex)
            {
                await LogActionAsync("Submission Error", $"Error submitting survey: {ex.Message}");
                TempData["Error"] = $"Error submitting survey: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        public IActionResult SubmissionConfirmation()
        {
            return View("~/Views/SurveyorForm/SubmissionConfirmation.cshtml");
        }

        [HttpGet]
        public async Task<IActionResult> GenerateReport()
        {
            try
            {
                var surveyId = GetCurrentSurveyId();
                var userId = GetCurrentUserId();

                var excelData = await _reportService.GenerateExcelReportAsync(surveyId, userId);
                
                await LogActionAsync("Report Generated", "Excel report generated");

                return File(excelData, 
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    $"Survey_{surveyId}_Report_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error generating report: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        public async Task<IActionResult> HtmlPreview()
        {
            try
            {
                var surveyId = GetCurrentSurveyId();
                var userId = GetCurrentUserId();

                var htmlContent = await _reportService.GenerateHtmlPreviewAsync(surveyId, userId);
                
                await LogActionAsync("HTML Preview", "HTML preview generated");

                return Content(htmlContent, "text/html");
            }
            catch (Exception ex)
            {
                return Content($"<html><body><h1>Error generating preview: {ex.Message}</h1></body></html>", "text/html");
            }
        }

        [HttpPost]
        public async Task<IActionResult> ClearDraft()
        {
            try
            {
                var surveyId = GetCurrentSurveyId();
                var userId = GetCurrentUserId();

                // Get all page names and clear drafts
                var drafts = await _draftService.GetAllDraftsAsync(surveyId, userId);
                foreach (var draft in drafts)
                {
                    await _draftService.DeleteDraftAsync(surveyId, draft.PageName, userId);
                }

                await LogActionAsync("Draft Cleared", "All draft data cleared");

                return Json(new { success = true, message = "Draft data cleared successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        private int GetTotalPageCount()
        {
            // Define the total number of pages in your survey workflow
            // This should match your actual survey page count
            return 14; // Based on your existing survey structure
        }

        private bool IsReadyForSubmission(List<SurveyCompletionStatus> completionStatus)
        {
            // Define which pages are required for submission
            var requiredPages = new[]
            {
                "ImplementationType",
                "GeneralInfoSurveyorForm",
                "Announcements",
                "Camera",
                "UPS"
                // Add other required pages
            };

            foreach (var requiredPage in requiredPages)
            {
                var pageStatus = completionStatus.FirstOrDefault(cs => cs.PageName == requiredPage);
                if (pageStatus == null || !pageStatus.IsCompleted)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Get detailed draft data as JSON for AJAX requests
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetDraftData(string pageName)
        {
            try
            {
                var surveyId = GetCurrentSurveyId();
                var userId = GetCurrentUserId();

                var draftJson = await _draftService.LoadDraftJsonAsync(surveyId, pageName, userId);
                if (string.IsNullOrEmpty(draftJson))
                {
                    return Json(new { success = false, message = "No draft found" });
                }

                return Json(new { success = true, data = JsonDocument.Parse(draftJson).RootElement });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }
    }

    public class SurveyPreviewViewModel
    {
        public int SurveyId { get; set; }
        public List<SurveyDraft> Drafts { get; set; } = new();
        public List<SurveyCompletionStatus> CompletionStatus { get; set; } = new();
        public List<SurveyImage> Images { get; set; } = new();
        public int TotalPages { get; set; }
        public int CompletedPages { get; set; }
        public bool IsReadyForSubmission { get; set; }
        public decimal CompletionPercentage => TotalPages > 0 ? (CompletedPages * 100.0m / TotalPages) : 0;
    }
}