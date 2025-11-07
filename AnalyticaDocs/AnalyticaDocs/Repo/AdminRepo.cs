using AnalyticaDocs.Models;
using AnalyticaDocs.Util;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AnalyticaDocs.Repo
{
    public class AdminRepo : IAdmin
    {
        public bool AddUser(UserModel obj)
        {
             try
            {
                using var con = new SqlConnection(DBConnection.ConnectionString);
                using var cmd = new SqlCommand("dbo.SpCreateUser", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@LoginId", obj.LoginId);
                cmd.Parameters.AddWithValue("@LoginName", obj.LoginName);
                cmd.Parameters.AddWithValue("@LoginPassword", obj.LoginPassword);
                cmd.Parameters.AddWithValue("@RoleId", obj.RoleId);
                cmd.Parameters.AddWithValue("@RegionId", obj.RegionId ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@MobileNo", obj.MobileNo ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@EmailID", obj.EmailID ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@CreatedBy", obj.CreateBy);

                var userIdParam = new SqlParameter("@UserId", SqlDbType.Int) { Direction = ParameterDirection.Output };
                var successParam = new SqlParameter("@Success", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                var messageParam = new SqlParameter("@Message", SqlDbType.VarChar, 500) { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(userIdParam);
                cmd.Parameters.Add(successParam);
                cmd.Parameters.Add(messageParam);

                con.Open();
                cmd.ExecuteNonQuery();
                
                bool success = (bool)successParam.Value;
                return success;
            }
            catch (Exception ex)
            {
                // log ex.ToString()
                throw;
            }
        }

        public bool UpdateUser(UserModel obj)
        {
            try
            {
                using var con = new SqlConnection(DBConnection.ConnectionString);
                using var cmd = new SqlCommand("dbo.SpUpdateUser", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserId", obj.UserId);
                cmd.Parameters.AddWithValue("@LoginName", obj.LoginName);
                cmd.Parameters.AddWithValue("@RoleId", obj.RoleId);
                cmd.Parameters.AddWithValue("@RegionId", obj.RegionId ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@MobileNo", obj.MobileNo);
                cmd.Parameters.AddWithValue("@EmailID", obj.EmailID);
                cmd.Parameters.AddWithValue("@ISActive", obj.ISActive);
                cmd.Parameters.AddWithValue("@ModifiedBy", obj.CreateBy);
                
                var successParam = new SqlParameter("@Success", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                var messageParam = new SqlParameter("@Message", SqlDbType.VarChar, 500) { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(successParam);
                cmd.Parameters.Add(messageParam);

                con.Open();
                cmd.ExecuteNonQuery();
                
                bool success = (bool)successParam.Value;
                return success;
            }
            catch (Exception ex)
            {
                // log ex.ToString()
                throw;
            }
        }

        public bool ChangePassword(int userId, string currentPassword, string newPassword)
        {
            try
            {
                using var con = new SqlConnection(DBConnection.ConnectionString);
                using var cmd = new SqlCommand("dbo.SpUsers", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SpType", 8);
                cmd.Parameters.AddWithValue("@UserID", userId);
                cmd.Parameters.AddWithValue("@LoginPassword", currentPassword);
                cmd.Parameters.AddWithValue("@NewPassword", newPassword);

                con.Open();
                int result = cmd.ExecuteNonQuery();
                if (result >= 0)
                    return true;
                else
                    return false;
            }
            catch (Exception ex)
            {
                // log ex.ToString()
                throw;
            }
        }

        public List<UserModel> GetAllDetails()
        {
            try
            {
                using var con = new SqlConnection(DBConnection.ConnectionString);
                using var cmd = new SqlCommand("dbo.SpGetUsersByRoleAndRegion", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@RoleId", DBNull.Value);
                cmd.Parameters.AddWithValue("@RegionId", DBNull.Value);
                cmd.Parameters.AddWithValue("@IsActive", "Y");

                con.Open();

                using var adapter = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                adapter.Fill(dt);

                List<UserModel> records = SqlDbHelper.DataTableToList<UserModel>(dt);
                
                // Add row numbers
                int srno = 1;
                foreach (var record in records)
                {
                    record.Srno = srno++;
                }
                
                return records; 
            }
            catch (Exception ex)
            {
                // log ex.ToString()
                throw;
            }
        }

        public UserLoginModel? GetLoginUser(UserLoginModel obj)
        {
            try
            {
                using var con = new SqlConnection(DBConnection.ConnectionString);
                using var cmd = new SqlCommand("dbo.SpAuthenticateUser", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@LoginId", obj.LoginId);
                cmd.Parameters.AddWithValue("@LoginPassword", obj.LoginPassword);

                con.Open();

                using var adapter = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                adapter.Fill(dt);

                List<UserLoginModel> record = SqlDbHelper.DataTableToList<UserLoginModel>(dt);
                return record.FirstOrDefault();
            }
            catch (Exception ex)
            {
                // TODO: log ex.ToString()
                throw;
            }

        }

        public List<UserModel> GetRoles()
        {
            try
            {
                using var con = new SqlConnection(DBConnection.ConnectionString);
                using var cmd = new SqlCommand("dbo.SpUsers", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SpType", 5);

                con.Open();

                using var adapter = new SqlDataAdapter(cmd);
                var dt = new DataTable();

                adapter.Fill(dt);
                List<UserModel> records = SqlDbHelper.DataTableToList<UserModel>(dt);
                return records;
            }
            catch (Exception ex)
            {
                // log ex.ToString()
                throw;
            }
        }

        public UserModel? GetUserById(int id)
        {
            try
            {
                using var con = new SqlConnection(DBConnection.ConnectionString);
                using var cmd = new SqlCommand("dbo.SpGetUserById", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserId", id);
                con.Open();

                using var adapter = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                adapter.Fill(dt);
                List<UserModel> users = SqlDbHelper.DataTableToList<UserModel>(dt);
                return users.FirstOrDefault();
            }
            catch (Exception ex)
            {
                // log ex.ToString()
                throw;
            }
        }

        public List<UsersRightsModel> GetUserRights(int RecordID)
        {
            try
            {
                using var con = new SqlConnection(DBConnection.ConnectionString);
                using var cmd = new SqlCommand("dbo.SpUserRights", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SpType", 2);
                cmd.Parameters.AddWithValue("@UserID", RecordID);

                con.Open();

                using var adapter = new SqlDataAdapter(cmd);
                var dt = new DataTable();

                adapter.Fill(dt);
                List<UsersRightsModel> records = SqlDbHelper.DataTableToList<UsersRightsModel>(dt);
                return records;
            }
            catch (Exception ex)
            {
                // log ex.ToString()
                throw;
            }
        }

        public bool UpdateRights(UsersRightsFormModel model)
        {
            using var con = new SqlConnection(DBConnection.ConnectionString);
            con.Open();

            using var transaction = con.BeginTransaction();
            try
            {
                foreach (var right in model.RightsList)
                {
                    using var cmd = new SqlCommand("dbo.SpUserRights", con, transaction);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@SpType", 1);
                    cmd.Parameters.AddWithValue("@UserID", model.UserID);
                    cmd.Parameters.AddWithValue("@RightsID", right.RightsID);
                    cmd.Parameters.AddWithValue("@RegionID", right.RegionID);
                    cmd.Parameters.AddWithValue("@IsView", right.IsView ? 'Y' : 'N' );
                    cmd.Parameters.AddWithValue("@IsCreate", right.IsCreate ? 'Y' : 'N');
                    cmd.Parameters.AddWithValue("@IsUpdate", right.IsUpdate ? 'Y' : 'N');
                    cmd.Parameters.AddWithValue("@IsActive", model.IsActive); 
                    cmd.Parameters.AddWithValue("@CreateBy", model.CreateBy); 

                    int result = cmd.ExecuteNonQuery();
                    if (result <= 0)
                    {
                        transaction.Rollback();
                        return false;
                    }
                }

                transaction.Commit();
                return true;
            }
            catch (Exception)
            {
                transaction.Rollback();
                return false;
            }
        }

    }

}
