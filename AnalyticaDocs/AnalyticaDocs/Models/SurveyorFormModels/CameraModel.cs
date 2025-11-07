using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace AnalyticaDocs.Models.SurveyorFormModels
{
    public class CameraModel
    {
        public int Id { get; set; }
        public int CameraDeviceModelId { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        
        public int Quantity { get; set; } = 0;

        // For file uploads (not stored in DB)
        public List<IFormFile>? ImageFiles { get; set; }
        
        // Stored image paths (stored in DB as comma-separated or JSON)
        [StringLength(4000)]
        public string Images { get; set; } = string.Empty;

        [StringLength(2000)]
        public string Remarks { get; set; } = string.Empty;
        
        public bool IsExisting { get; set; } = false;
    }

    // ViewModel used for the camera survey form
    public class CameraDeviceModel
    {
        public int Id { get; set; }
        public int SurveyId { get; set; }
        
        // Camera types loaded from database (DeviceModules > Camera > Devices)
        public List<string> CameraTypes { get; set; } = new();
        
        // Existing camera devices (already deployed)
        public List<CameraModel> ExistingDevices { get; set; } = new();

        // New camera devices (to be deployed)
        public List<CameraModel> NewDevices { get; set; } = new();

        // Overall mounting details and remarks
        [StringLength(2000)]
        public string OverallMountingRemarks { get; set; } = string.Empty;
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? ModifiedDate { get; set; }
        
        [StringLength(50)]
        public string CreatedBy { get; set; } = string.Empty;
        
        [StringLength(50)]
        public string ModifiedBy { get; set; } = string.Empty;
        
        public bool IsActive { get; set; } = true;
    }
}
