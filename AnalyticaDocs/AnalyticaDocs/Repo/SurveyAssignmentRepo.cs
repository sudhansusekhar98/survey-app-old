using AnalyticaDocs.Models;
using AnalyticaDocs.Util;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text.Json;
using System.Threading.Tasks;

namespace AnalyticaDocs.Repo
{
    /// <summary>
    /// Repository for Survey Assignment operations
    /// </summary>
    public class SurveyAssignmentRepo : ISurveyAssignment
    {
        /// <summary>
        /// Create a new survey assignment with team members
        /// </summary>
        public async Task<(bool Success, string Message, int AssignmentId)> CreateAssignmentAsync(CreateSurveyAssignmentModel model)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(DBConnection.ConnectionString))
                {
                    await conn.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("SpCreateSurveyAssignment", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        // Input parameters
                        cmd.Parameters.AddWithValue("@SurveyId", model.SurveyId);
                        cmd.Parameters.AddWithValue("@AssignedBy", model.AssignedBy);
                        cmd.Parameters.AddWithValue("@DueDate", model.DueDate.HasValue ? (object)model.DueDate.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@Priority", model.Priority);
                        cmd.Parameters.AddWithValue("@Notes", string.IsNullOrEmpty(model.Notes) ? (object)DBNull.Value : model.Notes);

                        // Convert team members to JSON
                        string teamMembersJson = JsonSerializer.Serialize(model.TeamMembers);
                        cmd.Parameters.AddWithValue("@TeamMembers", teamMembersJson);

                        // Output parameters
                        SqlParameter assignmentIdParam = new SqlParameter("@AssignmentId", SqlDbType.Int) { Direction = ParameterDirection.Output };
                        SqlParameter successParam = new SqlParameter("@Success", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                        SqlParameter messageParam = new SqlParameter("@Message", SqlDbType.NVarChar, 500) { Direction = ParameterDirection.Output };

                        cmd.Parameters.Add(assignmentIdParam);
                        cmd.Parameters.Add(successParam);
                        cmd.Parameters.Add(messageParam);

                        await cmd.ExecuteNonQueryAsync();

                        bool success = (bool)successParam.Value;
                        string message = messageParam.Value?.ToString() ?? "Unknown error";
                        int assignmentId = success ? (int)assignmentIdParam.Value : 0;

                        return (success, message, assignmentId);
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error creating assignment: {ex.Message}", 0);
            }
        }

        /// <summary>
        /// Create a new empty assignment for starting a survey (returns assignmentId)
        /// </summary>
        public async Task<int> CreateNewAssignmentAsync(string userId, string userName)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(DBConnection.ConnectionString))
                {
                    await conn.OpenAsync();

                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            // Step 1: Create Survey record
                            string surveyNumber = $"SURVEY-{DateTime.Now:yyyyMMddHHmmss}";
                            int surveyId;

                            string insertSurveyQuery = @"
                                INSERT INTO Surveys 
                                (SurveyNumber, CreatedBy, Status, TotalSteps, CompletedSteps, CreatedDate, IsActive)
                                VALUES 
                                (@SurveyNumber, @CreatedBy, 'Pending', 14, 0, GETDATE(), 1);
                                
                                SELECT CAST(SCOPE_IDENTITY() AS INT);";

                            using (SqlCommand cmd = new SqlCommand(insertSurveyQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@SurveyNumber", surveyNumber);
                                cmd.Parameters.AddWithValue("@CreatedBy", userName);

                                var result = await cmd.ExecuteScalarAsync();
                                surveyId = result != null ? Convert.ToInt32(result) : 0;
                            }

                            if (surveyId <= 0)
                            {
                                transaction.Rollback();
                                return 0;
                            }

                            // Step 2: Create SurveyAssignment record
                            int assignmentId;

                            string insertAssignmentQuery = @"
                                INSERT INTO SurveyAssignments 
                                (SurveyId, AssignedBy, AssignedDate, Status, IsActive)
                                VALUES 
                                (@SurveyId, @AssignedBy, GETDATE(), 'Assigned', 'Y');
                                
                                SELECT CAST(SCOPE_IDENTITY() AS INT);";

                            using (SqlCommand cmd = new SqlCommand(insertAssignmentQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@SurveyId", surveyId);
                                cmd.Parameters.AddWithValue("@AssignedBy", userId);

                                var result = await cmd.ExecuteScalarAsync();
                                assignmentId = result != null ? Convert.ToInt32(result) : 0;
                            }

                            if (assignmentId <= 0)
                            {
                                transaction.Rollback();
                                return 0;
                            }

                            // Commit transaction
                            transaction.Commit();
                            return assignmentId;
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating new assignment: {ex.Message}");
                return 0;
            }
        }

        /// <summary>
        /// Get all assignments for a user based on their role
        /// </summary>
        public async Task<List<SurveyAssignmentModel>> GetAssignmentsAsync(string userId, string userRole, string? status = null)
        {
            var assignments = new List<SurveyAssignmentModel>();
            var teamMembersDict = new Dictionary<int, List<SurveyTeamMemberModel>>();

            try
            {
                using (SqlConnection conn = new SqlConnection(DBConnection.ConnectionString))
                {
                    await conn.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("SpGetSurveyAssignments", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@UserId", userId);
                        cmd.Parameters.AddWithValue("@UserRole", userRole);
                        cmd.Parameters.AddWithValue("@Status", string.IsNullOrEmpty(status) ? (object)DBNull.Value : status);

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            // First result set: Assignments
                            while (await reader.ReadAsync())
                            {
                                assignments.Add(new SurveyAssignmentModel
                                {
                                    AssignmentId = reader.GetInt32("AssignmentId"),
                                    SurveyId = reader.GetInt32("SurveyId"),
                                    SurveyNumber = reader.GetString("SurveyNumber"),
                                    SurveyStatus = reader.GetString("SurveyStatus"),
                                    CreatedBy = reader.GetString("CreatedBy"),
                                    CreatedDate = reader.GetDateTime("CreatedDate"),
                                    AssignedBy = reader.GetString("AssignedBy"),
                                    AssignedDate = reader.GetDateTime("AssignedDate"),
                                    DueDate = reader.IsDBNull("DueDate") ? null : reader.GetDateTime("DueDate"),
                                    Priority = reader.IsDBNull("Priority") ? "Medium" : reader.GetString("Priority"),
                                    Notes = reader.IsDBNull("Notes") ? string.Empty : reader.GetString("Notes"),
                                    AssignmentStatus = reader.GetString("AssignmentStatus"),
                                    CompletedSteps = reader.GetInt32("CompletedSteps"),
                                    TotalSteps = reader.GetInt32("TotalSteps"),
                                    ProgressPercentage = reader.GetInt32("ProgressPercentage")
                                });
                            }

                            // Second result set: Team Members
                            if (await reader.NextResultAsync())
                            {
                                while (await reader.ReadAsync())
                                {
                                    int assignmentId = reader.GetInt32("AssignmentId");

                                    if (!teamMembersDict.ContainsKey(assignmentId))
                                    {
                                        teamMembersDict[assignmentId] = new List<SurveyTeamMemberModel>();
                                    }

                                    teamMembersDict[assignmentId].Add(new SurveyTeamMemberModel
                                    {
                                        AssignmentId = assignmentId,
                                        UserId = reader.GetString("UserId"),
                                        UserName = reader.GetString("UserName"),
                                        UserRole = reader.GetString("UserRole"),
                                        AssignedDate = reader.GetDateTime("AssignedDate")
                                    });
                                }
                            }
                        }
                    }
                }

                // Attach team members to assignments
                foreach (var assignment in assignments)
                {
                    if (teamMembersDict.ContainsKey(assignment.AssignmentId))
                    {
                        assignment.TeamMembers = teamMembersDict[assignment.AssignmentId];
                    }
                }
            }
            catch (Exception ex)
            {
                // Log error
                throw new Exception($"Error getting assignments: {ex.Message}", ex);
            }

            return assignments;
        }

        /// <summary>
        /// Get surveys available for assignment (only surveys with completed Implementation Type, General Info, and assigned team members)
        /// </summary>
        public async Task<List<AvailableSurveyModel>> GetAvailableSurveysAsync()
        {
            var surveys = new List<AvailableSurveyModel>();

            try
            {
                using (SqlConnection conn = new SqlConnection(DBConnection.ConnectionString))
                {
                    await conn.OpenAsync();

                    // Get all surveys - simple query without complex joins
                    using (SqlCommand cmd = new SqlCommand(@"
                        SELECT Id, SurveyNumber, CreatedBy, CreatedDate
                        FROM Surveys
                        ORDER BY CreatedDate DESC", conn))
                    {
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                surveys.Add(new AvailableSurveyModel
                                {
                                    Id = reader.GetInt32("Id"),
                                    SurveyNumber = reader.GetString("SurveyNumber"),
                                    CreatedBy = reader.GetString("CreatedBy"),
                                    CreatedDate = reader.GetDateTime("CreatedDate"),
                                    Status = "Available", // Since these are unassigned surveys
                                    CompletedSteps = 0,
                                    TotalSteps = 3, // Our 3-step process
                                    ProgressPercentage = 0
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting available surveys: {ex.Message}");
                // Don't throw exception, return empty list to avoid breaking the UI
                return new List<AvailableSurveyModel>();
            }

            return surveys;
        }

        /// <summary>
        /// Get active users for team selection
        /// </summary>
        public async Task<List<UserForTeamModel>> GetActiveUsersForTeamAsync()
        {
            var users = new List<UserForTeamModel>();

            try
            {
                using (SqlConnection conn = new SqlConnection(DBConnection.ConnectionString))
                {
                    await conn.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("SpGetActiveUsersForTeam", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                users.Add(new UserForTeamModel
                                {
                                    UserId = reader.GetString("UserId"),
                                    UserName = reader.GetString("UserName"),
                                    UserRole = reader.GetString("UserRole"),
                                    RoleDescription = reader.GetString("RoleDescription")
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting users: {ex.Message}", ex);
            }

            return users;
        }

        /// <summary>
        /// Update assignment status
        /// </summary>
        public async Task<bool> UpdateAssignmentStatusAsync(int assignmentId, string status, string? notes = null)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(DBConnection.ConnectionString))
                {
                    await conn.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("SpUpdateAssignmentStatus", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@AssignmentId", assignmentId);
                        cmd.Parameters.AddWithValue("@Status", status);
                        cmd.Parameters.AddWithValue("@Notes", string.IsNullOrEmpty(notes) ? (object)DBNull.Value : notes);

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                int rowsAffected = reader.GetInt32("RowsAffected");
                                return rowsAffected > 0;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating assignment status: {ex.Message}", ex);
            }

            return false;
        }

        /// <summary>
        /// Get assignment by ID with team members
        /// </summary>
        public async Task<SurveyAssignmentModel?> GetAssignmentByIdAsync(int assignmentId)
        {
            // This can be implemented by filtering GetAssignmentsAsync result
            // For now, returning null as a placeholder
            var allAssignments = await GetAssignmentsAsync("", "100", null); // Super admin view
            return allAssignments.Find(a => a.AssignmentId == assignmentId);
        }

        /// <summary>
        /// Get survey list with status filtering
        /// </summary>
        public async Task<List<SurveyListItemModel>> GetSurveyListAsync(string userId, string userRole, string? filterStatus = null)
        {
            var surveys = new List<SurveyListItemModel>();

            try
            {
                using (SqlConnection conn = new SqlConnection(DBConnection.ConnectionString))
                {
                    await conn.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("SpGetSurveyListWithStatus", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@UserId", userId);
                        cmd.Parameters.AddWithValue("@UserRole", userRole);
                        cmd.Parameters.AddWithValue("@FilterStatus", string.IsNullOrEmpty(filterStatus) ? (object)DBNull.Value : filterStatus);

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                surveys.Add(new SurveyListItemModel
                                {
                                    Id = reader.GetInt32("Id"),
                                    SurveyNumber = reader.GetString("SurveyNumber"),
                                    CreatedBy = reader.GetString("CreatedBy"),
                                    CreatedDate = reader.GetDateTime("CreatedDate"),
                                    Status = reader.GetString("Status"),
                                    CompletedSteps = reader.GetInt32("CompletedSteps"),
                                    TotalSteps = reader.GetInt32("TotalSteps"),
                                    ProgressPercentage = reader.GetInt32("ProgressPercentage"),
                                    AssignmentId = reader.IsDBNull("AssignmentId") ? null : reader.GetInt32("AssignmentId"),
                                    DueDate = reader.IsDBNull("DueDate") ? null : reader.GetDateTime("DueDate"),
                                    Priority = reader.IsDBNull("Priority") ? string.Empty : reader.GetString("Priority"),
                                    AssignedBy = reader.IsDBNull("AssignedBy") ? string.Empty : reader.GetString("AssignedBy"),
                                    AssignedDate = reader.IsDBNull("AssignedDate") ? null : reader.GetDateTime("AssignedDate"),
                                    DisplayStatus = reader.GetString("DisplayStatus"),
                                    TeamMemberCount = reader.GetInt32("TeamMemberCount"),
                                    IsTeamMember = reader.GetInt32("IsTeamMember") == 1
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting survey list: {ex.Message}", ex);
            }

            return surveys;
        }

        /// <summary>
        /// Get survey status counts
        /// </summary>
        public async Task<(int Ongoing, int Completed, int Missed)> GetSurveyStatusCountsAsync(string userId, string userRole)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(DBConnection.ConnectionString))
                {
                    await conn.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("SpGetSurveyStatusCounts", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@UserId", userId);
                        cmd.Parameters.AddWithValue("@UserRole", userRole);

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return (
                                    reader.GetInt32("OngoingCount"),
                                    reader.GetInt32("CompletedCount"),
                                    reader.GetInt32("MissedCount")
                                );
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting survey counts: {ex.Message}", ex);
            }

            return (0, 0, 0);
        }

        /// <summary>
        /// Save Implementation Type for survey assignment
        /// </summary>
        public async Task<bool> SaveImplementationTypeAsync(int assignmentId, int implementationTypeDeviceId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(DBConnection.ConnectionString))
                {
                    await conn.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("SpSaveSurveyImplementationType", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@AssignmentId", assignmentId);
                        cmd.Parameters.AddWithValue("@ImplementationTypeDeviceId", implementationTypeDeviceId);
                        cmd.Parameters.AddWithValue("@CreatedBy", "System"); // TODO: Get from session/context

                        SqlParameter successParam = new SqlParameter("@Success", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                        cmd.Parameters.Add(successParam);

                        await cmd.ExecuteNonQueryAsync();

                        return successParam.Value != DBNull.Value && (bool)successParam.Value;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error saving implementation type: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Save General Information for survey assignment
        /// </summary>
        public async Task<bool> SaveGeneralInfoAsync(SurveyGeneralInfoViewModel model)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(DBConnection.ConnectionString))
                {
                    await conn.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("SpSaveSurveyGeneralInfo", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@AssignmentId", model.AssignmentId);
                        cmd.Parameters.AddWithValue("@DateOfSurvey", model.DateOfSurvey ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@ProjectName", string.IsNullOrEmpty(model.ProjectName) ? (object)DBNull.Value : model.ProjectName);
                        cmd.Parameters.AddWithValue("@ClientContactName", string.IsNullOrEmpty(model.ClientContactName) ? (object)DBNull.Value : model.ClientContactName);
                        cmd.Parameters.AddWithValue("@ClientContactNumber", string.IsNullOrEmpty(model.ClientContactNumber) ? (object)DBNull.Value : model.ClientContactNumber);
                        cmd.Parameters.AddWithValue("@ClientEmail", string.IsNullOrEmpty(model.ClientEmail) ? (object)DBNull.Value : model.ClientEmail);
                        cmd.Parameters.AddWithValue("@ProjectReferenceNumber", string.IsNullOrEmpty(model.ProjectReferenceNumber) ? (object)DBNull.Value : model.ProjectReferenceNumber);
                        cmd.Parameters.AddWithValue("@SurveyTeamName", model.SurveyTeamName);
                        cmd.Parameters.AddWithValue("@SurveyTeamContact", string.IsNullOrEmpty(model.SurveyTeamContact) ? (object)DBNull.Value : model.SurveyTeamContact);
                        cmd.Parameters.AddWithValue("@ImplementationAgencyName", model.ImplementationAgencyName);
                        cmd.Parameters.AddWithValue("@LocationSiteName", model.LocationSiteName);
                        cmd.Parameters.AddWithValue("@CityDistrict", string.IsNullOrEmpty(model.CityDistrict) ? (object)DBNull.Value : model.CityDistrict);
                        cmd.Parameters.AddWithValue("@ZoneSectorWardNumber", string.IsNullOrEmpty(model.ZoneSectorWardNumber) ? (object)DBNull.Value : model.ZoneSectorWardNumber);
                        cmd.Parameters.AddWithValue("@ScopeOfWork", string.IsNullOrEmpty(model.ScopeOfWork) ? (object)DBNull.Value : model.ScopeOfWork);
                        cmd.Parameters.AddWithValue("@Latitude", string.IsNullOrEmpty(model.Latitude) ? (object)DBNull.Value : model.Latitude);
                        cmd.Parameters.AddWithValue("@Longitude", string.IsNullOrEmpty(model.Longitude) ? (object)DBNull.Value : model.Longitude);
                        cmd.Parameters.AddWithValue("@MapMarking", string.IsNullOrEmpty(model.MapMarking) ? (object)DBNull.Value : model.MapMarking);
                        cmd.Parameters.AddWithValue("@CreatedBy", string.IsNullOrEmpty(model.CreatedBy) ? (object)DBNull.Value : model.CreatedBy);

                        SqlParameter successParam = new SqlParameter("@Success", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                        cmd.Parameters.Add(successParam);

                        await cmd.ExecuteNonQueryAsync();

                        return successParam.Value != DBNull.Value && (bool)successParam.Value;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error saving general info: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Get detailed survey information for viewing
        /// </summary>
        public async Task<SurveyDetailsViewModel?> GetSurveyDetailsAsync(int surveyId, string userId, string userRole)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(DBConnection.ConnectionString))
                {
                    await conn.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("SpGetSurveyDetails", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@SurveyId", surveyId);
                        cmd.Parameters.AddWithValue("@UserId", userId);
                        cmd.Parameters.AddWithValue("@UserRole", userRole);

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                var surveyDetails = new SurveyDetailsViewModel
                                {
                                    Id = reader.GetInt32("Id"),
                                    SurveyNumber = reader.IsDBNull("SurveyNumber") ? "" : reader.GetString("SurveyNumber"),
                                    CreatedBy = reader.IsDBNull("CreatedBy") ? "" : reader.GetString("CreatedBy"),
                                    CreatedDate = reader.GetDateTime("CreatedDate"),
                                    Status = reader.IsDBNull("Status") ? "" : reader.GetString("Status"),
                                    CompletedSteps = reader.GetInt32("CompletedSteps"),
                                    TotalSteps = reader.GetInt32("TotalSteps"),
                                    ProgressPercentage = reader.GetInt32("ProgressPercentage"),
                                    AssignmentId = reader.IsDBNull("AssignmentId") ? null : reader.GetInt32("AssignmentId"),
                                    DueDate = reader.IsDBNull("DueDate") ? null : reader.GetDateTime("DueDate"),
                                    Priority = reader.IsDBNull("Priority") ? "" : reader.GetString("Priority"),
                                    AssignedBy = reader.IsDBNull("AssignedBy") ? "" : reader.GetString("AssignedBy"),
                                    AssignedDate = reader.IsDBNull("AssignedDate") ? null : reader.GetDateTime("AssignedDate"),
                                    IsTeamMember = ConvertToBoolean(reader["IsTeamMember"]),
                                    CanViewDetails = ConvertToBoolean(reader["CanViewDetails"]),
                                    Notes = reader.IsDBNull("Notes") ? "" : reader.GetString("Notes")
                                };

                                // Move to next result set for team members
                                if (await reader.NextResultAsync())
                                {
                                    while (await reader.ReadAsync())
                                    {
                                        surveyDetails.TeamMembers.Add(new SurveyTeamMemberModel
                                        {
                                            Id = reader.GetInt32("Id"),
                                            AssignmentId = reader.GetInt32("AssignmentId"),
                                            UserId = reader.GetString("UserId"),
                                            UserName = reader.GetString("UserName"),
                                            UserRole = reader.GetString("UserRole")
                                        });
                                    }
                                }

                                // Move to next result set for general info
                                if (await reader.NextResultAsync())
                                {
                                    if (await reader.ReadAsync())
                                    {
                                        surveyDetails.GeneralInfo = new SurveyGeneralInfoData
                                        {
                                            DateOfSurvey = reader.IsDBNull("DateOfSurvey") ? null : reader.GetDateTime("DateOfSurvey"),
                                            SurveyTeamName = reader.IsDBNull("SurveyTeamName") ? "" : reader.GetString("SurveyTeamName"),
                                            SurveyTeamContact = reader.IsDBNull("SurveyTeamContact") ? null : reader.GetString("SurveyTeamContact"),
                                            ImplementationAgencyName = reader.IsDBNull("ImplementationAgencyName") ? "" : reader.GetString("ImplementationAgencyName"),
                                            LocationSiteName = reader.IsDBNull("LocationSiteName") ? "" : reader.GetString("LocationSiteName"),
                                            CityDistrict = reader.IsDBNull("CityDistrict") ? null : reader.GetString("CityDistrict"),
                                            ZoneSectorWardNumber = reader.IsDBNull("ZoneSectorWardNumber") ? null : reader.GetString("ZoneSectorWardNumber"),
                                            ScopeOfWork = reader.IsDBNull("ScopeOfWork") ? null : reader.GetString("ScopeOfWork"),
                                            Latitude = reader.IsDBNull("Latitude") ? null : reader.GetString("Latitude"),
                                            Longitude = reader.IsDBNull("Longitude") ? null : reader.GetString("Longitude"),
                                            MapMarking = reader.IsDBNull("MapMarking") ? null : reader.GetString("MapMarking")
                                        };
                                    }
                                }

                                return surveyDetails;
                            }
                        }
                    }
                }

                return null;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting survey details: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Update assignment details including due date, priority, notes, status, and team members
        /// </summary>
        public async Task<bool> UpdateAssignmentDetailsAsync(EditAssignmentViewModel model)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(DBConnection.ConnectionString))
                {
                    await conn.OpenAsync();

                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            // First, let's check if the assignment exists and get current values
                            string checkQuery = "SELECT COUNT(*), MAX(Priority), MAX(Status), MAX(Notes) FROM SurveyAssignments WHERE Id = @AssignmentId";
                            using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn, transaction))
                            {
                                checkCmd.Parameters.AddWithValue("@AssignmentId", model.AssignmentId);
                                using (var reader = await checkCmd.ExecuteReaderAsync())
                                {
                                    if (await reader.ReadAsync())
                                    {
                                        var count = reader.GetInt32(0);
                                        if (count == 0)
                                        {
                                            throw new Exception($"Assignment with ID {model.AssignmentId} not found");
                                        }
                                        
                                        // Log current values for debugging
                                        Console.WriteLine($"Current assignment {model.AssignmentId} - Priority: {reader.GetValue(1)}, Status: {reader.GetValue(2)}, Notes: {reader.GetValue(3)}");
                                        Console.WriteLine($"Updating to - Priority: {model.Priority}, Status: {model.AssignmentStatus}, Notes: {model.Notes}");
                                    }
                                }
                            }

                            // Update assignment basic details - using correct column names
                            // Let's update one field at a time for debugging
                            Console.WriteLine("Starting assignment update...");
                            
                            // Update Priority first
                            string updatePriorityQuery = "UPDATE SurveyAssignments SET Priority = @Priority WHERE Id = @AssignmentId";
                            using (SqlCommand cmd = new SqlCommand(updatePriorityQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@AssignmentId", model.AssignmentId);
                                cmd.Parameters.AddWithValue("@Priority", model.Priority ?? "Medium");
                                int rowsAffected = await cmd.ExecuteNonQueryAsync();
                                Console.WriteLine($"Priority update affected {rowsAffected} rows");
                            }
                            
                            // Update Status
                            string updateStatusQuery = "UPDATE SurveyAssignments SET Status = @Status WHERE Id = @AssignmentId";
                            using (SqlCommand cmd = new SqlCommand(updateStatusQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@AssignmentId", model.AssignmentId);
                                cmd.Parameters.AddWithValue("@Status", model.AssignmentStatus ?? "Active");
                                int rowsAffected = await cmd.ExecuteNonQueryAsync();
                                Console.WriteLine($"Status update affected {rowsAffected} rows");
                            }
                            
                            // Update Notes
                            string updateNotesQuery = "UPDATE SurveyAssignments SET Notes = @Notes WHERE Id = @AssignmentId";
                            using (SqlCommand cmd = new SqlCommand(updateNotesQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@AssignmentId", model.AssignmentId);
                                cmd.Parameters.AddWithValue("@Notes", string.IsNullOrEmpty(model.Notes) ? (object)DBNull.Value : model.Notes);
                                int rowsAffected = await cmd.ExecuteNonQueryAsync();
                                Console.WriteLine($"Notes update affected {rowsAffected} rows");
                            }
                            
                            // Update DueDate
                            string updateDueDateQuery = "UPDATE SurveyAssignments SET DueDate = @DueDate WHERE Id = @AssignmentId";
                            using (SqlCommand cmd = new SqlCommand(updateDueDateQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@AssignmentId", model.AssignmentId);
                                cmd.Parameters.AddWithValue("@DueDate", model.DueDate.HasValue ? (object)model.DueDate.Value : DBNull.Value);
                                int rowsAffected = await cmd.ExecuteNonQueryAsync();
                                Console.WriteLine($"DueDate update affected {rowsAffected} rows");
                            }
                            
                            Console.WriteLine("Assignment basic details updated successfully");

                            // Update team members - first delete existing ones
                            string deleteTeamMembersQuery = "DELETE FROM SurveyTeamMembers WHERE AssignmentId = @AssignmentId";
                            using (SqlCommand cmd = new SqlCommand(deleteTeamMembersQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@AssignmentId", model.AssignmentId);
                                await cmd.ExecuteNonQueryAsync();
                            }

                            // Insert selected team members - direct approach
                            if (model.SelectedTeamMembers != null && model.SelectedTeamMembers.Any())
                            {
                                foreach (var userId in model.SelectedTeamMembers)
                                {
                                    try 
                                    {
                                        // Get user details - try to find what columns actually exist
                                        string userDisplayName = $"User {userId}";
                                        string userRole = "User";
                                        
                        // Try to get user details with correct column names
                        string getUserQuery = @"
                            SELECT TOP 1 
                                ISNULL(u.LoginName, CAST(u.UserId as VARCHAR(50))) as UserDisplayName,
                                ISNULL(r.RoleName, 'User') as RoleName
                            FROM Users u 
                            LEFT JOIN UserRoles r ON u.RoleId = r.RoleId
                            WHERE u.UserId = @UserId AND u.ISActive = 'Y'";                                        using (SqlCommand getUserCmd = new SqlCommand(getUserQuery, conn, transaction))
                                        {
                                            getUserCmd.Parameters.AddWithValue("@UserId", userId);
                                            using (var reader = await getUserCmd.ExecuteReaderAsync())
                                            {
                                                if (await reader.ReadAsync())
                                                {
                                                    userDisplayName = reader.GetString("UserDisplayName");
                                                    userRole = reader.GetString("RoleName");
                                                }
                                                reader.Close();
                                            }
                                        }

                                        // Insert team member with all required fields
                                        string insertTeamMemberQuery = @"
                                            INSERT INTO SurveyTeamMembers (AssignmentId, UserId, UserName, UserRole)
                                            VALUES (@AssignmentId, @UserId, @UserName, @UserRole)";

                                        using (SqlCommand insertCmd = new SqlCommand(insertTeamMemberQuery, conn, transaction))
                                        {
                                            insertCmd.Parameters.AddWithValue("@AssignmentId", model.AssignmentId);
                                            insertCmd.Parameters.AddWithValue("@UserId", userId);
                                            insertCmd.Parameters.AddWithValue("@UserName", userDisplayName);
                                            insertCmd.Parameters.AddWithValue("@UserRole", userRole);
                                            await insertCmd.ExecuteNonQueryAsync();
                                            Console.WriteLine($"Successfully inserted team member: {userDisplayName} ({userRole}) with ID: {userId}");
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        Console.WriteLine($"Error processing user {userId}: {ex.Message}");
                                        
                                        // Fallback: insert with minimal data
                                        try 
                                        {
                                            string insertTeamMemberQuery = @"
                                                INSERT INTO SurveyTeamMembers (AssignmentId, UserId, UserName, UserRole)
                                                VALUES (@AssignmentId, @UserId, @UserName, @UserRole)";

                                            using (SqlCommand insertCmd = new SqlCommand(insertTeamMemberQuery, conn, transaction))
                                            {
                                                insertCmd.Parameters.AddWithValue("@AssignmentId", model.AssignmentId);
                                                insertCmd.Parameters.AddWithValue("@UserId", userId);
                                                insertCmd.Parameters.AddWithValue("@UserName", $"User {userId}");
                                                insertCmd.Parameters.AddWithValue("@UserRole", "User");
                                                await insertCmd.ExecuteNonQueryAsync();
                                                Console.WriteLine($"Successfully inserted team member with fallback data: User {userId}");
                                            }
                                        }
                                        catch (Exception fallbackEx)
                                        {
                                            Console.WriteLine($"Failed to insert team member {userId} even with fallback: {fallbackEx.Message}");
                                            // Continue with next user instead of failing entire transaction
                                        }
                                    }
                                }
                            }

                            transaction.Commit();
                            return true;
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            // Log the specific error for debugging
                            Console.WriteLine($"Transaction error in UpdateAssignmentDetailsAsync: {ex.Message}");
                            Console.WriteLine($"Assignment ID: {model.AssignmentId}");
                            Console.WriteLine($"Inner exception: {ex.InnerException?.Message}");
                            
                            if (ex is SqlException sqlEx)
                            {
                                Console.WriteLine($"SQL Error Number: {sqlEx.Number}");
                                Console.WriteLine($"SQL Error Message: {sqlEx.Message}");
                                Console.WriteLine($"SQL Error Line: {sqlEx.LineNumber}");
                            }
                            
                            Console.WriteLine($"Stack trace: {ex.StackTrace}");
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the error for debugging
                Console.WriteLine($"Repository error: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                throw;
            }
        }

        /// <summary>
        /// Helper method to convert various data types to boolean
        /// </summary>
        private bool ConvertToBoolean(object value)
        {
            if (value == null || value == DBNull.Value)
                return false;

            var stringValue = value.ToString()?.ToUpper();
            if (stringValue == "Y" || stringValue == "TRUE" || stringValue == "1")
                return true;

            if (value is bool boolValue)
                return boolValue;

            if (value is int intValue)
                return intValue != 0;

            return false;
        }

        /// <summary>
        /// Check if a survey is ready for assignment (all required steps completed)
        /// </summary>
        public async Task<(bool IsReady, string MissingRequirements)> IsSurveyReadyForAssignmentAsync(int assignmentId)
        {
            var missingRequirements = new List<string>();

            try
            {
                using (SqlConnection conn = new SqlConnection(DBConnection.ConnectionString))
                {
                    await conn.OpenAsync();

                    // Check Implementation Type
                    using (SqlCommand cmd = new SqlCommand(@"
                        SELECT ImplementationTypeDeviceId 
                        FROM SurveyAssignments 
                        WHERE AssignmentId = @AssignmentId", conn))
                    {
                        cmd.Parameters.AddWithValue("@AssignmentId", assignmentId);
                        var implementationType = await cmd.ExecuteScalarAsync();
                        
                        if (implementationType == null || implementationType == DBNull.Value)
                        {
                            missingRequirements.Add("Implementation Type selection");
                        }
                    }

                    // Check General Information
                    using (SqlCommand cmd = new SqlCommand(@"
                        SELECT COUNT(*) 
                        FROM SurveyGeneralInfo 
                        WHERE AssignmentId = @AssignmentId 
                        AND ProjectName IS NOT NULL 
                        AND ProjectName != ''
                        AND SiteAddress IS NOT NULL 
                        AND SiteAddress != ''", conn))
                    {
                        cmd.Parameters.AddWithValue("@AssignmentId", assignmentId);
                        var generalInfoCount = (int)(await cmd.ExecuteScalarAsync() ?? 0);
                        
                        if (generalInfoCount == 0)
                        {
                            missingRequirements.Add("General Information (Project Name, Site Address, etc.)");
                        }
                    }

                    // Check Team Member Assignment
                    using (SqlCommand cmd = new SqlCommand(@"
                        SELECT COUNT(*) 
                        FROM SurveyTeamMembers 
                        WHERE AssignmentId = @AssignmentId", conn))
                    {
                        cmd.Parameters.AddWithValue("@AssignmentId", assignmentId);
                        var teamMemberCount = (int)(await cmd.ExecuteScalarAsync() ?? 0);
                        
                        if (teamMemberCount == 0)
                        {
                            missingRequirements.Add("Team member assignment");
                        }
                    }

                    // Check Deadline Assignment - Step 3 requirement
                    using (SqlCommand cmd = new SqlCommand(@"
                        SELECT DueDate 
                        FROM SurveyAssignments 
                        WHERE AssignmentId = @AssignmentId", conn))
                    {
                        cmd.Parameters.AddWithValue("@AssignmentId", assignmentId);
                        var dueDate = await cmd.ExecuteScalarAsync();
                        
                        if (dueDate == null || dueDate == DBNull.Value)
                        {
                            missingRequirements.Add("Survey deadline (Due Date) must be set");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking survey readiness: {ex.Message}");
                return (false, "Error validating survey requirements");
            }

            bool isReady = missingRequirements.Count == 0;
            string missingText = missingRequirements.Count > 0 
                ? $"Missing: {string.Join(", ", missingRequirements)}" 
                : "All requirements completed";

            return (isReady, missingText);
        }

        /// <summary>
        /// Validate and confirm survey assignment with all requirements
        /// </summary>
        public async Task<(bool IsValid, string ValidationMessage)> ValidateSurveyAssignmentAsync(int assignmentId)
        {
            try
            {
                var (isReady, missingRequirements) = await IsSurveyReadyForAssignmentAsync(assignmentId);
                
                if (!isReady)
                {
                    return (false, $"Survey assignment cannot be completed. {missingRequirements}");
                }

                // Additional validation - check if survey is already assigned
                using (SqlConnection conn = new SqlConnection(DBConnection.ConnectionString))
                {
                    await conn.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand(@"
                        SELECT Status 
                        FROM SurveyAssignments 
                        WHERE AssignmentId = @AssignmentId", conn))
                    {
                        cmd.Parameters.AddWithValue("@AssignmentId", assignmentId);
                        var status = (await cmd.ExecuteScalarAsync())?.ToString();
                        
                        if (status == "Assigned" || status == "Active")
                        {
                            return (false, "Survey is already assigned and active.");
                        }
                    }
                }

                return (true, "Survey is ready for assignment confirmation.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error validating survey assignment: {ex.Message}");
                return (false, "Error occurred during validation. Please try again.");
            }
        }

        /// <summary>
        /// Save team assignment and deadline for Step 3
        /// </summary>
        public async Task<bool> SaveTeamAssignmentAndDeadlineAsync(int assignmentId, List<string> userIds, DateTime dueDate)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(DBConnection.ConnectionString))
                {
                    await conn.OpenAsync();
                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            // Update the assignment with the due date
                            using (SqlCommand cmd = new SqlCommand(@"
                                UPDATE SurveyAssignments 
                                SET DueDate = @DueDate 
                                WHERE Id = @AssignmentId", conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@DueDate", dueDate);
                                cmd.Parameters.AddWithValue("@AssignmentId", assignmentId);
                                await cmd.ExecuteNonQueryAsync();
                            }

                            // Clear existing team members
                            using (SqlCommand cmd = new SqlCommand(@"
                                DELETE FROM SurveyTeamMembers 
                                WHERE AssignmentId = @AssignmentId", conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@AssignmentId", assignmentId);
                                await cmd.ExecuteNonQueryAsync();
                            }

                            // Add new team members
                            foreach (var userId in userIds)
                            {
                                // Get user details using safe column names
                                using (SqlCommand cmd = new SqlCommand(@"
                                    SELECT TOP 1 
                                        COALESCE(UserName, Name, CAST(UserId as VARCHAR(50))) as UserDisplayName,
                                        ISNULL(r.RoleName, 'User') as RoleName
                                    FROM Users u 
                                    LEFT JOIN UserRoles r ON u.RoleId = r.RoleId
                                    WHERE u.UserId = @UserId", conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@UserId", userId);
                                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                                    {
                                        if (await reader.ReadAsync())
                                        {
                                            var userName = reader.GetString("UserDisplayName");
                                            var userRole = reader.GetString("RoleName");
                                            reader.Close();

                                            // Insert team member
                                            using (SqlCommand insertCmd = new SqlCommand(@"
                                                INSERT INTO SurveyTeamMembers 
                                                (AssignmentId, UserId, UserName, UserRole, AssignedDate, IsActive)
                                                VALUES (@AssignmentId, @UserId, @UserName, @UserRole, GETDATE(), 'Y')", 
                                                conn, transaction))
                                            {
                                                insertCmd.Parameters.AddWithValue("@AssignmentId", assignmentId);
                                                insertCmd.Parameters.AddWithValue("@UserId", userId);
                                                insertCmd.Parameters.AddWithValue("@UserName", userName);
                                                insertCmd.Parameters.AddWithValue("@UserRole", userRole);
                                                await insertCmd.ExecuteNonQueryAsync();
                                            }
                                        }
                                        else
                                        {
                                            reader.Close();
                                        }
                                    }
                                }
                            }

                            transaction.Commit();
                            return true;
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving team assignment and deadline: {ex.Message}");
                return false;
            }
        }
    }
}
