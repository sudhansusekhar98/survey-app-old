using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using AnalyticaDocs.Models.SurveyorFormModels;
using AnalyticaDocs.Repository;
using AnalyticaDocs.Repo;


namespace AnalyticaDocs.Controllers.SurveyorFormControllers
{
    public class ImplementationTypeController : Controller
    {
        private readonly ICommonUtil _commonUtil;
        private readonly IDevices _devicesRepo;
        private readonly IDeviceModules _deviceModulesRepo;
        public ImplementationTypeController(
            ICommonUtil commonUtil,
            IDevices devicesRepo,
            IDeviceModules deviceModulesRepo)
        {
            _commonUtil = commonUtil;
            _devicesRepo = devicesRepo;
            _deviceModulesRepo = deviceModulesRepo;
        }

        [HttpGet]
        public IActionResult Index()
        {
            // Authorization check
            var result = _commonUtil.CheckAuthorization(this, "101", "102", "103");
            if (result != null) return result;

            var model = new ImplementationTypeModel();

            // Get Implementation Type module ID
            var implementationModule = _deviceModulesRepo.GetActiveModules()
                .FirstOrDefault(m => m.ModuleName == "Implementation Type");

            if (implementationModule != null)
            {
                // Load implementation types from database
                var implementationDevices = _devicesRepo.GetActiveDevicesByModuleId(implementationModule.Id);
                model.ImplementationTypes = implementationDevices.Select(d => d.DeviceName).ToList();
            }

            return View("~/Views/SurveyorForm/ImplementationType.cshtml", model);
        }

        [HttpPost]
        public IActionResult Index(ImplementationTypeModel model)
        {
            // Authorization check
            var result = _commonUtil.CheckAuthorization(this, "101", "102", "103");
            if (result != null) return result;

            // Validate selection
            if (string.IsNullOrEmpty(model.ImplementationType))
            {
                TempData["Error"] = "Please select an implementation type.";

                // Reload implementation types
                var implementationModule = _deviceModulesRepo.GetActiveModules()
                    .FirstOrDefault(m => m.ModuleName == "Implementation Type");

                if (implementationModule != null)
                {
                    var implementationDevices = _devicesRepo.GetActiveDevicesByModuleId(implementationModule.Id);
                    model.ImplementationTypes = implementationDevices.Select(d => d.DeviceName).ToList();
                }

                return View("~/Views/SurveyorForm/ImplementationType.cshtml", model);
            }

            // Get current user ID from session
            var userId = HttpContext.Session.GetString("UserID");
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Index", "UserLogin");
            }

            // Store Implementation Type in session (don't create survey yet)
            HttpContext.Session.SetString("SelectedImplementationType", model.ImplementationType);
            HttpContext.Session.SetString("ImplementationTypeDescription", model.Description ?? "");

            TempData["Success"] = $"Implementation type '{model.ImplementationType}' selected successfully. Please complete General Information to create the survey.";

            // Redirect to General Info form (Step 2) - survey will be created after this is completed
            return RedirectToAction("GeneralInfoSurveyorForm", "GeneralInfoSurveyor");
        }

    }
}

