using System;
using System.Collections.Generic;

namespace AnalyticaDocs.Models.SurveyorFormModels
{
    public class SurveyCompletionViewModel
    {
        public int SurveyId { get; set; }
        public string SurveyName { get; set; } = string.Empty;
        public int TotalSublocations { get; set; }
        public int TotalDevices { get; set; }
        public DateTime SurveyStartDate { get; set; }
        public int CompletedSublocations { get; set; }
        public List<SublocationModel> SublocationSummary { get; set; } = new List<SublocationModel>();
    }
}
