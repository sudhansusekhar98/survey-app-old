using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AnalyticaDocs.Models.SurveyorFormModels
{
    /// <summary>
    /// Represents a custom port configuration for a network switch
    /// </summary>
    public class CustomPort
    {
        public int Id { get; set; }
        public int NetworkSwitchDeviceId { get; set; }
        
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        
        public int Quantity { get; set; } = 0;
        
        [StringLength(1000)]
        public string Remarks { get; set; } = string.Empty;
    }

    /// <summary>
    /// Represents a single network switch with various port configurations
    /// </summary>
    public class NetworkSwitchDevice
    {
        public int Id { get; set; }
        public int SurveyId { get; set; }
        
        public int MultiSFP { get; set; } = 0;
        
        [StringLength(1000)]
        public string MultiSFPRemarks { get; set; } = string.Empty;
        
        public int FourPortSFP { get; set; } = 0;
        
        [StringLength(1000)]
        public string FourPortSFPRemarks { get; set; } = string.Empty;
        
        public int TwoPortSFP { get; set; } = 0;
        
        [StringLength(1000)]
        public string TwoPortSFPRemarks { get; set; } = string.Empty;
        
        public List<CustomPort> CustomPorts { get; set; } = new List<CustomPort>();
        
        // For file uploads (not stored in DB)
        public List<IFormFile>? Images { get; set; }
        
        // Stored image paths (stored in DB as comma-separated or JSON)
        [StringLength(4000)]
        public string ImagePaths { get; set; } = string.Empty;
        
        [StringLength(2000)]
        public string GeneralRemarks { get; set; } = string.Empty;
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? ModifiedDate { get; set; }
        
        [StringLength(50)]
        public string CreatedBy { get; set; } = string.Empty;
        
        [StringLength(50)]
        public string ModifiedBy { get; set; } = string.Empty;
    }

    /// <summary>
    /// View model for the Network Switch form
    /// </summary>
    public class NetworkSwitchModel
    {
        public int Id { get; set; }
        public int SurveyId { get; set; }
        
        // Network switch types loaded from database (DeviceModules > Network Switch > Devices)
        public List<string> SwitchTypes { get; set; } = new();
        
        public List<NetworkSwitchDevice> Switches { get; set; } = new List<NetworkSwitchDevice>
        {
            new NetworkSwitchDevice() // Initialize with one switch
        };
        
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
