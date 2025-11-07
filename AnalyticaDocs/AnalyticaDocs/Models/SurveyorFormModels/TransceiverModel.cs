using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AnalyticaDocs.Models.SurveyorFormModels
{
    /// <summary>
    /// Represents a custom port configuration for a transceiver module
    /// </summary>
    public class CustomTransceiverPort
    {
        public int Id { get; set; }
        public int TransceiverModelId { get; set; }
        
        [StringLength(100)]
        public string PortName { get; set; } = string.Empty;
        
        public int Quantity { get; set; } = 0;
        
        [StringLength(1000)]
        public string Remarks { get; set; } = string.Empty;
    }

    /// <summary>
    /// View model for the Transceiver Module form
    /// </summary>
    public class TransceiverModel
    {
        public int Id { get; set; }
        public int SurveyId { get; set; }
        
        // Transceiver types loaded from database (DeviceModules > Transreceiver module > Devices)
        public List<string> TransceiverTypes { get; set; } = new();
        
        // 1G Configuration
        public int OneGQuantity { get; set; } = 0;
        
        [StringLength(1000)]
        public string OneGRemarks { get; set; } = string.Empty;

        // 10G Configuration
        public int TenGQuantity { get; set; } = 0;
        
        [StringLength(1000)]
        public string TenGRemarks { get; set; } = string.Empty;

        // Custom Ports
        public List<CustomTransceiverPort> CustomPorts { get; set; } = new List<CustomTransceiverPort>();

        // For file uploads (not stored in DB)
        public List<IFormFile>? Images { get; set; }
        
        // Stored image paths (stored in DB as comma-separated or JSON)
        [StringLength(4000)]
        public string ImagePaths { get; set; } = string.Empty;
        
        [StringLength(2000)]
        public string OverallRemarks { get; set; } = string.Empty;
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? ModifiedDate { get; set; }
        
        [StringLength(50)]
        public string CreatedBy { get; set; } = string.Empty;
        
        [StringLength(50)]
        public string ModifiedBy { get; set; } = string.Empty;
        
        public bool IsActive { get; set; } = true;
    }
}
