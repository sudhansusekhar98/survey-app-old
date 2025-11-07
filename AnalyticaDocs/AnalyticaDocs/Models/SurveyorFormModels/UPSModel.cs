using System.ComponentModel.DataAnnotations;

namespace AnalyticaDocs.Models.SurveyorFormModels
{
    public class UPSDevice
    {
        public int Id { get; set; }
        public string DeviceName { get; set; } = string.Empty;
        public int Quantity { get; set; } = 0;
        
        [StringLength(1000)]
        public string? Remarks { get; set; }
    }
    
    public class UPSModel
    {
        public int Id { get; set; }
        public int SurveyId { get; set; }
        
        // UPS types loaded from database (DeviceModules > UPS > Devices)
        public List<string> UPSTypes { get; set; } = new();
        
        // List of UPS devices with quantities
        public List<UPSDevice> Devices { get; set; } = new();
        
        // Legacy fields for backward compatibility
        public int OnlineUPSQuantity { get; set; } = 0;
        
        [StringLength(1000)]
        public string? OnlineUPSRemarks { get; set; }

        public int OfflineUPSQuantity { get; set; } = 0;
        
        [StringLength(1000)]
        public string? OfflineUPSRemarks { get; set; }

        public int LineInteractiveUPSQuantity { get; set; } = 0;
        
        [StringLength(1000)]
        public string? LineInteractiveUPSRemarks { get; set; }
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? ModifiedDate { get; set; }
        
        [StringLength(50)]
        public string CreatedBy { get; set; } = string.Empty;
        
        [StringLength(50)]
        public string ModifiedBy { get; set; } = string.Empty;
        
        public bool IsActive { get; set; } = true;
    }
}
