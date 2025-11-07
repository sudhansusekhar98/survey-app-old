using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace AnalyticaDocs.Models.SurveyorFormModels
{
    public class AnnouncementDevice
    {
        public int Id { get; set; }
        public string DeviceName { get; set; } = string.Empty;
        public int Quantity { get; set; } = 0;
        
        [StringLength(2000)]
        public string? Remarks { get; set; }
        
        // For file uploads (not stored in DB)
        public List<IFormFile>? Images { get; set; }
        
        // Stored image paths (stored in DB as comma-separated or JSON)
        [StringLength(4000)]
        public string ImagePaths { get; set; } = string.Empty;
    }
    
    public class AnnouncementsModel
    {
        public int Id { get; set; }
        public int SurveyId { get; set; }
        
        // List of announcement device types from database
        public List<string> AnnouncementTypes { get; set; } = new();
        
        // List of announcement devices with quantities
        public List<AnnouncementDevice> Devices { get; set; } = new();
        
        // Legacy field for backward compatibility
        public int PublicAnnouncementQuantity { get; set; } = 0;
        
        [StringLength(2000)]
        public string? PublicAnnouncementRemarks { get; set; }
        
        // For file uploads (not stored in DB)
        public List<IFormFile>? PublicAnnouncementImages { get; set; }
        
        // Stored image paths (stored in DB as comma-separated or JSON)
        [StringLength(4000)]
        public string ImagePaths { get; set; } = string.Empty;
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? ModifiedDate { get; set; }
        
        [StringLength(50)]
        public string CreatedBy { get; set; } = string.Empty;
        
        [StringLength(50)]
        public string ModifiedBy { get; set; } = string.Empty;
        
        public bool IsActive { get; set; } = true;
    }
}
