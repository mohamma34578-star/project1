using System.Data.SQLite;
using WatthaqArchiveSystem.Models;
using BCrypt.Net; // تأكد من وجود المكتبة

namespace WatthaqArchiveSystem.Services
{
    public class AuthService
    {
        public static User CurrentUser { get; private set; }

        public static bool Login(string username, string password)
        {
            using (var connection = DatabaseService.GetConnection())
            {
                connection.Open();
                string query = "SELECT Id, Username, Password, FullName, Role, IsActive FROM Users WHERE Username = @u AND IsActive = 1 LIMIT 1";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@u", username);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string storedHash = reader.GetString(2);
                            // التحقق من الهاش
                            if (BCrypt.Net.BCrypt.Verify(password, storedHash))
                            {
                                CurrentUser = new User
                                {
                                    Id = reader.GetInt32(0),
                                    Username = reader.GetString(1),
                                    FullName = reader.GetString(3),
                                    Role = reader.GetString(4)
                                };
                                return true;
                            }
                        }
                    }
                }
            }
            return false;
        }

        public static void Logout() => CurrentUser = null;
    }
}