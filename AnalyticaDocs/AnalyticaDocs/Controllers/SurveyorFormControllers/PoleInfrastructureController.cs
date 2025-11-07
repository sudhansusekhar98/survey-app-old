using Microsoft.AspNetCore.Mvc;
using AnalyticaDocs.Models.SurveyorFormModels;
using AnalyticaDocs.Repository;
using System.Threading.Tasks;
using System.Linq;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using System;

namespace AnalyticaDocs.Controllers.SurveyorFormControllers
{
    public class PoleInfrastructureController : Controller
    {
        private readonly IWebHostEnvironment _env;
        private readonly ICommonUtil _util;

        public PoleInfrastructureController(IWebHostEnvironment env, ICommonUtil util)
        {
            _env = env;
            _util = util;
        }

        // --- GET ACTION ---
        [HttpGet]
        public IActionResult Index()
        {
            var result = _util.CheckAuthorization(this, "101", "102", "103");
            if (result != null) return result;

            var model = new PoleInfrastructureModel();

            // MODIFICATION: Explicitly specify the view path
            return View("~/Views/SurveyorForm/PoleInfrastructure.cshtml", model);
        }

        // --- POST ACTION ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(PoleInfrastructureModel model)
        {
            if (!ModelState.IsValid)
            {
                // MODIFICATION: Explicitly specify the view path when returning on error
                return View("~/Views/SurveyorForm/PoleInfrastructure.cshtml", model);
            }

            // Example: Persist files to wwwroot/uploads (demo)
            var uploadRoot = Path.Combine(_env.WebRootPath, "uploads", "pole-infra");
            Directory.CreateDirectory(uploadRoot);

            // Save existing pole images
            if (model.ExistingPoleImages?.Any() == true)
            {
                foreach (var f in model.ExistingPoleImages)
                {
                    if (f.Length > 0)
                    {
                        var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(f.FileName)}";
                        var filePath = Path.Combine(uploadRoot, fileName);
                        using var stream = System.IO.File.Create(filePath);
                        await f.CopyToAsync(stream);
                    }
                }
            }

            // You can similarly process Department / Gantry images which arrive as IFormFile lists
            // For demo purpose we just log counts to console
            Console.WriteLine("Form submitted:");
            Console.WriteLine($"Iron: {model.IronPoleCount}, Concrete: {model.ConcretePoleCount}, Telecom: {model.TelecomPoleCount}");
            Console.WriteLine($"Surv Poles: {model.SurveillancePoles.Count}, ALPR Poles: {model.ALPRPoles.Count}, Traffic Poles: {model.TrafficPoles.Count}");
            Console.WriteLine($"Permission required: {model.PermissionRequired}");
            Console.WriteLine($"Distance: {model.Distance}");

            // TODO: Save model to DB or other persistent storage

            TempData["SubmitStatus"] = "success";
            // For demo, redirect to GET to clear model and show success
            return RedirectToAction(nameof(Index));
        }
    }
}