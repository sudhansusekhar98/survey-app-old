using Microsoft.AspNetCore.Mvc;
using AnalyticaDocs.Models.SurveyorFormModels;
using AnalyticaDocs.Repository;

namespace AnalyticaDocs.Controllers.SurveyorFormControllers
{
    public class DeviceModuleSelectorController : Controller
    {
        private readonly ICommonUtil _util;

        public DeviceModuleSelectorController(ICommonUtil util)
        {
            _util = util;
        }
        [HttpGet]
        public IActionResult Index()
        {
            var result = _util.CheckAuthorization(this, "101", "102", "103");
            if (result != null) return result;

            var model = new DeviceModuleSelectorModels();
            return View("~/Views/SurveyorForm/DeviceModuleSelector.cshtml", model);
        }

        [HttpPost]
        public IActionResult Index(DeviceModuleSelectorModels model)
        {
            if (ModelState.IsValid)
            {
                // TODO: Process selected modules (e.g., save to DB)
                ViewBag.Message = "Device modules selected successfully!";
            }
            else
            {
                ViewBag.Message = "Please select at least one device module.";
            }

            return View("~/Views/SurveyorForm/DeviceModuleSelector.cshtml", model);
        }
    }
}
