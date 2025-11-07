using Microsoft.AspNetCore.Mvc;
using AnalyticaDocs.Models.SurveyorFormModels;
using AnalyticaDocs.Repository;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;

namespace AnalyticaDocs.Controllers.SurveyorFormControllers
{
    public class TransceiverController : Controller
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ICommonUtil _util;

        public TransceiverController(IWebHostEnvironment webHostEnvironment, ICommonUtil util)
        {
            _webHostEnvironment = webHostEnvironment;
            _util = util;
        }

        // GET: Transceiver
        public IActionResult Index()
        {
            var result = _util.CheckAuthorization(this, "101", "102", "103");
            if (result != null) return result;

            var model = new TransceiverModel();
            return View("~/Views/SurveyorForm/Transceiver.cshtml", model);
        }

        // POST: Transceiver
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(TransceiverModel model)
        {
            try
            {
                // Validate that at least one configuration exists
                bool hasConfiguration = model.OneGQuantity > 0 || 
                                       model.TenGQuantity > 0 || 
                                       (model.CustomPorts != null && model.CustomPorts.Any(cp => cp.Quantity > 0));

                if (!hasConfiguration)
                {
                    TempData["Error"] = "Please configure at least one transceiver module.";
                    return View("~/Views/SurveyorForm/Transceiver.cshtml", model);
                }

                // Handle file uploads if present
                if (model.Images != null && model.Images.Any())
                {
                    await SaveImages(model.Images);
                }

                // TODO: Save to database here

                TempData["Success"] = "Transceiver module configuration saved successfully!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"An error occurred: {ex.Message}";
                return View("~/Views/SurveyorForm/Transceiver.cshtml", model);
            }
        }

        private async Task SaveImages(List<Microsoft.AspNetCore.Http.IFormFile> images)
        {
            var uploadPath = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "transceiver");
            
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
