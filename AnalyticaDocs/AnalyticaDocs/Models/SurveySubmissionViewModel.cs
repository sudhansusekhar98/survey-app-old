using AnalyticaDocs.Models;

namespace AnalyticaDocs.Controllers.SurveyorFormControllers
{
    public class SubmissionConfirmationViewModel
    {
        public int SurveyId { get; set; }
        public string ConfirmationId { get; set; } = string.Empty;
        public DateTime SubmissionTime { get; set; }
        public int CompletedPages { get; set; }
        public int TotalImages { get; set; }
        public List<SurveyAuditLog>? AuditLogs { get; set; }
        public string Status { get; set; } = "Submitted";
        public string UserName { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;
    }
}