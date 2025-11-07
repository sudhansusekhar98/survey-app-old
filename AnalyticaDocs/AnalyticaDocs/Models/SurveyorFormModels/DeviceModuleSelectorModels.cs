using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AnalyticaDocs.Models.SurveyorFormModels
{
    public class DeviceModule
    {
        public int Id { get; set; }
        public int DeviceModuleSelectorModelsId { get; set; }
        
        /// The name
        /// of the device module (e.g., Camera, Announcement).
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        /// Indicates if this module is selected by the user.
        public bool IsSelected { get; set; } = false;
    }

    public class DeviceModuleSelectorModels
    {
        public int Id { get; set; }
        public int SurveyId { get; set; }
        
        /// List of available device modules for selection.
        public List<DeviceModule> Modules { get; set; } = new()
        {
            new DeviceModule { Name = "Camera" },
            new DeviceModule { Name = "Announcement" },
            new DeviceModule { Name = "Network Switch" },
            new DeviceModule { Name = "Transreceiver module" },
            new DeviceModule { Name = "Patch Panel" },
            new DeviceModule { Name = "Pole Infrastructure" },
            new DeviceModule { Name = "Rack" },
            new DeviceModule { Name = "UPS" },
            new DeviceModule { Name = "Traffic Way type" },
            new DeviceModule { Name = "Cable" }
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
