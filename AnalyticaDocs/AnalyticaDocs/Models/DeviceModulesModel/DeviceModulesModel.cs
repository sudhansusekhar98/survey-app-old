using System.ComponentModel.DataAnnotations;

namespace AnalyticaDocs.Models.DeviceModulesModel
{
    /// <summary>
    /// Base model for Device Modules used in the admin CRUD operations
    /// </summary>
    public class DeviceModuleModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Module name is required")]
        [StringLength(100, ErrorMessage = "Module name cannot exceed 100 characters")]
        public string ModuleName { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string? ModifiedBy { get; set; }
    }

    /// <summary>
    /// ViewModel for Device Module Management page (Index)
    /// </summary>
    public class DeviceModuleManagementViewModel
    {
        public List<DeviceModuleListItem> AllModules { get; set; } = new List<DeviceModuleListItem>();
        public int TotalModules { get; set; }
        public int TotalActiveModules { get; set; }
        public int TotalInactiveModules { get; set; }
    }

    /// <summary>
    /// ViewModel for Create/Edit operations
    /// </summary>
    public class DeviceModuleCRUDViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Module name is required")]
        [StringLength(100, ErrorMessage = "Module name cannot exceed 100 characters")]
        public string ModuleName { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;
    }

    /// <summary>
    /// List item for displaying modules in table
    /// </summary>
    public class DeviceModuleListItem
    {
        public int Id { get; set; }
        public string ModuleName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
    }
}
