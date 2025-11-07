using System.ComponentModel.DataAnnotations;

namespace AnalyticaDocs.Models.DeviceModulesModel
{
    /// <summary>
    /// Device model - represents individual devices under each DeviceModule
    /// </summary>
    public class DeviceModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Device Module is required")]
        public int DeviceModuleId { get; set; }

        [Required(ErrorMessage = "Device name is required")]
        [StringLength(200, ErrorMessage = "Device name cannot exceed 200 characters")]
        public string DeviceName { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "Device code cannot exceed 50 characters")]
        public string? DeviceCode { get; set; }

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }

        [StringLength(1000, ErrorMessage = "Specifications cannot exceed 1000 characters")]
        public string? Specifications { get; set; }

        public bool IsActive { get; set; } = true;

        public int DisplayOrder { get; set; } = 0;

        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string? ModifiedBy { get; set; }

        // Navigation property
        public string? DeviceModuleName { get; set; }
    }

    /// <summary>
    /// ViewModel for Device dropdown selections
    /// </summary>
    public class DeviceSelectItem
    {
        public int Id { get; set; }
        public string DeviceName { get; set; } = string.Empty;
        public string? DeviceCode { get; set; }
        public int DeviceModuleId { get; set; }
    }

    /// <summary>
    /// ViewModel for Device Management page
    /// </summary>
    public class DeviceManagementViewModel
    {
        public List<DeviceListItem> AllDevices { get; set; } = new List<DeviceListItem>();
        public int TotalDevices { get; set; }
        public int TotalActiveDevices { get; set; }
        public int TotalInactiveDevices { get; set; }
        
        // For filtering by module
        public int? SelectedModuleId { get; set; }
        public List<DeviceModuleSelectItem> AvailableModules { get; set; } = new List<DeviceModuleSelectItem>();
    }

    /// <summary>
    /// List item for displaying devices in table
    /// </summary>
    public class DeviceListItem
    {
        public int Id { get; set; }
        public int DeviceModuleId { get; set; }
        public string DeviceModuleName { get; set; } = string.Empty;
        public string DeviceName { get; set; } = string.Empty;
        public string? DeviceCode { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public int DisplayOrder { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
    }

    /// <summary>
    /// ViewModel for Create/Edit operations
    /// </summary>
    public class DeviceCRUDViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Device Module is required")]
        public int DeviceModuleId { get; set; }

        [Required(ErrorMessage = "Device name is required")]
        [StringLength(200, ErrorMessage = "Device name cannot exceed 200 characters")]
        public string DeviceName { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "Device code cannot exceed 50 characters")]
        public string? DeviceCode { get; set; }

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }

        [StringLength(1000, ErrorMessage = "Specifications cannot exceed 1000 characters")]
        public string? Specifications { get; set; }

        public bool IsActive { get; set; } = true;

        public int DisplayOrder { get; set; } = 0;

        // For dropdown
        public List<DeviceModuleSelectItem> AvailableModules { get; set; } = new List<DeviceModuleSelectItem>();
    }

    /// <summary>
    /// Module select item for dropdown
    /// </summary>
    public class DeviceModuleSelectItem
    {
        public int Id { get; set; }
        public string ModuleName { get; set; } = string.Empty;
    }
}
