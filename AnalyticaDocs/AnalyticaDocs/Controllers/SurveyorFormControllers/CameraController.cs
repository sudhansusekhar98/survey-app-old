using Microsoft.AspNetCore.Mvc;
using AnalyticaDocs.Models.SurveyorFormModels;
using AnalyticaDocs.Repository;
using AnalyticaDocs.Repo;

namespace AnalyticaDocs.Controllers.SurveyorFormControllers
{
    public class CameraController : Controller
    {
        private readonly ICommonUtil _util;
        private readonly IDevices _devicesRepo;
        private readonly IDeviceModules _deviceModulesRepo;

        public CameraController(ICommonUtil util, IDevices devicesRepo, IDeviceModules deviceModulesRepo)
        {
            _util = util;
            _devicesRepo = devicesRepo;
            _deviceModulesRepo = deviceModulesRepo;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var result = _util.CheckAuthorization(this, "101", "102", "103");
            if (result != null) return result;

            var model = new CameraDeviceModel();
            
            // Get Camera module ID
            var cameraModule = _deviceModulesRepo.GetActiveModules()
                .FirstOrDefault(m => m.ModuleName == "Camera");
            
            if (cameraModule != null)
            {
                // Load camera devices from database
                var cameraDevices = _devicesRepo.GetActiveDevicesByModuleId(cameraModule.Id);
                model.CameraTypes = cameraDevices.Select(d => d.DeviceName).ToList();
            }
            
            return View("~/Views/SurveyorForm/Camera.cshtml", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(CameraDeviceModel model)
        {
            // Temporarily disable authorization for testing
            // var result = _util.CheckAuthorization(this, "101", "102", "103");
            // if (result != null) return result;

            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please check the form for errors.";
                return View("~/Views/SurveyorForm/Camera.cshtml", model);
            }

            // Simulate save delay
            await Task.Delay(1000);

            // TODO: Save to database or API here
            TempData["Success"] = "Camera survey submitted successfully!";
            return RedirectToAction("Index");
        }
    }
}
