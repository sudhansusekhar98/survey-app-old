using Microsoft.AspNetCore.Mvc;
using AnalyticaDocs.Models.SurveyorFormModels;
using AnalyticaDocs.Repo;
using AnalyticaDocs.Repository;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;

namespace AnalyticaDocs.Controllers.SurveyorFormControllers
{
    public class PatchPanelController : Controller
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ICommonUtil _util;
        private readonly IDevices _devicesRepo;
        private readonly IDeviceModules _deviceModulesRepo;

        public PatchPanelController(IWebHostEnvironment webHostEnvironment, ICommonUtil util, IDevices devicesRepo, IDeviceModules deviceModulesRepo)
        {
            _webHostEnvironment = webHostEnvironment;
            _util = util;
            _devicesRepo = devicesRepo;
            _deviceModulesRepo = deviceModulesRepo;
        }

        // GET: PatchPanel
        public IActionResult Index()
        {
            var result = _util.CheckAuthorization(this, "101", "102", "103");
            if (result != null) return result;

            var model = new PatchPanelModel();
            
            // Load patch panel types from database
            var patchPanelModule = _deviceModulesRepo.GetActiveModules().FirstOrDefault(m => m.ModuleName == "Patch Panel");
            if (patchPanelModule != null)
            {
                var patchPanelDevices = _devicesRepo.GetActiveDevicesByModuleId(patchPanelModule.Id);
                model.PatchPanelTypes = patchPanelDevices.Select(d => d.DeviceName).ToList();
                model.Panels = patchPanelDevices.Select(d => new PatchPanel
                {
                    Id = d.Id,
                    PanelName = d.DeviceName,
                    Quantity = 0
                }).ToList();
            }
            
            return View("~/Views/SurveyorForm/PatchPanel.cshtml", model);
        }

        // POST: PatchPanel
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(PatchPanelModel model)
        {
            try
            {
                // Validate that at least one panel has a quantity
                bool hasConfiguration = model.Panels != null && model.Panels.Any(p => p.Quantity > 0);

                if (!hasConfiguration)
                {
                    TempData["Error"] = "Please configure at least one patch panel.";
                    return View("~/Views/SurveyorForm/PatchPanel.cshtml", model);
                }

                // Handle file uploads if present
                if (model.Images != null && model.Images.Any())
                {
                    await SaveImages(model.Images);
                }

                // TODO: Save to database here

                TempData["Success"] = "Patch panel configuration saved successfully!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"An error occurred: {ex.Message}";
                return View("~/Views/SurveyorForm/PatchPanel.cshtml", model);
            }
        }

        private async Task SaveImages(List<Microsoft.AspNetCore.Http.IFormFile> images)
        {
            var uploadPath = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "patch-panel");
            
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
