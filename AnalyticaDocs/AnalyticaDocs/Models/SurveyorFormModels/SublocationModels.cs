using System.ComponentModel.DataAnnotations;

namespace AnalyticaDocs.Models.SurveyorFormModels
{
    /// <summary>
    /// Model for Survey Sublocation Management
    /// </summary>
    public class SublocationModel
    {
        public int SublocationId { get; set; }
        public int SurveyId { get; set; }
        
        [Required]
        [StringLength(50)]
        public string SublocationNumber { get; set; } = string.Empty; // e.g., "SL001"
        
        [Required]
        [StringLength(200)]
        public string SublocationName { get; set; } = string.Empty;
        
        [StringLength(2000)]
        public string? Description { get; set; }
        
        [StringLength(100)]
        public string? LocationType { get; set; } // Building, Floor, Room, etc.
        
        public int? FloorLevel { get; set; }
        public decimal? Area { get; set; } // Square feet
        public int? Capacity { get; set; } // Maximum capacity
        
        [StringLength(500)]
        public string? AccessRequirements { get; set; }
        
        public string? LocationDetails { get; set; } // JSON for location-specific data
        
        [StringLength(20)]
        public string Status { get; set; } = "Active"; // Active, Completed, Inactive
        
        [StringLength(100)]
        public string CreatedBy { get; set; } = string.Empty;
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? LastModifiedDate { get; set; }
        public DateTime? CompletedDate { get; set; }
        
        public int TotalDevices { get; set; } = 0;
        public int CompletedDevices { get; set; } = 0;
        public int DeviceCount { get; set; } = 0;
        public bool IsActive { get; set; } = true;
        
        // Navigation properties
        public List<SurveyDeviceDataModel> Devices { get; set; } = new List<SurveyDeviceDataModel>();
        
        // Calculated properties
        public decimal ProgressPercentage => TotalDevices > 0 ? (CompletedDevices * 100.0m / TotalDevices) : 0;
        public bool IsCompleted => Status == "Completed";
    }

    /// <summary>
    /// Model for Device Data within a Sublocation
    /// </summary>
    public class SurveyDeviceDataModel
    {
        public int DeviceDataId { get; set; }
        public int SurveyId { get; set; }
        public int SublocationId { get; set; }
        public int DeviceModuleId { get; set; }
        public int DeviceId { get; set; }
        
        [Required]
        [StringLength(200)]
        public string DeviceName { get; set; } = string.Empty;
        
        [Required]
        [StringLength(100)]
        public string DeviceType { get; set; } = string.Empty;
        
        [Required]
        [StringLength(100)]
        public string DeviceCategory { get; set; } = string.Empty;
        
        public int Quantity { get; set; } = 1;
        
        [StringLength(50)]
        public string DeviceCondition { get; set; } = "Good";
        
        [StringLength(1000)]
        public string? Notes { get; set; }
        
        public string? FormData { get; set; } // JSON data for device-specific form
        
        [StringLength(20)]
        public string Status { get; set; } = "Pending"; // Pending, Completed
        
        public DateTime? CompletedDate { get; set; }
        
        [StringLength(100)]
        public string CreatedBy { get; set; } = string.Empty;
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? LastModifiedDate { get; set; }
        public bool IsActive { get; set; } = true;
        
        // Navigation properties
        public string SublocationName { get; set; } = string.Empty;
        public string SublocationNumber { get; set; } = string.Empty;
        
        // Calculated properties
        public bool IsCompleted => Status == "Completed";
    }

    /// <summary>
    /// Model for Survey Workflow Steps
    /// </summary>
    public class SurveyWorkflowStepModel
    {
        public int Id { get; set; }
        public int SurveyId { get; set; }
        public int StepNumber { get; set; }
        
        [Required]
        [StringLength(100)]
        public string StepName { get; set; } = string.Empty;
        
        [Required]
        [StringLength(50)]
        public string StepCategory { get; set; } = string.Empty; // Foundation, Device, Sublocation, Final
        
        public int? SublocationId { get; set; }
        public string? FormData { get; set; } // JSON data
        
        [StringLength(20)]
        public string Status { get; set; } = "Pending"; // Pending, Completed, Skipped
        
        public DateTime? CompletedDate { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public bool IsRequired { get; set; } = true;
        public bool IsActive { get; set; } = true;
        
        // Navigation properties
        public string? SublocationName { get; set; }
        public string? SublocationNumber { get; set; }
        
        // Calculated properties
        public bool IsCompleted => Status == "Completed";
        public bool IsPending => Status == "Pending";
    }

