using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AnalyticaDocs.Models.SurveyorFormModels
{
    /// <summary>
    /// Represents indoor or outdoor rack details
    /// </summary>
    public class RackDetail
    {
        public int Id { get; set; }
        public int RackModelId { get; set; }
        
        // For file uploads (not stored in DB)
        public List<IFormFile>? IndoorImages { get; set; }
        
        // Stored image paths (stored in DB as comma-separated or JSON)
        [StringLength(4000)]
        public string IndoorImagePaths { get; set; } = string.Empty;
        
        [StringLength(1000)]
        public string IndoorRemarks { get; set; } = string.Empty;
        
        // For file uploads (not stored in DB)
        public List<IFormFile>? OutdoorImages { get; set; }
        
        // Stored image paths (stored in DB as comma-separated or JSON)
        [StringLength(4000)]
        public string OutdoorImagePaths { get; set; } = string.Empty;
        
        [StringLength(1000)]
        public string OutdoorRemarks { get; set; } = string.Empty;
    }

    /// <summary>
    /// View model for the Rack form
    /// </summary>
    public class RackModel
    {
        public int Id { get; set; }
        public int SurveyId { get; set; }
        
        // Rack types loaded from database (DeviceModules > Rack > Devices)
        public List<string> RackTypes { get; set; } = new();
        
        public int NumberOfRacks { get; set; } = 1;
        
        public List<RackDetail> Racks { get; set; } = new List<RackDetail>
        {
            new RackDetail()
        };
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? ModifiedDate { get; set; }
        
        [StringLength(50)]
        public string CreatedBy { get; set; } = string.Empty;
        
        [StringLength(50)]
        public string ModifiedBy { get; set; } = string.Empty;
        
        public bool IsActive { get; set; } = true;
    }
}
