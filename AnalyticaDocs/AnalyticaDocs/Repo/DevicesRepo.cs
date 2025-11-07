using AnalyticaDocs.Models.DeviceModulesModel;
using AnalyticaDocs.Util;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AnalyticaDocs.Repo
{
    public class DevicesRepo : IDevices
    {
        /// <summary>
        /// Get all devices from database
        /// </summary>
        public List<DeviceModel> GetAllDevices()
        {
            var devices = new List<DeviceModel>();
            
            try
            {
                using var con = new SqlConnection(DBConnection.ConnectionString);
                using var cmd = new SqlCommand("dbo.SpDevices", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SpType", 1); // Get All
                
                con.Open();
                using var reader = cmd.ExecuteReader();
                
                while (reader.Read())
                {
                    devices.Add(MapDeviceFromReader(reader));
                }
            }
            catch (Exception)
            {
                throw;
            }
            
            return devices;
        }

        /// <summary>
        /// Get device by Id
        /// </summary>
        public DeviceModel? GetDeviceById(int id)
        {
            DeviceModel? device = null;
            
            try
            {
                using var con = new SqlConnection(DBConnection.ConnectionString);
                using var cmd = new SqlCommand("dbo.SpDevices", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SpType", 2); // Get By Id
                cmd.Parameters.AddWithValue("@Id", id);
                
                con.Open();
                using var reader = cmd.ExecuteReader();
                
                if (reader.Read())
                {
                    device = MapDeviceFromReader(reader);
                }
            }
            catch (Exception)
            {
                throw;
            }
            
            return device;
        }

        /// <summary>
        /// Get devices by module Id
        /// </summary>
        public List<DeviceModel> GetDevicesByModuleId(int moduleId)
        {
            var devices = new List<DeviceModel>();
            
            try
            {
                using var con = new SqlConnection(DBConnection.ConnectionString);
                using var cmd = new SqlCommand("dbo.SpDevices", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SpType", 3); // Get By Module Id
                cmd.Parameters.AddWithValue("@DeviceModuleId", moduleId);
                
                con.Open();
                using var reader = cmd.ExecuteReader();
                
                while (reader.Read())
                {
                    devices.Add(MapDeviceFromReader(reader));
                }
            }
            catch (Exception)
            {
                throw;
            }
            
            return devices;
        }

        /// <summary>
        /// Get only active devices
        /// </summary>
        public List<DeviceModel> GetActiveDevices()
        {
            var devices = new List<DeviceModel>();
            
            try
            {
                using var con = new SqlConnection(DBConnection.ConnectionString);
                using var cmd = new SqlCommand("dbo.SpDevices", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SpType", 4); // Get Active
                
                con.Open();
                using var reader = cmd.ExecuteReader();
                
                while (reader.Read())
                {
                    devices.Add(MapDeviceFromReader(reader));
                }
            }
            catch (Exception)
            {
                throw;
            }
            
            return devices;
        }

        /// <summary>
        /// Get active devices by module Id
        /// </summary>
        public List<DeviceModel> GetActiveDevicesByModuleId(int moduleId)
        {
            var devices = new List<DeviceModel>();
            
            try
            {
                using var con = new SqlConnection(DBConnection.ConnectionString);
                using var cmd = new SqlCommand("dbo.SpDevices", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SpType", 5); // Get Active By Module Id
                cmd.Parameters.AddWithValue("@DeviceModuleId", moduleId);
                
                con.Open();
                using var reader = cmd.ExecuteReader();
                
                while (reader.Read())
                {
                    devices.Add(MapDeviceFromReader(reader));
                }
            }
            catch (Exception)
            {
                throw;
            }
            
            return devices;
        }

        /// <summary>
        /// Get devices as select items for dropdown (filtered by module)
        /// </summary>
        public List<DeviceSelectItem> GetDevicesForDropdown(int moduleId)
        {
            var selectItems = new List<DeviceSelectItem>();
            
            try
            {
                using var con = new SqlConnection(DBConnection.ConnectionString);
                using var cmd = new SqlCommand("dbo.SpDevices", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SpType", 5); // Get Active By Module Id
                cmd.Parameters.AddWithValue("@DeviceModuleId", moduleId);
                
                con.Open();
                using var reader = cmd.ExecuteReader();
                
                while (reader.Read())
                {
                    selectItems.Add(new DeviceSelectItem
                    {
                        Id = reader.GetInt32(reader.GetOrdinal("Id")),
                        DeviceName = reader.GetString(reader.GetOrdinal("DeviceName")),
                        DeviceCode = reader.IsDBNull(reader.GetOrdinal("DeviceCode")) ? null : reader.GetString(reader.GetOrdinal("DeviceCode")),
                        DeviceModuleId = reader.GetInt32(reader.GetOrdinal("DeviceModuleId"))
                    });
                }
            }
            catch (Exception)
            {
                throw;
            }
            
            return selectItems;
        }

        /// <summary>
        /// Add new device
        /// </summary>
        public bool AddDevice(DeviceModel device)
        {
            try
            {
                using var con = new SqlConnection(DBConnection.ConnectionString);
                using var cmd = new SqlCommand("dbo.SpDevices", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SpType", 6); // Insert
                cmd.Parameters.AddWithValue("@DeviceModuleId", device.DeviceModuleId);
                cmd.Parameters.AddWithValue("@DeviceName", device.DeviceName);
                cmd.Parameters.AddWithValue("@DeviceCode", (object?)device.DeviceCode ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Description", (object?)device.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Specifications", (object?)device.Specifications ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IsActive", device.IsActive);
                cmd.Parameters.AddWithValue("@DisplayOrder", device.DisplayOrder);
                cmd.Parameters.AddWithValue("@CreatedBy", (object?)device.CreatedBy ?? DBNull.Value);
                
                con.Open();
                var result = cmd.ExecuteScalar();
                
                if (result != null && result != DBNull.Value)
                {
                    device.Id = Convert.ToInt32(result);
                    return true;
                }
                
                return false;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Update existing device
        /// </summary>
        public bool UpdateDevice(DeviceModel device)
        {
            try
            {
                using var con = new SqlConnection(DBConnection.ConnectionString);
                using var cmd = new SqlCommand("dbo.SpDevices", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SpType", 7); // Update
                cmd.Parameters.AddWithValue("@Id", device.Id);
                cmd.Parameters.AddWithValue("@DeviceModuleId", device.DeviceModuleId);
                cmd.Parameters.AddWithValue("@DeviceName", device.DeviceName);
                cmd.Parameters.AddWithValue("@DeviceCode", (object?)device.DeviceCode ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Description", (object?)device.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Specifications", (object?)device.Specifications ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IsActive", device.IsActive);
                cmd.Parameters.AddWithValue("@DisplayOrder", device.DisplayOrder);
                cmd.Parameters.AddWithValue("@ModifiedBy", (object?)device.ModifiedBy ?? DBNull.Value);
                
                con.Open();
                var result = cmd.ExecuteScalar();
                
                return result != null && Convert.ToInt32(result) > 0;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Delete device (soft delete)
        /// </summary>
        public bool DeleteDevice(int id, string modifiedBy)
        {
            try
            {
                using var con = new SqlConnection(DBConnection.ConnectionString);
                using var cmd = new SqlCommand("dbo.SpDevices", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SpType", 8); // Delete (Soft)
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@ModifiedBy", modifiedBy);
                
                con.Open();
                var result = cmd.ExecuteScalar();
                
                return result != null && Convert.ToInt32(result) > 0;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Helper method to map SqlDataReader to DeviceModel
        /// </summary>
        private DeviceModel MapDeviceFromReader(SqlDataReader reader)
        {
            return new DeviceModel
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                DeviceModuleId = reader.GetInt32(reader.GetOrdinal("DeviceModuleId")),
                DeviceName = reader.GetString(reader.GetOrdinal("DeviceName")),
                DeviceCode = reader.IsDBNull(reader.GetOrdinal("DeviceCode")) ? null : reader.GetString(reader.GetOrdinal("DeviceCode")),
                Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                Specifications = reader.IsDBNull(reader.GetOrdinal("Specifications")) ? null : reader.GetString(reader.GetOrdinal("Specifications")),
                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                DisplayOrder = reader.GetInt32(reader.GetOrdinal("DisplayOrder")),
                CreatedDate = reader.IsDBNull(reader.GetOrdinal("CreatedDate")) ? null : reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
                CreatedBy = reader.IsDBNull(reader.GetOrdinal("CreatedBy")) ? null : reader.GetString(reader.GetOrdinal("CreatedBy")),
                ModifiedDate = reader.IsDBNull(reader.GetOrdinal("ModifiedDate")) ? null : reader.GetDateTime(reader.GetOrdinal("ModifiedDate")),
                ModifiedBy = reader.IsDBNull(reader.GetOrdinal("ModifiedBy")) ? null : reader.GetString(reader.GetOrdinal("ModifiedBy")),
                DeviceModuleName = reader.GetString(reader.GetOrdinal("DeviceModuleName"))
            };
        }
    }
}
