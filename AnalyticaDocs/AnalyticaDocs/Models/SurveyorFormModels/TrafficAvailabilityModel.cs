using System.ComponentModel.DataAnnotations;

namespace AnalyticaDocs.Models.SurveyorFormModels
{
    public class TrafficAvailabilityModel
    {
        public int Id { get; set; }
        public int SurveyId { get; set; }
        
        public bool IsTrafficAvailable { get; set; } = false;
        
        [StringLength(2000)]
        public string Remarks { get; set; } = string.Empty;
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? ModifiedDate { get; set; }
        
        [StringLength(50)]
        public string CreatedBy { get; set; } = string.Empty;
        
        [StringLength(50)]
        public string ModifiedBy { get; set; } = string.Empty;
        
        public bool IsActive { get; set; } = true;
    }
}
