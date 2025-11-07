using System.ComponentModel.DataAnnotations;

namespace AnalyticaDocs.Models.SurveyorFormModels
{
    public class CableModel
    {
        public int Id { get; set; }
        public int SurveyId { get; set; }
        
        public List<CableEntry> Cables { get; set; } = new List<CableEntry>
        {
            new CableEntry()
        };
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? ModifiedDate { get; set; }
        
        [StringLength(50)]
        public string CreatedBy { get; set; } = string.Empty;
        
        [StringLength(50)]
        public string ModifiedBy { get; set; } = string.Empty;
        
        public bool IsActive { get; set; } = true;
    }

    public class CableEntry
    {
        public int Id { get; set; }
        public int CableModelId { get; set; }
        
        public int Cat6Outdoor { get; set; } = 0;
        public int Cat6Indoor { get; set; } = 0;
        public int OFC { get; set; } = 0;
        
        [StringLength(1000)]
        public string? Remarks { get; set; }
    }
}
