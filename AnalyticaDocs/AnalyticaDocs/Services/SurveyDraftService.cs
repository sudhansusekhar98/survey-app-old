using AnalyticaDocs.Models;
using AnalyticaDocs.Services;
using AnalyticaDocs.Util;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Text.Json;

namespace AnalyticaDocs.Services
{
    public class SurveyDraftService : ISurveyDraftService
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ILogger<SurveyDraftService> _logger;

        public SurveyDraftService(IWebHostEnvironment webHostEnvironment, ILogger<SurveyDraftService> logger)
        {
            _webHostEnvironment = webHostEnvironment;
            _logger = logger;
        }

        public async Task<bool> SaveDraftAsync(int surveyId, string pageName, object data, string userId)
        {
            try
            {
                var dataJson = JsonSerializer.Serialize(data);

                using var connection = new SqlConnection(DBConnection.ConnectionString);
                await connection.OpenAsync();

                var query = @"
                    MERGE SurveyDrafts AS target
                    USING (SELECT @SurveyId as SurveyId, @PageName as PageName, @UserId as UserId) AS source
                    ON target.SurveyId = source.SurveyId 
                       AND target.PageName = source.PageName 
                       AND target.UserId = source.UserId
                    WHEN MATCHED THEN
                        UPDATE SET DataJson = @DataJson, LastUpdated = GETDATE()
                    WHEN NOT MATCHED THEN
                        INSERT (SurveyId, PageName, DataJson, UserId, LastUpdated, IsFinalized)
                        VALUES (@SurveyId, @PageName, @DataJson, @UserId, GETDATE(), 0);";

                using var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@SurveyId", surveyId);
                command.Parameters.AddWithValue("@PageName", pageName);
                command.Parameters.AddWithValue("@DataJson", dataJson);
                command.Parameters.AddWithValue("@UserId", userId);

                await command.ExecuteNonQueryAsync();

                // Log the action
                await LogActionAsync(surveyId, "Draft Saved", $"Page: {pageName}", userId, "", "");

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving draft for Survey {SurveyId}, Page {PageName}, User {UserId}",
                    surveyId, pageName, userId);
                return false;
            }
        }

        public async Task<T?> LoadDraftAsync<T>(int surveyId, string pageName, string userId) where T : class
        {
            try
            {
                var json = await LoadDraftJsonAsync(surveyId, pageName, userId);
                if (string.IsNullOrEmpty(json))
                    return null;

                // Log the JSON data for debugging
                _logger.LogInformation("Loading draft JSON for Survey {SurveyId}, Page {PageName}, User {UserId}: {Json}",
                    surveyId, pageName, userId, json);

                // Validate JSON before deserializing
                if (!IsValidJson(json))
                {
                    _logger.LogWarning("Invalid JSON format for Survey {SurveyId}, Page {PageName}, User {UserId}: {Json}",
                        surveyId, pageName, userId, json);

                    // Delete the corrupted record and return null
                    await DeleteCorruptedDraftAsync(surveyId, pageName, userId);
                    return null;
                }

                return JsonSerializer.Deserialize<T>(json);
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "JSON deserialization error for Survey {SurveyId}, Page {PageName}, User {UserId}. JSON: {Json}",
                    surveyId, pageName, userId, await LoadDraftJsonAsync(surveyId, pageName, userId));

                // Delete the corrupted record and return null
                await DeleteCorruptedDraftAsync(surveyId, pageName, userId);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading draft for Survey {SurveyId}, Page {PageName}, User {UserId}",
                    surveyId, pageName, userId);
                return null;
            }
        }

        public async Task<string?> LoadDraftJsonAsync(int surveyId, string pageName, string userId)
        {
            try
            {
                using var connection = new SqlConnection(DBConnection.ConnectionString);
                await connection.OpenAsync();

                var query = @"
                    SELECT DataJson 
                    FROM SurveyDrafts 
                    WHERE SurveyId = @SurveyId 
                      AND PageName = @PageName 
                      AND UserId = @UserId 
                      AND IsFinalized = 0";

                using var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@SurveyId", surveyId);
                command.Parameters.AddWithValue("@PageName", pageName);
                command.Parameters.AddWithValue("@UserId", userId);

                var result = await command.ExecuteScalarAsync();
                return result?.ToString();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading draft JSON for Survey {SurveyId}, Page {PageName}, User {UserId}",
                    surveyId, pageName, userId);
                return null;
            }
        }

        public async Task<bool> DeleteDraftAsync(int surveyId, string pageName, string userId)
        {
            try
            {
                using var connection = new SqlConnection(DBConnection.ConnectionString);
                await connection.OpenAsync();

                var query = @"
                    DELETE FROM SurveyDrafts 
                    WHERE SurveyId = @SurveyId 
                      AND PageName = @PageName 
                      AND UserId = @UserId";

                using var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@SurveyId", surveyId);
                command.Parameters.AddWithValue("@PageName", pageName);
                command.Parameters.AddWithValue("@UserId", userId);

                await command.ExecuteNonQueryAsync();

                await LogActionAsync(surveyId, "Draft Deleted", $"Page: {pageName}", userId, "", "");

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting draft for Survey {SurveyId}, Page {PageName}, User {UserId}",
                    surveyId, pageName, userId);
                return false;
            }
        }

        public async Task<List<SurveyDraft>> GetAllDraftsAsync(int surveyId, string userId)
        {
            var drafts = new List<SurveyDraft>();

            try
            {
                using var connection = new SqlConnection(DBConnection.ConnectionString);
                await connection.OpenAsync();

                var query = @"
                    SELECT Id, SurveyId, PageName, DataJson, UserId, LastUpdated, IsFinalized
                    FROM SurveyDrafts 
                    WHERE SurveyId = @SurveyId 
                      AND UserId = @UserId 
                      AND IsFinalized = 0
                    ORDER BY LastUpdated DESC";

                using var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@SurveyId", surveyId);
                command.Parameters.AddWithValue("@UserId", userId);

                using var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    drafts.Add(new SurveyDraft
                    {
                        Id = reader.GetInt32("Id"),
                        SurveyId = reader.GetInt32("SurveyId"),
                        PageName = reader.GetString("PageName"),
                        DataJson = reader.GetString("DataJson"),
                        UserId = reader.GetString("UserId"),
                        LastUpdated = reader.GetDateTime("LastUpdated"),
                        IsFinalized = reader.GetBoolean("IsFinalized")
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all drafts for Survey {SurveyId}, User {UserId}",
                    surveyId, userId);
            }

            return drafts;
        }

        public async Task<bool> FinalizeDraftAsync(int surveyId, string userId)
        {
            try
            {
                using var connection = new SqlConnection(DBConnection.ConnectionString);
                await connection.OpenAsync();

                var query = @"
                    UPDATE SurveyDrafts 
                    SET IsFinalized = 1, LastUpdated = GETDATE()
                    WHERE SurveyId = @SurveyId 
                      AND UserId = @UserId";

                using var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@SurveyId", surveyId);
                command.Parameters.AddWithValue("@UserId", userId);

                await command.ExecuteNonQueryAsync();

                await LogActionAsync(surveyId, "Survey Finalized", "All drafts finalized", userId, "", "");

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error finalizing draft for Survey {SurveyId}, User {UserId}",
                    surveyId, userId);
                return false;
            }
        }

        public async Task<bool> HasDraftAsync(int surveyId, string pageName, string userId)
        {
            try
            {
                using var connection = new SqlConnection(DBConnection.ConnectionString);
                await connection.OpenAsync();

                var query = @"
                    SELECT COUNT(1) 
                    FROM SurveyDrafts 
                    WHERE SurveyId = @SurveyId 
                      AND PageName = @PageName 
                      AND UserId = @UserId 
                      AND IsFinalized = 0";

                using var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@SurveyId", surveyId);
                command.Parameters.AddWithValue("@PageName", pageName);
                command.Parameters.AddWithValue("@UserId", userId);

                var result = await command.ExecuteScalarAsync();
                return Convert.ToInt32(result) > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking draft existence for Survey {SurveyId}, Page {PageName}, User {UserId}",
                    surveyId, pageName, userId);
                return false;
            }
        }

        public async Task<bool> SaveImageAsync(int surveyId, string pageName, IFormFile image, string uploadedBy)
        {
            try
            {
                // Create upload directory
                var uploadPath = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "surveys", surveyId.ToString(), pageName);
                if (!Directory.Exists(uploadPath))
                {
                    Directory.CreateDirectory(uploadPath);
                }

                // Generate unique filename
                var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(image.FileName)}";
                var filePath = Path.Combine(uploadPath, fileName);
                var relativePath = $"/uploads/surveys/{surveyId}/{pageName}/{fileName}";

                // Save file to disk
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await image.CopyToAsync(stream);
                }

                // Save metadata to database
                using var connection = new SqlConnection(DBConnection.ConnectionString);
                await connection.OpenAsync();

                var query = @"
                    INSERT INTO SurveyImages (SurveyId, PageName, FilePath, OriginalFileName, ContentType, FileSize, UploadedBy, UploadedAt, IsActive)
                    VALUES (@SurveyId, @PageName, @FilePath, @OriginalFileName, @ContentType, @FileSize, @UploadedBy, GETDATE(), 1)";

                using var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@SurveyId", surveyId);
                command.Parameters.AddWithValue("@PageName", pageName);
                command.Parameters.AddWithValue("@FilePath", relativePath);
                command.Parameters.AddWithValue("@OriginalFileName", image.FileName);
                command.Parameters.AddWithValue("@ContentType", image.ContentType);
                command.Parameters.AddWithValue("@FileSize", image.Length);
                command.Parameters.AddWithValue("@UploadedBy", uploadedBy);

                await command.ExecuteNonQueryAsync();

                await LogActionAsync(surveyId, "Image Uploaded", $"Page: {pageName}, File: {image.FileName}", uploadedBy, "", "");

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving image for Survey {SurveyId}, Page {PageName}", surveyId, pageName);
                return false;
            }
        }

        public async Task<List<SurveyImage>> GetImagesAsync(int surveyId, string pageName)
        {
            var images = new List<SurveyImage>();

            try
            {
                using var connection = new SqlConnection(DBConnection.ConnectionString);
                await connection.OpenAsync();

                var query = @"
                    SELECT Id, SurveyId, PageName, FilePath, OriginalFileName, ContentType, FileSize, UploadedBy, UploadedAt, IsActive
                    FROM SurveyImages 
                    WHERE SurveyId = @SurveyId 
                      AND PageName = @PageName 
                      AND IsActive = 1
                    ORDER BY UploadedAt DESC";

                using var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@SurveyId", surveyId);
                command.Parameters.AddWithValue("@PageName", pageName);

                using var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    images.Add(new SurveyImage
                    {
                        Id = reader.GetInt32("Id"),
                        SurveyId = reader.GetInt32("SurveyId"),
                        PageName = reader.GetString("PageName"),
                        FilePath = reader.GetString("FilePath"),
                        OriginalFileName = reader.GetString("OriginalFileName"),
                        ContentType = reader.GetString("ContentType"),
                        FileSize = reader.GetInt64("FileSize"),
                        UploadedBy = reader.GetString("UploadedBy"),
                        UploadedAt = reader.GetDateTime("UploadedAt"),
                        IsActive = reader.GetBoolean("IsActive")
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting images for Survey {SurveyId}, Page {PageName}", surveyId, pageName);
            }

            return images;
        }

        public async Task<bool> DeleteImageAsync(int imageId, string userId)
        {
            try
            {
                using var connection = new SqlConnection(DBConnection.ConnectionString);
                await connection.OpenAsync();

                // Get image info first
                var selectQuery = "SELECT SurveyId, FilePath FROM SurveyImages WHERE Id = @ImageId";
                using var selectCommand = new SqlCommand(selectQuery, connection);
                selectCommand.Parameters.AddWithValue("@ImageId", imageId);

                using var reader = await selectCommand.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    var surveyId = reader.GetInt32("SurveyId");
                    var filePath = reader.GetString("FilePath");
                    reader.Close();

                    // Delete from database
                    var deleteQuery = "UPDATE SurveyImages SET IsActive = 0 WHERE Id = @ImageId";
                    using var deleteCommand = new SqlCommand(deleteQuery, connection);
                    deleteCommand.Parameters.AddWithValue("@ImageId", imageId);
                    await deleteCommand.ExecuteNonQueryAsync();

                    // Delete physical file
                    var physicalPath = Path.Combine(_webHostEnvironment.WebRootPath, filePath.TrimStart('/'));
                    if (File.Exists(physicalPath))
                    {
                        File.Delete(physicalPath);
                    }

                    await LogActionAsync(surveyId, "Image Deleted", $"Image ID: {imageId}", userId, "", "");
                    return true;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting image {ImageId}", imageId);
            }

            return false;
        }

        public async Task<SurveyImage?> GetImageAsync(int imageId)
        {
            try
            {
                using var connection = new SqlConnection(DBConnection.ConnectionString);
                await connection.OpenAsync();

                var query = @"
                    SELECT Id, SurveyId, PageName, FilePath, OriginalFileName, ContentType, FileSize, UploadedBy, UploadedAt, IsActive
                    FROM SurveyImages 
                    WHERE Id = @ImageId AND IsActive = 1";

                using var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@ImageId", imageId);

                using var reader = await command.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return new SurveyImage
                    {
                        Id = reader.GetInt32("Id"),
                        SurveyId = reader.GetInt32("SurveyId"),
                        PageName = reader.GetString("PageName"),
                        FilePath = reader.GetString("FilePath"),
                        OriginalFileName = reader.GetString("OriginalFileName"),
                        ContentType = reader.GetString("ContentType"),
                        FileSize = reader.GetInt64("FileSize"),
                        UploadedBy = reader.GetString("UploadedBy"),
                        UploadedAt = reader.GetDateTime("UploadedAt"),
                        IsActive = reader.GetBoolean("IsActive")
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting image {ImageId}", imageId);
            }

            return null;
        }

        public async Task<bool> MarkPageCompletedAsync(int surveyId, string pageName, string userId)
        {
            try
            {
                using var connection = new SqlConnection(DBConnection.ConnectionString);
                await connection.OpenAsync();

                var query = @"
                    MERGE SurveyCompletionStatus AS target
                    USING (SELECT @SurveyId as SurveyId, @PageName as PageName) AS source
                    ON target.SurveyId = source.SurveyId AND target.PageName = source.PageName
                    WHEN MATCHED THEN
                        UPDATE SET IsCompleted = 1, CompletedAt = GETDATE(), CompletedBy = @UserId
                    WHEN NOT MATCHED THEN
                        INSERT (SurveyId, PageName, IsCompleted, CompletedAt, CompletedBy, [Order])
                        VALUES (@SurveyId, @PageName, 1, GETDATE(), @UserId, 0);";

                using var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@SurveyId", surveyId);
                command.Parameters.AddWithValue("@PageName", pageName);
                command.Parameters.AddWithValue("@UserId", userId);

                await command.ExecuteNonQueryAsync();

                await LogActionAsync(surveyId, "Page Completed", $"Page: {pageName}", userId, "", "");

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking page completed for Survey {SurveyId}, Page {PageName}",
                    surveyId, pageName);
                return false;
            }
        }

        public async Task<bool> IsPageCompletedAsync(int surveyId, string pageName, string userId)
        {
            try
            {
                using var connection = new SqlConnection(DBConnection.ConnectionString);
                await connection.OpenAsync();

                var query = @"
                    SELECT COUNT(1) 
                    FROM SurveyCompletionStatus 
                    WHERE SurveyId = @SurveyId 
                      AND PageName = @PageName 
                      AND IsCompleted = 1";

                using var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@SurveyId", surveyId);
                command.Parameters.AddWithValue("@PageName", pageName);

                var result = await command.ExecuteScalarAsync();
                return Convert.ToInt32(result) > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking page completion for Survey {SurveyId}, Page {PageName}",
                    surveyId, pageName);
                return false;
            }
        }

        public async Task<List<SurveyCompletionStatus>> GetCompletionStatusAsync(int surveyId, string userId)
        {
            var completionStatus = new List<SurveyCompletionStatus>();

            try
            {
                using var connection = new SqlConnection(DBConnection.ConnectionString);
                await connection.OpenAsync();

                var query = @"
                    SELECT Id, SurveyId, PageName, IsCompleted, CompletedAt, CompletedBy, [Order]
                    FROM SurveyCompletionStatus 
                    WHERE SurveyId = @SurveyId
                    ORDER BY [Order], PageName";

                using var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@SurveyId", surveyId);

                using var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    completionStatus.Add(new SurveyCompletionStatus
                    {
                        Id = reader.GetInt32("Id"),
                        SurveyId = reader.GetInt32("SurveyId"),
                        PageName = reader.GetString("PageName"),
                        IsCompleted = reader.GetBoolean("IsCompleted"),
                        CompletedAt = reader.IsDBNull("CompletedAt") ? null : reader.GetDateTime("CompletedAt"),
                        CompletedBy = reader.IsDBNull("CompletedBy") ? "" : reader.GetString("CompletedBy"),
                        Order = reader.GetInt32("Order")
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting completion status for Survey {SurveyId}", surveyId);
            }

            return completionStatus;
        }

        public async Task LogActionAsync(int surveyId, string action, string description, string userId, string ipAddress, string userAgent)
        {
            try
            {
                using var connection = new SqlConnection(DBConnection.ConnectionString);
                await connection.OpenAsync();

                var query = @"
                    INSERT INTO SurveyAuditLogs (SurveyId, Action, Description, UserId, Timestamp, IpAddress, UserAgent)
                    VALUES (@SurveyId, @Action, @Description, @UserId, GETDATE(), @IpAddress, @UserAgent)";

                using var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@SurveyId", surveyId);
                command.Parameters.AddWithValue("@Action", action);
                command.Parameters.AddWithValue("@Description", description);
                command.Parameters.AddWithValue("@UserId", userId);
                command.Parameters.AddWithValue("@IpAddress", ipAddress);
                command.Parameters.AddWithValue("@UserAgent", userAgent);

                await command.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error logging action for Survey {SurveyId}", surveyId);
            }
        }

        private bool IsValidJson(string json)
        {
            try
            {
                JsonDocument.Parse(json);
                return true;
            }
            catch (JsonException)
            {
                return false;
            }
        }

        private async Task DeleteCorruptedDraftAsync(int surveyId, string pageName, string userId)
        {
            try
            {
                using var connection = new SqlConnection(DBConnection.ConnectionString);
                await connection.OpenAsync();

                var query = @"
                    DELETE FROM SurveyDrafts 
                    WHERE SurveyId = @SurveyId 
                      AND PageName = @PageName 
                      AND UserId = @UserId";

                using var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@SurveyId", surveyId);
                command.Parameters.AddWithValue("@PageName", pageName);
                command.Parameters.AddWithValue("@UserId", userId);

                await command.ExecuteNonQueryAsync();

                _logger.LogWarning("Deleted corrupted draft for Survey {SurveyId}, Page {PageName}, User {UserId}",
                    surveyId, pageName, userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting corrupted draft for Survey {SurveyId}, Page {PageName}, User {UserId}",
                    surveyId, pageName, userId);
            }
        }
    }
}
