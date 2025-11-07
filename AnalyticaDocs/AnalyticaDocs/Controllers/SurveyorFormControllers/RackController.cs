using Microsoft.AspNetCore.Mvc;
using AnalyticaDocs.Models.SurveyorFormModels;
using AnalyticaDocs.Repository;
using AnalyticaDocs.Repo;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;

namespace AnalyticaDocs.Controllers.SurveyorFormControllers
{
    public class RackController : Controller
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ICommonUtil _util;
        private readonly IDevices _devicesRepo;
        private readonly IDeviceModules _deviceModulesRepo;

        public RackController(
            IWebHostEnvironment webHostEnvironment, 
            ICommonUtil util,
            IDevices devicesRepo,
            IDeviceModules deviceModulesRepo)
        {
            _webHostEnvironment = webHostEnvironment;
            _util = util;
            _devicesRepo = devicesRepo;
            _deviceModulesRepo = deviceModulesRepo;
        }

        // GET: Rack
        public IActionResult Index()
        {
            var result = _util.CheckAuthorization(this, "101", "102", "103");
            if (result != null) return result;

            var model = new RackModel();
            
            // Get Rack module ID
            var rackModule = _deviceModulesRepo.GetActiveModules()
                .FirstOrDefault(m => m.ModuleName == "Rack");
            
            if (rackModule != null)
            {
                // Load rack devices from database
                var rackDevices = _devicesRepo.GetActiveDevicesByModuleId(rackModule.Id);
                model.RackTypes = rackDevices.Select(d => d.DeviceName).ToList();
            }
            
            return View("~/Views/SurveyorForm/Rack.cshtml", model);
        }

        // POST: Rack
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(RackModel model)
        {
            try
            {
                if (model.NumberOfRacks <= 0)
                {
                    TempData["Error"] = "Please specify at least one rack.";
                    return View("~/Views/SurveyorForm/Rack.cshtml", model);
                }

                // Handle file uploads if present
                if (model.Racks != null)
                {
                    foreach (var rack in model.Racks)
                    {
                        if (rack.IndoorImages != null && rack.IndoorImages.Any())
                        {
                            await SaveImages(rack.IndoorImages, "indoor");
                        }
                        if (rack.OutdoorImages != null && rack.OutdoorImages.Any())
                        {
                            await SaveImages(rack.OutdoorImages, "outdoor");
                        }
                    }
                }

                // TODO: Save to database here

                TempData["Success"] = "Rack configuration saved successfully!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"An error occurred: {ex.Message}";
                return View("~/Views/SurveyorForm/Rack.cshtml", model);
            }
        }

        private async Task SaveImages(List<Microsoft.AspNetCore.Http.IFormFile> images, string type)
        {
            var uploadPath = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "rack", type);
            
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
