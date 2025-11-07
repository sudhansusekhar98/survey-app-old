using AnalyticaDocs.Models;
using AnalyticaDocs.Util;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace AnalyticaDocs.Repo
{
    public class NoticeBoardRepo : INoticeBoard
    {
        public async Task<List<NoticeBoardModel>> GetActiveNotices()
        {
            var notices = new List<NoticeBoardModel>();
            try
            {
                using var con = new SqlConnection(DBConnection.ConnectionString);
                using var cmd = new SqlCommand("SP_GetActiveNotices", con);
                cmd.CommandType = CommandType.StoredProcedure;

                await con.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    notices.Add(MapReaderToModel(reader));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetActiveNotices: {ex.Message}");
            }
            return notices;
        }

        public async Task<List<NoticeBoardModel>> GetAllNotices()
        {
            var notices = new List<NoticeBoardModel>();
            try
            {
                using var con = new SqlConnection(DBConnection.ConnectionString);
                using var cmd = new SqlCommand("SP_GetAllNotices", con);
                cmd.CommandType = CommandType.StoredProcedure;

                await con.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    notices.Add(MapReaderToModel(reader));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetAllNotices: {ex.Message}");
            }
            return notices;
        }

        public async Task<NoticeBoardModel?> GetNoticeByID(int noticeID)
        {
            try
            {
                using var con = new SqlConnection(DBConnection.ConnectionString);
                using var cmd = new SqlCommand("SP_GetNoticeByID", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@NoticeID", noticeID);

                await con.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return MapReaderToModel(reader);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetNoticeByID: {ex.Message}");
            }
            return null;
        }

        public async Task<int> InsertNotice(NoticeBoardModel notice)
        {
            try
            {
                using var con = new SqlConnection(DBConnection.ConnectionString);
                using var cmd = new SqlCommand("SP_InsertNotice", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Title", notice.Title);
                cmd.Parameters.AddWithValue("@Description", (object?)notice.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@NoticeType", notice.NoticeType);
                cmd.Parameters.AddWithValue("@Priority", notice.Priority);
                cmd.Parameters.AddWithValue("@CreatedBy", notice.CreatedBy);
                cmd.Parameters.AddWithValue("@CreatedByUserID", notice.CreatedByUserID);
                cmd.Parameters.AddWithValue("@ExpiryDate", (object?)notice.ExpiryDate ?? DBNull.Value);

                await con.OpenAsync();
                var result = await cmd.ExecuteScalarAsync();
                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in InsertNotice: {ex.Message}");
            }
            return 0;
        }

        public async Task<NoticeOperationResult> UpdateNotice(NoticeBoardModel notice, int updaterUserID)
        {
            try
            {
                using var con = new SqlConnection(DBConnection.ConnectionString);
                using var cmd = new SqlCommand("SP_UpdateNotice", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@NoticeID", notice.NoticeID);
                cmd.Parameters.AddWithValue("@Title", notice.Title);
                cmd.Parameters.AddWithValue("@Description", (object?)notice.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@NoticeType", notice.NoticeType);
                cmd.Parameters.AddWithValue("@Priority", notice.Priority);
                cmd.Parameters.AddWithValue("@IsActive", notice.IsActive);
                cmd.Parameters.AddWithValue("@LastModifiedBy", notice.LastModifiedBy ?? string.Empty);
                cmd.Parameters.AddWithValue("@ExpiryDate", (object?)notice.ExpiryDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@UpdaterUserID", updaterUserID);

                await con.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return new NoticeOperationResult
                    {
                        Success = Convert.ToBoolean(reader.GetInt32(reader.GetOrdinal("Success"))),
                        Message = reader.GetString(reader.GetOrdinal("Message"))
                    };
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in UpdateNotice: {ex.Message}");
                return new NoticeOperationResult { Success = false, Message = ex.Message };
            }
            return new NoticeOperationResult { Success = false, Message = "Update failed" };
        }

        public async Task<NoticeOperationResult> DeleteNotice(int noticeID, int deleterUserID)
        {
            try
            {
                using var con = new SqlConnection(DBConnection.ConnectionString);
                using var cmd = new SqlCommand("SP_DeleteNotice", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@NoticeID", noticeID);
                cmd.Parameters.AddWithValue("@DeleterUserID", deleterUserID);

                await con.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return new NoticeOperationResult
                    {
                        Success = Convert.ToBoolean(reader.GetInt32(reader.GetOrdinal("Success"))),
                        Message = reader.GetString(reader.GetOrdinal("Message"))
                    };
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in DeleteNotice: {ex.Message}");
                return new NoticeOperationResult { Success = false, Message = ex.Message };
            }
            return new NoticeOperationResult { Success = false, Message = "Delete failed" };
        }

        public async Task<List<NoticeBoardModel>> GetRecentNotices(int topCount = 5)
        {
            var notices = new List<NoticeBoardModel>();
            try
            {
                using var con = new SqlConnection(DBConnection.ConnectionString);
                using var cmd = new SqlCommand("SP_GetRecentNotices", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TopCount", topCount);

                await con.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    notices.Add(new NoticeBoardModel
                    {
                        NoticeID = reader.GetInt32(reader.GetOrdinal("NoticeID")),
                        Title = reader.GetString(reader.GetOrdinal("Title")),
                        Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                        NoticeType = reader.GetString(reader.GetOrdinal("NoticeType")),
                        Priority = reader.GetInt32(reader.GetOrdinal("Priority")),
                        CreatedBy = reader.GetString(reader.GetOrdinal("CreatedBy")),
                        CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate"))
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetRecentNotices: {ex.Message}");
            }
            return notices;
        }

        private NoticeBoardModel MapReaderToModel(SqlDataReader reader)
        {
            return new NoticeBoardModel
            {
                NoticeID = reader.GetInt32(reader.GetOrdinal("NoticeID")),
                Title = reader.GetString(reader.GetOrdinal("Title")),
                Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                NoticeType = reader.GetString(reader.GetOrdinal("NoticeType")),
                Priority = reader.GetInt32(reader.GetOrdinal("Priority")),
                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                CreatedBy = reader.GetString(reader.GetOrdinal("CreatedBy")),
                CreatedByUserID = reader.GetInt32(reader.GetOrdinal("CreatedByUserID")),
                CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
                LastModifiedBy = reader.IsDBNull(reader.GetOrdinal("LastModifiedBy")) ? null : reader.GetString(reader.GetOrdinal("LastModifiedBy")),
                LastModifiedDate = reader.IsDBNull(reader.GetOrdinal("LastModifiedDate")) ? null : reader.GetDateTime(reader.GetOrdinal("LastModifiedDate")),
                ExpiryDate = reader.IsDBNull(reader.GetOrdinal("ExpiryDate")) ? null : reader.GetDateTime(reader.GetOrdinal("ExpiryDate"))
            };
        }
    }
}
