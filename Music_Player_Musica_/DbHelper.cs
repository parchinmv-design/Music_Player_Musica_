using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Windows;

namespace Music_Player_Musica_
{
    public static class DbHelper
    {
        private static readonly string ConnectionString =
            @"Server=(localdb)\mssqllocaldb;Database=MusicPlayerDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(bytes);
            }
        }

        public static bool RegisterUser(string username, string email, string password)
        {
            string hash = HashPassword(password);

            using (SqlConnection conn = GetConnection())
            {
                string query = "INSERT INTO Users (Username, Email, PasswordHash) VALUES (@Username, @Email, @Hash)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@Hash", hash);

                    try
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        return true;
                    }
                    catch (SqlException ex)
                    {
                        if (ex.Number == 2627 || ex.Number == 2601)
                        {
                            MessageBox.Show("Пользователь с таким логином или почтой уже существует!");
                        }
                        else
                        {
                            MessageBox.Show($"Ошибка базы данных: {ex.Message}");
                        }
                        return false;
                    }
                }
            }
        }

        public static int? LoginUser(string usernameOrEmail, string password)
        {
            string hash = HashPassword(password);

            using (SqlConnection conn = GetConnection())
            {
                string query = @"SELECT Id FROM Users 
                                WHERE (Username = @Login OR Email = @Login) 
                                AND PasswordHash = @Hash";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Login", usernameOrEmail);
                    cmd.Parameters.AddWithValue("@Hash", hash);

                    try
                    {
                        conn.Open();
                        object result = cmd.ExecuteScalar();
                        return result != null ? (int?)result : null;
                    }
                    catch
                    {
                        return null;
                    }
                }
            }
        }

        public static (string Username, string Email)? GetUserInfo(int userId)
        {
            if (userId == 0) return null;

            using (SqlConnection conn = GetConnection())
            {
                string query = "SELECT Username, Email FROM Users WHERE Id = @UserId";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return (reader["Username"].ToString(), reader["Email"].ToString());
                        }
                    }
                }
            }
            return null;
        }
        public static bool UpdateUsername(int userId, string newUsername)
        {
            using (SqlConnection conn = GetConnection())
            {
                string query = "UPDATE Users SET Username = @NewUsername WHERE Id = @UserId";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@NewUsername", newUsername);
                    cmd.Parameters.AddWithValue("@UserId", userId);

                    try
                    {
                        conn.Open();
                        return cmd.ExecuteNonQuery() > 0;
                    }
                    catch (SqlException ex)
                    {
                        if (ex.Number == 2627 || ex.Number == 2601)
                        {
                            MessageBox.Show("Это имя пользователя уже занято!");
                        }
                        else
                        {
                            MessageBox.Show($"Ошибка базы данных: {ex.Message}");
                        }
                        return false;
                    }
                }
            }
        }

        public static int GetOrAddTrack(string filePath, string title, string artist)
        {
            using (SqlConnection conn = GetConnection())
            {
                string selectQuery = "SELECT Id FROM Tracks WHERE FilePath = @Path";
                using (SqlCommand selectCmd = new SqlCommand(selectQuery, conn))
                {
                    selectCmd.Parameters.AddWithValue("@Path", filePath);
                    conn.Open();
                    object existingId = selectCmd.ExecuteScalar();
                    if (existingId != null) return (int)existingId;
                }

                string insertQuery = @"INSERT INTO Tracks (Title, Artist, FilePath) 
                                      VALUES (@Title, @Artist, @Path); SELECT CAST(SCOPE_IDENTITY() AS int);";
                using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                {
                    insertCmd.Parameters.AddWithValue("@Title", string.IsNullOrEmpty(title)
                        ? System.IO.Path.GetFileNameWithoutExtension(filePath) : title);
                    insertCmd.Parameters.AddWithValue("@Artist", string.IsNullOrEmpty(artist) ? "Неизвестный исполнитель" : artist);
                    insertCmd.Parameters.AddWithValue("@Path", filePath);

                    object newId = insertCmd.ExecuteScalar();
                    return (int)newId;
                }
            }
        }

        public static void AddLike(int userId, int trackId)
        {
            using (SqlConnection conn = GetConnection())
            {
                string query = @"IF NOT EXISTS (SELECT 1 FROM Likes WHERE UserId = @UserId AND TrackId = @TrackId)
                                 INSERT INTO Likes (UserId, TrackId) VALUES (@UserId, @TrackId)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.Parameters.AddWithValue("@TrackId", trackId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}