using Microsoft.AspNetCore.Mvc;
using AnalyticaDocs.Models.SurveyorFormModels;
using AnalyticaDocs.Repository;

namespace AnalyticaDocs.Controllers.SurveyorFormControllers
{
    public class CableController : Controller
    {
        private readonly ICommonUtil _commonUtil;

        public CableController(ICommonUtil commonUtil)
        {
            _commonUtil = commonUtil;
        }

        [HttpGet]
        public IActionResult Index()
        {
            // Authorization check
            var result = _commonUtil.CheckAuthorization(this, "101", "102", "103");
            if (result != null) return result;

            var model = new CableModel();
            return View("~/Views/SurveyorForm/Cable.cshtml", model);
        }

        [HttpPost]
        public IActionResult Index(CableModel model)
        {
            // Authorization check
            var result = _commonUtil.CheckAuthorization(this, "101", "102", "103");
            if (result != null) return result;

            if (ModelState.IsValid)
            {
                try
                {
                    // TODO: Save Cable data to database
                    // Example:
                    // _commonUtil.SaveCableData(model);

                    TempData["Success"] = "Cable information saved successfully!";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    TempData["Error"] = $"Error saving cable data: {ex.Message}";
                }
            }

            return View("~/Views/SurveyorForm/Cable.cshtml", model);
        }
    }
}
