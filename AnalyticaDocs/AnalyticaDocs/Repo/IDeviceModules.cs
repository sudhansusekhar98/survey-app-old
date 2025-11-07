using AnalyticaDocs.Models.DeviceModulesModel;

namespace AnalyticaDocs.Repo
{
    public interface IDeviceModules
    {
        /// <summary>
        /// Get all device modules
        /// </summary>
        List<DeviceModuleModel> GetAllModules();

        /// <summary>
        /// Get device module by Id
        /// </summary>
        DeviceModuleModel? GetModuleById(int id);

        /// <summary>
        /// Get only active device modules
        /// </summary>
        List<DeviceModuleModel> GetActiveModules();

        /// <summary>
        /// Get active modules as select items for dropdown
        /// </summary>
        List<DeviceModuleSelectItem> GetModulesForDropdown();

        /// <summary>
        /// Add new device module
        /// </summary>
        bool AddModule(DeviceModuleModel module);

        /// <summary>
        /// Update existing device module
        /// </summary>
        bool UpdateModule(DeviceModuleModel module);

        /// <summary>
        /// Delete device module (soft delete - sets IsActive to false)
        /// </summary>
        bool DeleteModule(int id, string modifiedBy);

        /// <summary>
        /// Get device module by module code
        /// </summary>
        Task<DeviceModuleModel?> GetModuleByCodeAsync(string moduleCode);

        /// <summary>
        /// Get devices by module ID
        /// </summary>
        Task<List<DeviceModel>> GetDevicesByModuleIdAsync(int moduleId);
    }
}
