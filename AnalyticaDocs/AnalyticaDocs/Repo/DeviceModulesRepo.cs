using AnalyticaDocs.Models.DeviceModulesModel;
using AnalyticaDocs.Util;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AnalyticaDocs.Repo
{
    public class DeviceModulesRepo : IDeviceModules
    {
        /// <summary>
        /// Get all device modules from database
        /// </summary>
        public List<DeviceModuleModel> GetAllModules()
        {
            var modules = new List<DeviceModuleModel>();
            
            try
            {
                using var con = new SqlConnection(DBConnection.ConnectionString);
                using var cmd = new SqlCommand("dbo.SpDeviceModules", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SpType", 1); // Get All
                
                con.Open();
                using var reader = cmd.ExecuteReader();
                
                while (reader.Read())
                {
                    modules.Add(new DeviceModuleModel
                    {
                        Id = reader.GetInt32(reader.GetOrdinal("Id")),
                        ModuleName = reader.GetString(reader.GetOrdinal("ModuleName")),
                        Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                        IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                        CreatedDate = reader.IsDBNull(reader.GetOrdinal("CreatedDate")) ? null : reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
                        CreatedBy = reader.IsDBNull(reader.GetOrdinal("CreatedBy")) ? null : reader.GetString(reader.GetOrdinal("CreatedBy")),
                        ModifiedDate = reader.IsDBNull(reader.GetOrdinal("ModifiedDate")) ? null : reader.GetDateTime(reader.GetOrdinal("ModifiedDate")),
                        ModifiedBy = reader.IsDBNull(reader.GetOrdinal("ModifiedBy")) ? null : reader.GetString(reader.GetOrdinal("ModifiedBy"))
                    });
                }
            }
            catch (Exception)
            {
                throw;
            }
            
            return modules;
        }

        /// <summary>
        /// Get device module by Id
        /// </summary>
        public DeviceModuleModel? GetModuleById(int id)
        {
            DeviceModuleModel? module = null;
            
            try
            {
                using var con = new SqlConnection(DBConnection.ConnectionString);
                using var cmd = new SqlCommand("dbo.SpDeviceModules", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SpType", 2); // Get By Id
                cmd.Parameters.AddWithValue("@Id", id);
                
                con.Open();
                using var reader = cmd.ExecuteReader();
                
                if (reader.Read())
                {
                    module = new DeviceModuleModel
                    {
                        Id = reader.GetInt32(reader.GetOrdinal("Id")),
                        ModuleName = reader.GetString(reader.GetOrdinal("ModuleName")),
                        Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                        IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                        CreatedDate = reader.IsDBNull(reader.GetOrdinal("CreatedDate")) ? null : reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
                        CreatedBy = reader.IsDBNull(reader.GetOrdinal("CreatedBy")) ? null : reader.GetString(reader.GetOrdinal("CreatedBy")),
                        ModifiedDate = reader.IsDBNull(reader.GetOrdinal("ModifiedDate")) ? null : reader.GetDateTime(reader.GetOrdinal("ModifiedDate")),
                        ModifiedBy = reader.IsDBNull(reader.GetOrdinal("ModifiedBy")) ? null : reader.GetString(reader.GetOrdinal("ModifiedBy"))
                    };
                }
            }
            catch (Exception)
            {
                throw;
            }
            
            return module;
        }

        /// <summary>
        /// Get only active device modules
        /// </summary>
        public List<DeviceModuleModel> GetActiveModules()
        {
            var modules = new List<DeviceModuleModel>();
            
            try
            {
                using var con = new SqlConnection(DBConnection.ConnectionString);
                using var cmd = new SqlCommand("dbo.SpDeviceModules", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SpType", 3); // Get Active
                
                con.Open();
                using var reader = cmd.ExecuteReader();
                
                while (reader.Read())
                {
                    modules.Add(new DeviceModuleModel
                    {
                        Id = reader.GetInt32(reader.GetOrdinal("Id")),
                        ModuleName = reader.GetString(reader.GetOrdinal("ModuleName")),
                        Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                        IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                        CreatedDate = reader.IsDBNull(reader.GetOrdinal("CreatedDate")) ? null : reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
                        CreatedBy = reader.IsDBNull(reader.GetOrdinal("CreatedBy")) ? null : reader.GetString(reader.GetOrdinal("CreatedBy")),
                        ModifiedDate = reader.IsDBNull(reader.GetOrdinal("ModifiedDate")) ? null : reader.GetDateTime(reader.GetOrdinal("ModifiedDate")),
                        ModifiedBy = reader.IsDBNull(reader.GetOrdinal("ModifiedBy")) ? null : reader.GetString(reader.GetOrdinal("ModifiedBy"))
                    });
                }
            }
            catch (Exception)
            {
                throw;
            }
            
            return modules;
        }

        /// <summary>
        /// Get active modules as select items for dropdown
        /// </summary>
        public List<DeviceModuleSelectItem> GetModulesForDropdown()
        {
            var selectItems = new List<DeviceModuleSelectItem>();
            
            try
            {
                using var con = new SqlConnection(DBConnection.ConnectionString);
                using var cmd = new SqlCommand("dbo.SpDeviceModules", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SpType", 3); // Get Active
                
                con.Open();
                using var reader = cmd.ExecuteReader();
                
                while (reader.Read())
                {
                    selectItems.Add(new DeviceModuleSelectItem
                    {
                        Id = reader.GetInt32(reader.GetOrdinal("Id")),
                        ModuleName = reader.GetString(reader.GetOrdinal("ModuleName"))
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
        /// Add new device module
        /// </summary>
        public bool AddModule(DeviceModuleModel module)
        {
            try
            {
                using var con = new SqlConnection(DBConnection.ConnectionString);
                using var cmd = new SqlCommand("dbo.SpDeviceModules", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SpType", 4); // Insert
                cmd.Parameters.AddWithValue("@ModuleName", module.ModuleName);
                cmd.Parameters.AddWithValue("@Description", (object?)module.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IsActive", module.IsActive);
                cmd.Parameters.AddWithValue("@CreatedBy", (object?)module.CreatedBy ?? DBNull.Value);
                
                con.Open();
                var result = cmd.ExecuteScalar();
                
                if (result != null && result != DBNull.Value)
                {
                    module.Id = Convert.ToInt32(result);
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
        /// Update existing device module
        /// </summary>
        public bool UpdateModule(DeviceModuleModel module)
        {
            try
            {
                using var con = new SqlConnection(DBConnection.ConnectionString);
                using var cmd = new SqlCommand("dbo.SpDeviceModules", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SpType", 5); // Update
                cmd.Parameters.AddWithValue("@Id", module.Id);
                cmd.Parameters.AddWithValue("@ModuleName", module.ModuleName);
                cmd.Parameters.AddWithValue("@Description", (object?)module.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IsActive", module.IsActive);
                cmd.Parameters.AddWithValue("@ModifiedBy", (object?)module.ModifiedBy ?? DBNull.Value);
                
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
        /// Delete device module (soft delete)
        /// </summary>
        public bool DeleteModule(int id, string modifiedBy)
        {
            try
            {
                using var con = new SqlConnection(DBConnection.ConnectionString);
                using var cmd = new SqlCommand("dbo.SpDeviceModules", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SpType", 6); // Delete (Soft)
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
        /// Get device module by module code
        /// </summary>
        public async Task<DeviceModuleModel?> GetModuleByCodeAsync(string moduleCode)
        {
            try
            {
                using var con = new SqlConnection(DBConnection.ConnectionString);
                
                // Direct query since stored procedure doesn't support module code lookup
                string query = @"
                    SELECT 
                        Id, 
                        ModuleName, 
                        Description, 
                        IsActive, 
                        CreatedDate, 
                        CreatedBy,
                        ModifiedDate,
                        ModifiedBy
                    FROM DeviceModules 
                    WHERE ModuleName LIKE '%' + @ModuleCode + '%' 
                    AND IsActive = 1";

                using var cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ModuleCode", moduleCode);

                await con.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    return new DeviceModuleModel
                    {
                        Id = reader.GetInt32(reader.GetOrdinal("Id")),
                        ModuleName = reader.GetString(reader.GetOrdinal("ModuleName")),
                        Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? string.Empty : reader.GetString(reader.GetOrdinal("Description")),
                        IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                        CreatedBy = reader.IsDBNull(reader.GetOrdinal("CreatedBy")) ? string.Empty : reader.GetString(reader.GetOrdinal("CreatedBy")),
                        CreatedDate = reader.IsDBNull(reader.GetOrdinal("CreatedDate")) ? null : reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
                        ModifiedBy = reader.IsDBNull(reader.GetOrdinal("ModifiedBy")) ? string.Empty : reader.GetString(reader.GetOrdinal("ModifiedBy")),
                        ModifiedDate = reader.IsDBNull(reader.GetOrdinal("ModifiedDate")) ? null : reader.GetDateTime(reader.GetOrdinal("ModifiedDate"))
                    };
                }

                return null;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get devices by module ID
        /// </summary>
        public async Task<List<DeviceModel>> GetDevicesByModuleIdAsync(int moduleId)
        {
            var devices = new List<DeviceModel>();

            try
            {
                using var con = new SqlConnection(DBConnection.ConnectionString);
                using var cmd = new SqlCommand("dbo.SpDevices", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SpType", 3); // Get by Module ID (SpType 3)
                cmd.Parameters.AddWithValue("@DeviceModuleId", moduleId);

                await con.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    devices.Add(new DeviceModel
                    {
                        Id = reader.GetInt32(reader.GetOrdinal("Id")),
                        DeviceModuleId = reader.GetInt32(reader.GetOrdinal("DeviceModuleId")),
                        DeviceName = reader.GetString(reader.GetOrdinal("DeviceName")),
                        DeviceCode = reader.IsDBNull(reader.GetOrdinal("DeviceCode")) ? string.Empty : reader.GetString(reader.GetOrdinal("DeviceCode")),
                        Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? string.Empty : reader.GetString(reader.GetOrdinal("Description")),
                        IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                        DisplayOrder = reader.IsDBNull(reader.GetOrdinal("DisplayOrder")) ? 0 : reader.GetInt32(reader.GetOrdinal("DisplayOrder")),
                        CreatedBy = reader.IsDBNull(reader.GetOrdinal("CreatedBy")) ? string.Empty : reader.GetString(reader.GetOrdinal("CreatedBy")),
                        CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate"))
                    });
                }

                return devices;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
