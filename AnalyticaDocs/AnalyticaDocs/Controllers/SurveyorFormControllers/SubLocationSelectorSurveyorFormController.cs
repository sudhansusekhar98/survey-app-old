using Microsoft.AspNetCore.Mvc;
using AnalyticaDocs.Models.SurveyorFormModels;
using AnalyticaDocs.Repository;

namespace AnalyticaDocs.Controllers.SurveyorFormControllers
{
    public class SubLocationSelectorSurveyorFormController : Controller
    {
        private readonly ICommonUtil _util;

        public SubLocationSelectorSurveyorFormController(ICommonUtil util)
        {
            _util = util;
        }
        [HttpGet]
        public IActionResult SubLocationSelectorSurveyorForm()
        {
            var result = _util.CheckAuthorization(this, "101", "102", "103");
            if (result != null) return result;

            var model = new SubLocationSelectorSurveyorFormModel();
            return View("~/Views/SurveyorForm/SubLocationSelectorSurveyorForm.cshtml", model);
        }

        [HttpPost]
        public IActionResult SubLocationSelectorSurveyorForm(SubLocationSelectorSurveyorFormModel model)
        {
            if (ModelState.IsValid)
            {
                // TODO: Save sub-location data to DB or process it
                ViewBag.Message = "Sub-location saved successfully!";
            }
            else
            {
                ViewBag.Message = "Please fill all required fields.";
            }

            return View("~/Views/SurveyorForm/SubLocationSelectorSurveyorForm.cshtml", model);
        }

        [HttpPost]
        public ActionResult ClearGps(SubLocationSelectorSurveyorFormModel model)
        {
            model.Latitude = string.Empty;
            model.Longitude = string.Empty;
            model.GpsMessage = "Location cleared.";
            model.GpsMessageColor = "text-red-600";
            return View("~/Views/SurveyorForm/SubLocationSelectorSurveyorForm.cshtml", model);
        }
    }
}
