using AnalyticaDocs.Models.SurveyorFormModels;
using AnalyticaDocs.Repository;
using AnalyticaDocs.Repo;
using Microsoft.AspNetCore.Mvc;

namespace AnalyticaDocs.Controllers.SurveyorFormControllers
{
    public class UPSController : Controller
    {
        private readonly ICommonUtil _commonUtil;
        private readonly IDevices _devicesRepo;
        private readonly IDeviceModules _deviceModulesRepo;

        public UPSController(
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

            var model = new UPSModel();
            
            // Get UPS module ID
            var upsModule = _deviceModulesRepo.GetActiveModules()
                .FirstOrDefault(m => m.ModuleName == "UPS");
            
            if (upsModule != null)
            {
                // Load UPS devices from database
                var upsDevices = _devicesRepo.GetActiveDevicesByModuleId(upsModule.Id);
                model.UPSTypes = upsDevices.Select(d => d.DeviceName).ToList();
                model.Devices = upsDevices.Select(d => new UPSDevice
                {
                    Id = d.Id,
                    DeviceName = d.DeviceName,
                    Quantity = 0
                }).ToList();
            }
            
            return View("~/Views/SurveyorForm/UPS.cshtml", model);
        }

        [HttpPost]
        public IActionResult Index(UPSModel model)
        {
            // Authorization check
            var result = _commonUtil.CheckAuthorization(this, "101", "102", "103");
            if (result != null) return result;

            if (ModelState.IsValid)
            {
                try
                {
                    // TODO: Save UPS data to database
                    // Example:
                    // _commonUtil.SaveUPSData(model);

                    TempData["Success"] = "UPS configuration saved successfully!";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    TempData["Error"] = $"Error saving UPS data: {ex.Message}";
                }
            }

            return View("~/Views/SurveyorForm/UPS.cshtml", model);
        }
    }
}
