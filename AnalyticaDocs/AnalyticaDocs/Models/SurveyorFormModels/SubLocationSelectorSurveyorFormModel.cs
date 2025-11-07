

namespace AnalyticaDocs.Models.SurveyorFormModels
{
    public class SubLocationSelectorSurveyorFormModel
    {
        
        /// Name of the sub-location.
        public string SubLocationName { get; set; } = string.Empty;

       
        /// Latitude coordinate for the sub-location.
        public string Latitude { get; set; } = string.Empty;

        
        /// Longitude coordinate for the sub-location.
        public string Longitude { get; set; } = string.Empty;


        /// Optional message for GPS status or errors.
        public string? GpsMessage { get; set; }

        
        /// Optional CSS class for GPS message color.
        public string? GpsMessageColor { get; set; }
    }
}
