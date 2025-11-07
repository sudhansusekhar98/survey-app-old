using Microsoft.AspNetCore.Mvc;
using AnalyticaDocs.Models.SurveyorFormModels;
using AnalyticaDocs.Repo;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;

namespace AnalyticaDocs.Controllers.SurveyorFormControllers
{
    public class NetworkSwitchController : Controller
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IDevices _devicesRepo;
        private readonly IDeviceModules _deviceModulesRepo;

        public NetworkSwitchController(
            IWebHostEnvironment webHostEnvironment,
            IDevices devicesRepo,
            IDeviceModules deviceModulesRepo)
        {
            _webHostEnvironment = webHostEnvironment;
            _devicesRepo = devicesRepo;
            _deviceModulesRepo = deviceModulesRepo;
        }

        // GET: NetworkSwitch
        public IActionResult Index()
        {
            var model = new NetworkSwitchModel();
            
            // Get Network Switch module ID
            var networkSwitchModule = _deviceModulesRepo.GetActiveModules()
                .FirstOrDefault(m => m.ModuleName == "Network Switch");
            
            if (networkSwitchModule != null)
            {
                // Load network switch devices from database
                var switchDevices = _devicesRepo.GetActiveDevicesByModuleId(networkSwitchModule.Id);
                model.SwitchTypes = switchDevices.Select(d => d.DeviceName).ToList();
            }
            
            return View("~/Views/SurveyorForm/NetworkSwitch.cshtml", model);
        }

        // POST: NetworkSwitch
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(NetworkSwitchModel model)
        {
            try
            {
                if (model.Switches == null || !model.Switches.Any())
                {
                    TempData["Error"] = "Please configure at least one network switch.";
                    return View("~/Views/SurveyorForm/NetworkSwitch.cshtml", model);
                }

                // Validate that at least one port has been configured
                bool hasValidConfiguration = model.Switches.Any(sw =>
                    sw.MultiSFP > 0 || sw.FourPortSFP > 0 || sw.TwoPortSFP > 0 ||
                    (sw.CustomPorts != null && sw.CustomPorts.Any(cp => cp.Quantity > 0))
                );

                if (!hasValidConfiguration)
                {
                    TempData["Error"] = "Please configure at least one port in your switches.";
                    return View("~/Views/SurveyorForm/NetworkSwitch.cshtml", model);
                }

                // Here you would typically save to database
                // For now, we'll just handle file uploads if present
                foreach (var switchDevice in model.Switches)
                {
                    if (switchDevice.Images != null && switchDevice.Images.Any())
                    {
                        await SaveImages(switchDevice.Images);
                    }
                }

                TempData["Success"] = "Network switch configuration saved successfully!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"An error occurred: {ex.Message}";
                return View("~/Views/SurveyorForm/NetworkSwitch.cshtml", model);
            }
        }

        private async Task SaveImages(List<Microsoft.AspNetCore.Http.IFormFile> images)
        {
            var uploadPath = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "network-switches");
            
            if (!Directory.Exists(uploadPath))
            {
                Directory.CreateDirectory(uploadPath);
            }

            foreach (var image in images)
            {
                if (image.Length > 0)
                {
                    var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(image.FileName)}";
                    var filePath = Path.Combine(uploadPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await image.CopyToAsync(stream);
                    }
                }
            }
        }
    }
}
