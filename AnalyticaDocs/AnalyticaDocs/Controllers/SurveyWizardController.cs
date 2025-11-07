
using AnalyticaDocs.Models;
using AnalyticaDocs.Util;
using Microsoft.AspNetCore.Mvc;

namespace AnalyticaDocs.Controllers
{
    public class SurveyWizardController : Controller
    {
        private const string SurveySessionKey = "SurveyWizardViewModel";

        // Step 1: Display the first step of the form
        [HttpGet]
        public IActionResult Start()
        {
            var model = new SurveyWizardViewModel();
            HttpContext.Session.SetObject(SurveySessionKey, model);
            return RedirectToAction("Step1");
        }

        // Step 1: General Info
        [HttpGet]
        public IActionResult Step1()
        {
            var model = HttpContext.Session.GetObject<SurveyWizardViewModel>(SurveySessionKey);
            return View(model);
        }

        [HttpPost]
        public IActionResult Step1(SurveyWizardViewModel model)
        {
            var sessionModel = HttpContext.Session.GetObject<SurveyWizardViewModel>(SurveySessionKey);
            sessionModel.GeneralInfo = model.GeneralInfo;
            HttpContext.Session.SetObject(SurveySessionKey, sessionModel);
            return RedirectToAction("Step2");
        }

        // Step 2: Cable
        [HttpGet]
        public IActionResult Step2()
        {
            var model = HttpContext.Session.GetObject<SurveyWizardViewModel>(SurveySessionKey);
            return View(model);
        }

        [HttpPost]
        public IActionResult Step2(SurveyWizardViewModel model)
        {
            var sessionModel = HttpContext.Session.GetObject<SurveyWizardViewModel>(SurveySessionKey);
            sessionModel.Cable = model.Cable;
            HttpContext.Session.SetObject(SurveySessionKey, sessionModel);
            return RedirectToAction("Summary");
        }

        // Final step: Review and submit
        [HttpGet]
        public IActionResult Summary()
        {
            var model = HttpContext.Session.GetObject<SurveyWizardViewModel>(SurveySessionKey);
            return View(model);
        }

        [HttpPost]
        public IActionResult Submit()
        {
            var model = HttpContext.Session.GetObject<SurveyWizardViewModel>(SurveySessionKey);
            // Process the submitted data...
            // ...

            // Clear the session
            HttpContext.Session.Remove(SurveySessionKey);

            return RedirectToAction("Success");
        }

        [HttpGet]
        public IActionResult Success()
        {
            return View();
        }
    }
}