    /// <summary>
    /// ViewModel for Sublocation Creation/Editing
    /// </summary>
    public class CreateSublocationViewModel
    {
        public int SurveyId { get; set; }
        public string SurveyNumber { get; set; } = string.Empty;
        public string SurveyName { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Sublocation name is required")]
        [StringLength(200, ErrorMessage = "Sublocation name cannot exceed 200 characters")]
        public string SublocationName { get; set; } = string.Empty;
        
        [StringLength(2000, ErrorMessage = "Description cannot exceed 2000 characters")]
        public string? Description { get; set; }
        
        [StringLength(100)]
        public string? LocationType { get; set; } // Building, Floor, Room, etc.
        
        public int? FloorLevel { get; set; }
        public decimal? Area { get; set; } // Square feet
        public int? Capacity { get; set; } // Maximum capacity
        
        [StringLength(500)]
        public string? AccessRequirements { get; set; }
        
        // Location details
        [StringLength(200)]
        public string? LocationAddress { get; set; }
        
        [StringLength(100)]
        public string? LocationCity { get; set; }
        
        [StringLength(100)]
        public string? LocationArea { get; set; }
        
        [StringLength(50)]
        public string? LocationLatitude { get; set; }
        
        [StringLength(50)]
        public string? LocationLongitude { get; set; }
        
        public List<int> SelectedDeviceIds { get; set; } = new List<int>();
        public List<DeviceSelectionModel> AvailableDevices { get; set; } = new List<DeviceSelectionModel>();
        public List<DeviceModuleGroupModel> DeviceModules { get; set; } = new List<DeviceModuleGroupModel>();
    }

    /// <summary>
    /// Model for Device Selection in Sublocation
    /// </summary>
    public class DeviceSelectionModel
    {
        public int DeviceId { get; set; }
        public int DeviceModuleId { get; set; }
        public string DeviceName { get; set; } = string.Empty;
        public string DeviceType { get; set; } = string.Empty;
        public string DeviceCategory { get; set; } = string.Empty;
        public string ModuleName { get; set; } = string.Empty;
        public bool IsSelected { get; set; } = false;
        public bool IsRequired { get; set; } = false;
        public string? Description { get; set; }
    }

    /// <summary>
    /// Model for Device Module Grouping
    /// </summary>
    public class DeviceModuleGroupModel
    {
        public int ModuleId { get; set; }
        public string ModuleName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public List<DeviceSelectionModel> Devices { get; set; } = new List<DeviceSelectionModel>();
        public bool HasSelectedDevices => Devices.Any(d => d.IsSelected);
    }

    /// <summary>
    /// ViewModel for Sublocation List
    /// </summary>
    public class SublocationListViewModel
    {
        public int SurveyId { get; set; }
        public string SurveyNumber { get; set; } = string.Empty;
        public string SurveyName { get; set; } = string.Empty;
        public string SurveyStatus { get; set; } = string.Empty;
        public string WorkflowStage { get; set; } = string.Empty;
        
        public List<SublocationModel> Sublocations { get; set; } = new List<SublocationModel>();
        
        public int TotalSublocations => Sublocations.Count;
        public int CompletedSublocations => Sublocations.Count(s => s.IsCompleted);
        public int PendingSublocations => Sublocations.Count(s => !s.IsCompleted);
        
        public bool CanAddSublocation => true; // Can always add more sublocations
        public bool CanCompleteeSurvey => CompletedSublocations > 0; // Must have at least one completed sublocation
        
        public decimal OverallProgress => TotalSublocations > 0 ? 
            (CompletedSublocations * 100.0m / TotalSublocations) : 0;
    }



    /// <summary>
    /// ViewModel for Sublocation Details with Device Management
    /// </summary>
    public class SublocationDetailsViewModel
    {
        public SublocationModel Sublocation { get; set; } = new SublocationModel();
        public string SurveyName { get; set; } = string.Empty;
        public List<SurveyDeviceDataModel> SelectedDevices { get; set; } = new List<SurveyDeviceDataModel>();
        public List<DeviceSelectionModel> AvailableDevices { get; set; } = new List<DeviceSelectionModel>();
        
        public int TotalDeviceCount => SelectedDevices.Sum(d => d.Quantity);
        public bool HasDevices => SelectedDevices.Any();
        public bool CanComplete => HasDevices && !Sublocation.IsCompleted;
    }
}