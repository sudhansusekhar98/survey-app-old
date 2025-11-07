using AnalyticaDocs.Models;
using AnalyticaDocs.Util;
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Threading.Tasks;

namespace AnalyticaDocs.Repo
{
    public class SurveyTrackingRepo : ISurveyTracking
    {
        public async Task DeleteSurveyAsync(int surveyId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DBConnection.ConnectionString))
                {
                    string query = "DELETE FROM Surveys WHERE Id = @SurveyId";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@SurveyId", surveyId);
                        await con.OpenAsync();
                        await cmd.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<(int SurveyId, string SurveyNumber)> CreateOrGetSurveyAsync(string createdBy)
        {
            int surveyId = 0;
            string surveyNumber = string.Empty;

            try
            {
                using (SqlConnection con = new SqlConnection(DBConnection.ConnectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("SpCreateOrGetSurvey", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@CreatedBy", createdBy);
                        
                        SqlParameter surveyIdParam = new SqlParameter("@SurveyId", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };
                        cmd.Parameters.Add(surveyIdParam);
                        
                        SqlParameter surveyNumberParam = new SqlParameter("@SurveyNumber", SqlDbType.NVarChar, 50)
                        {
                            Direction = ParameterDirection.Output
                        };
                        cmd.Parameters.Add(surveyNumberParam);

                        await con.OpenAsync();
                        await cmd.ExecuteNonQueryAsync();

                        surveyId = surveyIdParam.Value != DBNull.Value ? (int)surveyIdParam.Value : 0;
                        surveyNumber = surveyNumberParam.Value != DBNull.Value ? surveyNumberParam.Value.ToString() ?? "" : "";
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return (surveyId, surveyNumber);
        }

        public async Task UpdateSurveyStepAsync(int surveyId, int stepNumber, string stepName, string? formData = null)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DBConnection.ConnectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("SpUpdateSurveyStep", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@SurveyId", surveyId);
                        cmd.Parameters.AddWithValue("@StepNumber", stepNumber);
                        cmd.Parameters.AddWithValue("@StepName", stepName);
                        cmd.Parameters.AddWithValue("@FormData", (object?)formData ?? DBNull.Value);

                        await con.OpenAsync();
                        await cmd.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<DashboardStatsModel> GetDashboardStatsAsync(string userId, string userRole)
        {
            var stats = new DashboardStatsModel();

            try
            {
                using (SqlConnection con = new SqlConnection(DBConnection.ConnectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("SpGetDashboardStats", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@UserId", userId);
                        cmd.Parameters.AddWithValue("@UserRole", userRole);

                        await con.OpenAsync();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            // First result set: Statistics
                            if (await reader.ReadAsync())
                            {
                                stats.TotalCompleted = reader.GetInt32(0);
                                stats.TotalPending = reader.GetInt32(1);
                                stats.TotalSurveys = reader.GetInt32(2);
                                stats.TotalUsers = reader.GetInt32(3);
                            }

                            // Second result set: Recent surveys
                            if (await reader.NextResultAsync())
                            {
                                while (await reader.ReadAsync())
                                {
                                    stats.RecentSurveys.Add(new SurveyModel
                                    {
                                        Id = reader.GetInt32(reader.GetOrdinal("Id")),
                                        SurveyNumber = reader.GetString(reader.GetOrdinal("SurveyNumber")),
                                        CreatedBy = reader.GetString(reader.GetOrdinal("CreatedBy")),
                                        CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
                                        Status = reader.GetString(reader.GetOrdinal("Status")),
                                        CompletedSteps = reader.GetInt32(reader.GetOrdinal("CompletedSteps")),
                                        TotalSteps = reader.GetInt32(reader.GetOrdinal("TotalSteps"))
                                    });
                                }
                            }
                        }
                    }
                }
                // Fetch recent notices
                var noticeBoardRepo = new NoticeBoardRepo();
                stats.RecentNotices = await noticeBoardRepo.GetRecentNotices(4);
            }
            catch (Exception)
            {
                throw;
            }

            return stats;
        }

        public async Task<SurveyModel?> GetSurveyByIdAsync(int surveyId)
        {
            SurveyModel? survey = null;

            try
            {
                using (SqlConnection con = new SqlConnection(DBConnection.ConnectionString))
                {
                    string query = @"SELECT Id, SurveyNumber, CreatedBy, CreatedDate, LastModifiedDate, 
                                    Status, CompletedDate, TotalSteps, CompletedSteps, IsActive 
                                    FROM Surveys WHERE Id = @SurveyId";
                    
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@SurveyId", surveyId);

                        await con.OpenAsync();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                survey = new SurveyModel
                                {
                                    Id = reader.GetInt32(0),
                                    SurveyNumber = reader.GetString(1),
                                    CreatedBy = reader.GetString(2),
                                    CreatedDate = reader.GetDateTime(3),
                                    LastModifiedDate = reader.IsDBNull(4) ? null : reader.GetDateTime(4),
                                    Status = reader.GetString(5),
                                    CompletedDate = reader.IsDBNull(6) ? null : reader.GetDateTime(6),
                                    TotalSteps = reader.GetInt32(7),
                                    CompletedSteps = reader.GetInt32(8),
                                    IsActive = reader.GetBoolean(9)
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return survey;
        }

        public async Task<(int SurveyId, string SurveyNumber)> CreateNewSurvey(string createdBy)
        {
            // Use the existing SpCreateOrGetSurvey but we want to always create a new survey
            // We'll just call it directly since we want fresh surveys each time
            return await CreateOrGetSurveyAsync(createdBy, forceNew: true);
        }

        /// <summary>
        /// Create or get survey - with option to force new survey creation
        /// </summary>
        public async Task<(int SurveyId, string SurveyNumber)> CreateOrGetSurveyAsync(string createdBy, bool forceNew = false)
        {
            int surveyId = 0;
            string surveyNumber = string.Empty;

            try
            {
                using (SqlConnection con = new SqlConnection(DBConnection.ConnectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("SpCreateOrGetSurvey", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@CreatedBy", createdBy);

                        SqlParameter surveyIdParam = new SqlParameter("@SurveyId", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };
                        cmd.Parameters.Add(surveyIdParam);

                        SqlParameter surveyNumberParam = new SqlParameter("@SurveyNumber", SqlDbType.NVarChar, 50)
                        {
                            Direction = ParameterDirection.Output
                        };
                        cmd.Parameters.Add(surveyNumberParam);

                        await con.OpenAsync();
                        await cmd.ExecuteNonQueryAsync();

                        surveyId = surveyIdParam.Value != DBNull.Value ? (int)surveyIdParam.Value : 0;
                        surveyNumber = surveyNumberParam.Value != DBNull.Value ? surveyNumberParam.Value.ToString() ?? "" : "";

                        // If forceNew is true and we got an existing survey, complete it and create a new one
                        if (forceNew && surveyId > 0)
                        {
                            // Check if this is an existing pending survey
                            using (SqlCommand checkCmd = new SqlCommand(
                                "SELECT Status FROM Surveys WHERE Id = @SurveyId", con))
                            {
                                checkCmd.Parameters.AddWithValue("@SurveyId", surveyId);
                                var status = await checkCmd.ExecuteScalarAsync();
                                
                                if (status != null && status.ToString() == "Pending")
                                {
                                    // This is a reused pending survey, but we want a new one
                                    // Deactivate the old one and create a fresh one
                                    using (SqlCommand updateCmd = new SqlCommand(
                                        "UPDATE Surveys SET IsActive = 0, Status = 'Completed', LastModifiedDate = GETDATE() WHERE Id = @SurveyId", con))
                                    {
                                        updateCmd.Parameters.AddWithValue("@SurveyId", surveyId);
                                        await updateCmd.ExecuteNonQueryAsync();
                                    }

                                    // Now generate a new survey number and create fresh survey
                                    string year = DateTime.Now.Year.ToString();
                                    string month = DateTime.Now.Month.ToString("D2");
                                    
                                    using (SqlCommand seqCmd = new SqlCommand(
                                        "SELECT ISNULL(MAX(CAST(RIGHT(SurveyNumber, 4) AS INT)), 0) + 1 FROM Surveys WHERE SurveyNumber LIKE @Pattern", con))
                                    {
                                        seqCmd.Parameters.AddWithValue("@Pattern", $"SRV{year}{month}%");
                                        var sequence = await seqCmd.ExecuteScalarAsync();
                                        int seqNum = sequence != null ? Convert.ToInt32(sequence) : 1;
                                        surveyNumber = $"SRV{year}{month}{seqNum:D4}";
                                    }

                                    // Insert new survey
                                    using (SqlCommand insertCmd = new SqlCommand(
                                        @"INSERT INTO Surveys (SurveyNumber, CreatedBy, Status, TotalSteps, CompletedSteps, CreatedDate, IsActive)
                                          VALUES (@SurveyNumber, @CreatedBy, 'Pending', 14, 0, GETDATE(), 1);
                                          SELECT SCOPE_IDENTITY();", con))
                                    {
                                        insertCmd.Parameters.AddWithValue("@SurveyNumber", surveyNumber);
                                        insertCmd.Parameters.AddWithValue("@CreatedBy", createdBy);
                                        var result = await insertCmd.ExecuteScalarAsync();
                                        surveyId = result != null ? Convert.ToInt32(result) : 0;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return (surveyId, surveyNumber);
        }

        public async Task CompleteSurvey(int surveyId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DBConnection.ConnectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("Sp_CompleteSurvey", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@SurveyId", surveyId);

                        await con.OpenAsync();
                        await cmd.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<DataSet> GetSurveyReportData(int surveyId)
        {
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection con = new SqlConnection(DBConnection.ConnectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("Sp_GetSurveyReportData", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@SurveyId", surveyId);

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            await con.OpenAsync();
                            da.Fill(ds);
                        }
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }
    }
}
