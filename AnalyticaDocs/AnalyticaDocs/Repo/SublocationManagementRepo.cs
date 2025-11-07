using AnalyticaDocs.Models.SurveyorFormModels;
using AnalyticaDocs.Util;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Text.Json;

namespace AnalyticaDocs.Repo
{
    /// <summary>
    /// Repository implementation for Sublocation Management
    /// </summary>
    public class SublocationManagementRepo : ISublocationManagement
    {
        public async Task<(int SublocationId, string SublocationNumber)> CreateSublocationAsync(
            int surveyId, string sublocationName, string? description, 
            string? locationDetails, string createdBy)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DBConnection.ConnectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("SpCreateSublocation", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        
                        cmd.Parameters.AddWithValue("@SurveyId", surveyId);
                        cmd.Parameters.AddWithValue("@SublocationName", sublocationName);
                        cmd.Parameters.AddWithValue("@Description", description ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@LocationDetails", locationDetails ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@CreatedBy", createdBy);
                        
                        // Output parameters
                        SqlParameter sublocationIdParam = new SqlParameter("@SublocationId", SqlDbType.Int) 
                        { Direction = ParameterDirection.Output };
                        SqlParameter sublocationNumberParam = new SqlParameter("@SublocationNumber", SqlDbType.NVarChar, 50) 
                        { Direction = ParameterDirection.Output };
                        
                        cmd.Parameters.Add(sublocationIdParam);
                        cmd.Parameters.Add(sublocationNumberParam);
                        
                        await con.OpenAsync();
                        await cmd.ExecuteNonQueryAsync();
                        
                        int sublocationId = Convert.ToInt32(sublocationIdParam.Value);
                        string sublocationNumber = sublocationNumberParam.Value.ToString() ?? "";
                        
                        return (sublocationId, sublocationNumber);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<bool> UpdateSublocationAsync(SublocationModel sublocation)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DBConnection.ConnectionString))
                {
                    string query = @"UPDATE SurveySublocations 
                                   SET SublocationName = @SublocationName,
                                       Description = @Description,
                                       LocationDetails = @LocationDetails,
                                       LastModifiedDate = GETDATE()
                                   WHERE Id = @Id";
                    
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Id", sublocation.SublocationId);
                        cmd.Parameters.AddWithValue("@SublocationName", sublocation.SublocationName);
                        cmd.Parameters.AddWithValue("@Description", sublocation.Description ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@LocationDetails", sublocation.LocationDetails ?? (object)DBNull.Value);
                        
                        await con.OpenAsync();
                        int rowsAffected = await cmd.ExecuteNonQueryAsync();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<bool> CompleteSublocationAsync(int sublocationId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DBConnection.ConnectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("SpCompleteSublocation", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@SublocationId", sublocationId);
                        
                        await con.OpenAsync();
                        await cmd.ExecuteNonQueryAsync();
                        return true;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<bool> DeleteSublocationAsync(int sublocationId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DBConnection.ConnectionString))
                {
                    string query = @"UPDATE SurveySublocations 
                                   SET IsActive = 0, LastModifiedDate = GETDATE()
                                   WHERE Id = @Id";
                    
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Id", sublocationId);
                        
                        await con.OpenAsync();
                        int rowsAffected = await cmd.ExecuteNonQueryAsync();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<SublocationModel?> GetSublocationByIdAsync(int sublocationId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DBConnection.ConnectionString))
                {
                    string query = @"SELECT Id, SurveyId, SublocationNumber, SublocationName, Description,
                                           LocationDetails, Status, CreatedBy, CreatedDate, LastModifiedDate,
                                           CompletedDate, TotalDevices, CompletedDevices, IsActive
                                    FROM SurveySublocations 
                                    WHERE Id = @Id AND IsActive = 1";
                    
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Id", sublocationId);
                        
                        await con.OpenAsync();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return new SublocationModel
                                {
                                    SublocationId = reader.GetInt32("Id"),
                                    SurveyId = reader.GetInt32("SurveyId"),
                                    SublocationNumber = reader.GetString("SublocationNumber"),
                                    SublocationName = reader.GetString("SublocationName"),
                                    Description = reader.IsDBNull("Description") ? null : reader.GetString("Description"),
                                    LocationDetails = reader.IsDBNull("LocationDetails") ? null : reader.GetString("LocationDetails"),
                                    Status = reader.GetString("Status"),
                                    CreatedBy = reader.GetString("CreatedBy"),
                                    CreatedDate = reader.GetDateTime("CreatedDate"),
                                    LastModifiedDate = reader.IsDBNull("LastModifiedDate") ? null : reader.GetDateTime("LastModifiedDate"),
                                    CompletedDate = reader.IsDBNull("CompletedDate") ? null : reader.GetDateTime("CompletedDate"),
                                    TotalDevices = reader.GetInt32("TotalDevices"),
                                    CompletedDevices = reader.GetInt32("CompletedDevices"),
                                    IsActive = reader.GetBoolean("IsActive")
                                };
                            }
                        }
                    }
                }
                return null;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<SublocationModel>> GetSublocationsBySurveyIdAsync(int surveyId)
        {
            var sublocations = new List<SublocationModel>();
            
            try
            {
                using (SqlConnection con = new SqlConnection(DBConnection.ConnectionString))
                {
                    string query = @"SELECT Id, SurveyId, SublocationNumber, SublocationName, Description,
                                           LocationDetails, Status, CreatedBy, CreatedDate, LastModifiedDate,
                                           CompletedDate, TotalDevices, CompletedDevices, IsActive
                                    FROM SurveySublocations 
                                    WHERE SurveyId = @SurveyId AND IsActive = 1
                                    ORDER BY SublocationNumber";
                    
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@SurveyId", surveyId);
                        
                        await con.OpenAsync();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                sublocations.Add(new SublocationModel
                                {
                                    SublocationId = reader.GetInt32("Id"),
                                    SurveyId = reader.GetInt32("SurveyId"),
                                    SublocationNumber = reader.GetString("SublocationNumber"),
                                    SublocationName = reader.GetString("SublocationName"),
                                    Description = reader.IsDBNull("Description") ? null : reader.GetString("Description"),
                                    LocationDetails = reader.IsDBNull("LocationDetails") ? null : reader.GetString("LocationDetails"),
                                    Status = reader.GetString("Status"),
                                    CreatedBy = reader.GetString("CreatedBy"),
                                    CreatedDate = reader.GetDateTime("CreatedDate"),
                                    LastModifiedDate = reader.IsDBNull("LastModifiedDate") ? null : reader.GetDateTime("LastModifiedDate"),
                                    CompletedDate = reader.IsDBNull("CompletedDate") ? null : reader.GetDateTime("CompletedDate"),
                                    TotalDevices = reader.GetInt32("TotalDevices"),
                                    CompletedDevices = reader.GetInt32("CompletedDevices"),
                                    IsActive = reader.GetBoolean("IsActive")
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
            
            return sublocations;
        }

        public async Task<SublocationListViewModel> GetSublocationListViewModelAsync(int surveyId)
        {
            try
            {
                var sublocations = await GetSublocationsBySurveyIdAsync(surveyId);
                
                // Get survey details
                using (SqlConnection con = new SqlConnection(DBConnection.ConnectionString))
                {
                    string query = @"SELECT SurveyNumber, Status, WorkflowStage
                                    FROM Surveys WHERE Id = @SurveyId";
                    
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@SurveyId", surveyId);
                        
                        await con.OpenAsync();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return new SublocationListViewModel
                                {
                                    SurveyId = surveyId,
                                    SurveyNumber = reader.GetString("SurveyNumber"),
                                    SurveyStatus = reader.GetString("Status"),
                                    WorkflowStage = reader.GetString("WorkflowStage"),
                                    Sublocations = sublocations
                                };
                            }
                        }
                    }
                }
                
                // If survey is not found, return null
                return null;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<bool> AddDeviceToSublocationAsync(int sublocationId, int deviceId, 
            int deviceModuleId, string deviceName, string deviceCategory, string createdBy)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DBConnection.ConnectionString))
                {
                    await con.OpenAsync();
                    int surveyId;

                    // First get survey ID from sublocation
                    string getSurveyIdQuery = "SELECT SurveyId FROM SurveySublocations WHERE Id = @SublocationId";
                    using (SqlCommand cmd = new SqlCommand(getSurveyIdQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@SublocationId", sublocationId);
                        var result = await cmd.ExecuteScalarAsync();
                        surveyId = result != null ? (int)result : 0;
                    }

                    if (surveyId == 0)
                    {
                        // Sublocation not found or has no valid SurveyId
                        return false;
                    }

                    // Insert device data
                    string insertQuery = @"INSERT INTO SurveyDeviceData 
                                 (SurveyId, SublocationId, DeviceModuleId, DeviceId, DeviceName, 
                                  DeviceCategory, Status, CreatedBy, CreatedDate, IsActive)
                                 VALUES 
                                 (@SurveyId, @SublocationId, @DeviceModuleId, @DeviceId, @DeviceName,
                                  @DeviceCategory, 'Pending', @CreatedBy, GETDATE(), 1)";

                    int rowsAffected;
                    using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@SurveyId", surveyId);
                        cmd.Parameters.AddWithValue("@SublocationId", sublocationId);
                        cmd.Parameters.AddWithValue("@DeviceModuleId", deviceModuleId);
                        cmd.Parameters.AddWithValue("@DeviceId", deviceId);
                        cmd.Parameters.AddWithValue("@DeviceName", deviceName);
                        cmd.Parameters.AddWithValue("@DeviceCategory", deviceCategory);
                        cmd.Parameters.AddWithValue("@CreatedBy", createdBy);

                        rowsAffected = await cmd.ExecuteNonQueryAsync();
                    }

                    if (rowsAffected > 0)
                    {
                        // Update sublocation total devices count
                        string updateCountQuery = @"UPDATE SurveySublocations 
                                               SET TotalDevices = TotalDevices + 1,
                                                   LastModifiedDate = GETDATE()
                                               WHERE Id = @SublocationId";

                        using (SqlCommand updateCmd = new SqlCommand(updateCountQuery, con))
                        {
                            updateCmd.Parameters.AddWithValue("@SublocationId", sublocationId);
                            await updateCmd.ExecuteNonQueryAsync();
                        }
                    }

                    return rowsAffected > 0;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<bool> UpdateDeviceDataAsync(int deviceDataId, string formData)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DBConnection.ConnectionString))
                {
                    string query = @"UPDATE SurveyDeviceData 
                                   SET FormData = @FormData, LastModifiedDate = GETDATE()
                                   WHERE Id = @Id";
                    
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Id", deviceDataId);
                        cmd.Parameters.AddWithValue("@FormData", formData);
                        
                        await con.OpenAsync();
                        int rowsAffected = await cmd.ExecuteNonQueryAsync();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<bool> CompleteDeviceAsync(int deviceDataId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DBConnection.ConnectionString))
                {
                    // Update device status and get sublocation ID
                    string updateDeviceQuery = @"UPDATE SurveyDeviceData 
                                               SET Status = 'Completed', 
                                                   CompletedDate = GETDATE(),
                                                   LastModifiedDate = GETDATE()
                                               OUTPUT INSERTED.SublocationId
                                               WHERE Id = @Id AND Status = 'Pending'";
                    
                    using (SqlCommand cmd = new SqlCommand(updateDeviceQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@Id", deviceDataId);
                        
                        await con.OpenAsync();
                        var result = await cmd.ExecuteScalarAsync();

                        if (result != null && result != DBNull.Value)
                        {
                            int sublocationId = Convert.ToInt32(result);

                            // Update sublocation completed devices count
                            string updateCountQuery = @"UPDATE SurveySublocations 
                                                       SET CompletedDevices = CompletedDevices + 1,
                                                           LastModifiedDate = GETDATE()
                                                       WHERE Id = @SublocationId";

                            using (SqlCommand updateCmd = new SqlCommand(updateCountQuery, con))
                            {
                                updateCmd.Parameters.AddWithValue("@SublocationId", sublocationId);
                                await updateCmd.ExecuteNonQueryAsync();
                            }

                            return true;
                        }

                        return false;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<bool> RemoveDeviceFromSublocationAsync(int deviceDataId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DBConnection.ConnectionString))
                {
                    string query = @"UPDATE SurveyDeviceData 
                                   SET IsActive = 0, LastModifiedDate = GETDATE()
                                   WHERE Id = @Id";
                    
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Id", deviceDataId);
                        
                        await con.OpenAsync();
                        int rowsAffected = await cmd.ExecuteNonQueryAsync();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<SurveyDeviceDataModel>> GetDevicesBySublocationIdAsync(int sublocationId)
        {
            var devices = new List<SurveyDeviceDataModel>();
            
            try
            {
                using (SqlConnection con = new SqlConnection(DBConnection.ConnectionString))
                {
                    string query = @"SELECT sdd.Id, sdd.SurveyId, sdd.SublocationId, sdd.DeviceModuleId, 
                                           sdd.DeviceId, sdd.DeviceName, sdd.DeviceCategory, sdd.FormData,
                                           sdd.Status, sdd.CompletedDate, sdd.CreatedBy, sdd.CreatedDate,
                                           sdd.LastModifiedDate, sdd.IsActive,
                                           ss.SublocationName, ss.SublocationNumber
                                    FROM SurveyDeviceData sdd
                                    INNER JOIN SurveySublocations ss ON sdd.SublocationId = ss.Id
                                    WHERE sdd.SublocationId = @SublocationId AND sdd.IsActive = 1
                                    ORDER BY sdd.DeviceName";
                    
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@SublocationId", sublocationId);
                        
                        await con.OpenAsync();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                devices.Add(new SurveyDeviceDataModel
                                {
                                    DeviceDataId = reader.GetInt32("Id"),
                                    SurveyId = reader.GetInt32("SurveyId"),
                                    SublocationId = reader.GetInt32("SublocationId"),
                                    DeviceModuleId = reader.GetInt32("DeviceModuleId"),
                                    DeviceId = reader.GetInt32("DeviceId"),
                                    DeviceName = reader.GetString("DeviceName"),
                                    DeviceCategory = reader.GetString("DeviceCategory"),
                                    FormData = reader.IsDBNull("FormData") ? null : reader.GetString("FormData"),
                                    Status = reader.GetString("Status"),
                                    CompletedDate = reader.IsDBNull("CompletedDate") ? null : reader.GetDateTime("CompletedDate"),
                                    CreatedBy = reader.GetString("CreatedBy"),
                                    CreatedDate = reader.GetDateTime("CreatedDate"),
                                    LastModifiedDate = reader.IsDBNull("LastModifiedDate") ? null : reader.GetDateTime("LastModifiedDate"),
                                    IsActive = reader.GetBoolean("IsActive"),
                                    SublocationName = reader.GetString("SublocationName"),
                                    SublocationNumber = reader.GetString("SublocationNumber")
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
            
            return devices;
        }

        public async Task<List<DeviceSelectionModel>> GetAvailableDevicesAsync()
        {
            var devices = new List<DeviceSelectionModel>();
            
            try
            {
                using (SqlConnection con = new SqlConnection(DBConnection.ConnectionString))
                {
                    string query = @"SELECT d.Id as DeviceId, d.DeviceName, d.DeviceModuleId,
                                           dm.ModuleName, dm.Description as ModuleDescription
                                    FROM Devices d
                                    INNER JOIN DeviceModules dm ON d.DeviceModuleId = dm.Id
                                    WHERE d.IsActive = 1 AND dm.IsActive = 1
                                    ORDER BY dm.ModuleName, d.DeviceName";
                    
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        await con.OpenAsync();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                devices.Add(new DeviceSelectionModel
                                {
                                    DeviceId = reader.GetInt32("DeviceId"),
                                    DeviceModuleId = reader.GetInt32("DeviceModuleId"),
                                    DeviceName = reader.GetString("DeviceName"),
                                    ModuleName = reader.GetString("ModuleName"),
                                    Description = reader.IsDBNull("ModuleDescription") ? null : reader.GetString("ModuleDescription")
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
            
            return devices;
        }

        public async Task<List<DeviceModuleGroupModel>> GetDeviceModuleGroupsAsync()
        {
            var devices = await GetAvailableDevicesAsync();
            
            return devices.GroupBy(d => new { d.DeviceModuleId, d.ModuleName, d.Description })
                         .Select(g => new DeviceModuleGroupModel
                         {
                             ModuleId = g.Key.DeviceModuleId,
                             ModuleName = g.Key.ModuleName,
                             Description = g.Key.Description,
                             Devices = g.ToList()
                         })
                         .OrderBy(m => m.ModuleName)
                         .ToList();
        }

        // Placeholder implementations for remaining methods
        public async Task<bool> InitializeSurveyWorkflowAsync(int surveyId)
        {
            // This is handled by the stored procedure SpInitializeSurveyWorkflow
            // which is called when a survey is created
            return await Task.FromResult(true);
        }

        public async Task<bool> CompleteWorkflowStepAsync(int surveyId, int stepNumber, 
            string stepName, string? formData = null, int? sublocationId = null)
        {
            // Implementation for workflow step completion
            return await Task.FromResult(true);
        }

        public async Task<List<SurveyWorkflowStepModel>> GetWorkflowStepsAsync(int surveyId)
        {
            // Implementation for getting workflow steps
            return await Task.FromResult(new List<SurveyWorkflowStepModel>());
        }

        public async Task<SurveyWorkflowStepModel?> GetNextPendingStepAsync(int surveyId)
        {
            // Implementation for getting next pending step
            return await Task.FromResult<SurveyWorkflowStepModel?>(null);
        }

        public async Task<SurveyCompletionViewModel> GetSurveyCompletionViewModelAsync(int surveyId)
        {
            // Implementation for survey completion view model
            return await Task.FromResult(new SurveyCompletionViewModel { SurveyId = surveyId });
        }

        public async Task<bool> FinalizeSurveyAsync(int surveyId)
        {
            // Implementation for survey finalization
            return await Task.FromResult(true);
        }

        public async Task<Dictionary<string, object>> GetSurveyStatisticsAsync(int surveyId)
        {
            // Implementation for survey statistics
            return await Task.FromResult(new Dictionary<string, object>());
        }

        public async Task<bool> GenerateExcelReportAsync(int surveyId, string filePath)
        {
            // Implementation for Excel report generation
            return await Task.FromResult(true);
        }
    }
}