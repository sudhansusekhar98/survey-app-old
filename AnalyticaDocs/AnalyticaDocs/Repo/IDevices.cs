using AnalyticaDocs.Models.DeviceModulesModel;

namespace AnalyticaDocs.Repo
{
    public interface IDevices
    {
        /// <summary>
        /// Get all devices
        /// </summary>
        List<DeviceModel> GetAllDevices();

        /// <summary>
        /// Get device by Id
        /// </summary>
        DeviceModel? GetDeviceById(int id);

        /// <summary>
        /// Get devices by module Id
        /// </summary>
        List<DeviceModel> GetDevicesByModuleId(int moduleId);

        /// <summary>
        /// Get only active devices
        /// </summary>
        List<DeviceModel> GetActiveDevices();

        /// <summary>
        /// Get active devices by module Id
        /// </summary>
        List<DeviceModel> GetActiveDevicesByModuleId(int moduleId);

        /// <summary>
        /// Get devices as select items for dropdown (filtered by module)
        /// </summary>
        List<DeviceSelectItem> GetDevicesForDropdown(int moduleId);

        /// <summary>
        /// Add new device
        /// </summary>
        bool AddDevice(DeviceModel device);

        /// <summary>
        /// Update existing device
        /// </summary>
        bool UpdateDevice(DeviceModel device);

        /// <summary>
        /// Delete device (soft delete - sets IsActive to false)
        /// </summary>
        bool DeleteDevice(int id, string modifiedBy);
    }
}
