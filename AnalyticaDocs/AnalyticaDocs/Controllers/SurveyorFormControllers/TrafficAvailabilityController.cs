using Microsoft.AspNetCore.Mvc;
using AnalyticaDocs.Models.SurveyorFormModels;
using AnalyticaDocs.Repository;

namespace AnalyticaDocs.Controllers.SurveyorFormControllers
{
    public class TrafficAvailabilityController : Controller
    {
        private readonly ICommonUtil _commonUtil;

        public TrafficAvailabilityController(ICommonUtil commonUtil)
        {
            _commonUtil = commonUtil;
        }

        [HttpGet]
        public IActionResult Index()
        {
            // Authorization check
            var result = _commonUtil.CheckAuthorization(this, "101", "102", "103");
            if (result != null) return result;

            var model = new TrafficAvailabilityModel();
            return View("~/Views/SurveyorForm/TrafficAvailability.cshtml", model);
        }

        [HttpPost]
        public IActionResult Index(TrafficAvailabilityModel model)
        {
            // Authorization check
            var result = _commonUtil.CheckAuthorization(this, "101", "102", "103");
            if (result != null) return result;

            if (ModelState.IsValid)
            {
                try
                {
                    // TODO: Save Traffic Availability data to database
                    // Example:
                    // _commonUtil.SaveTrafficAvailabilityData(model);

                    TempData["Success"] = "Traffic availability information saved successfully!";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    TempData["Error"] = $"Error saving traffic availability data: {ex.Message}";
                }
            }

            return View("~/Views/SurveyorForm/TrafficAvailability.cshtml", model);
        }
    }
}
