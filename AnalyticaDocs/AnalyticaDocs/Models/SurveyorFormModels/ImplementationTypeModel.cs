using System.ComponentModel.DataAnnotations;

namespace AnalyticaDocs.Models.SurveyorFormModels
{
    public class ImplementationTypeModel
    {
        public int Id { get; set; }
        public int SurveyId { get; set; }
        
        // Implementation types loaded from database (DeviceModules > Implementation Type > Devices)
        public List<string> ImplementationTypes { get; set; } = new();
        
        [StringLength(100)]
        public string? ImplementationType { get; set; }
        
        [StringLength(2000)]
        public string? Description { get; set; }
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? ModifiedDate { get; set; }
        
        [StringLength(50)]
        public string CreatedBy { get; set; } = string.Empty;
        
        [StringLength(50)]
        public string ModifiedBy { get; set; } = string.Empty;
        
        public bool IsActive { get; set; } = true;
    }
}
