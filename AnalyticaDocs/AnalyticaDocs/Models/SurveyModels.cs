using System;
using System.Collections.Generic;

namespace AnalyticaDocs.Models
{
    public class SurveyModel
    {
        public int Id { get; set; }
        public string SurveyNumber { get; set; } = string.Empty;
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public DateTime? LastModifiedDate { get; set; }
        public string Status { get; set; } = "Pending"; // Pending, Completed
        public DateTime? CompletedDate { get; set; }
        public int TotalSteps { get; set; } = 14;
        public int CompletedSteps { get; set; } = 0;
        public bool IsActive { get; set; } = true;
        public decimal ProgressPercentage => TotalSteps > 0 ? (CompletedSteps * 100.0m / TotalSteps) : 0;
    }

    public class SurveyStepModel
    {
        public int Id { get; set; }
        public int SurveyId { get; set; }
        public int StepNumber { get; set; }
        public string StepName { get; set; } = string.Empty;
        public string? FormData { get; set; }
        public DateTime SubmittedDate { get; set; }
        public bool IsCompleted { get; set; }
    }

    public class DashboardStatsModel
    {
        public int TotalCompleted { get; set; }
        public int TotalPending { get; set; }
        public int TotalSurveys { get; set; }
        public int TotalUsers { get; set; }
        public List<SurveyModel> RecentSurveys { get; set; } = new List<SurveyModel>();
        public List<NoticeBoardModel> RecentNotices { get; set; } = new List<NoticeBoardModel>();
    }
}
