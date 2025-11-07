using AnalyticaDocs.Models;
using AnalyticaDocs.Repo;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Diagnostics;

namespace AnalyticaDocs.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ISurveyTracking _surveyTracking;

        public HomeController(ILogger<HomeController> logger, ISurveyTracking surveyTracking)
        {
            _logger = logger;
            _surveyTracking = surveyTracking;
        }

        public async Task<IActionResult> Index()
        {
            if (HttpContext.Session.GetString("UserID").IsNullOrEmpty())
            {
                return View("~/Views/Shared/SessionTimeout.cshtml");
            }

            // Get user info from session
            var userId = HttpContext.Session.GetString("UserID") ?? "";
            var userRole = HttpContext.Session.GetString("RoleId") ?? "102"; // Default to regular user

            // Get dashboard statistics
            try
            {
                var stats = await _surveyTracking.GetDashboardStatsAsync(userId, userRole);
                return View(stats);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading dashboard statistics");
                return View(new DashboardStatsModel());
            }
        }

        public IActionResult TestForm()
        {
            return View("TextValidations");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
