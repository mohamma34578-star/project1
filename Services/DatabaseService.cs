using System;
using System.Data.SQLite;
using System.IO;

namespace WatthaqArchiveSystem.Services
{
    public class DatabaseService
    {
        private static string _dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "WatthaqDB.db");
        private static string _connectionString = $"Data Source={_dbPath};Version=3;";

        public static SQLiteConnection GetConnection() => new SQLiteConnection(_connectionString);

        public static void InitializeDatabase()
        {
            if (!File.Exists(_dbPath))
            {
                SQLiteConnection.CreateFile(_dbPath);
                CreateTables();
                InsertDefaultData();
            }
        }

        private static void CreateTables()
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                using (var command = new SQLiteCommand(connection))
                {
                    // جدول المستخدمين
                    command.CommandText = @"
                        CREATE TABLE IF NOT EXISTS Users (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Username TEXT NOT NULL UNIQUE,
                            Password TEXT NOT NULL,
                            FullName TEXT NOT NULL,
                            Role TEXT NOT NULL,
                            IsActive INTEGER DEFAULT 1,
                            CreatedDate TEXT NOT NULL,
                            LastLoginDate TEXT
                        )";
                    command.ExecuteNonQuery();

                    // جدول الإعدادات (جديد)
                    command.CommandText = @"
                        CREATE TABLE IF NOT EXISTS Settings (
                            Key TEXT PRIMARY KEY,
                            Value TEXT
                        )";
                    command.ExecuteNonQuery();

                    // بقية الجداول (Categories, Documents)... (نفس القديم)
                    command.CommandText = @"CREATE TABLE IF NOT EXISTS Categories (Id INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT UNIQUE, Description TEXT, Color TEXT, IsActive INTEGER DEFAULT 1)";
                    command.ExecuteNonQuery();

                    command.CommandText = @"CREATE TABLE IF NOT EXISTS Documents (Id INTEGER PRIMARY KEY AUTOINCREMENT, Title TEXT, Description TEXT, CategoryId INTEGER, FilePath TEXT, FileType TEXT, CreatedDate TEXT, CreatedBy INTEGER)";
                    command.ExecuteNonQuery();
                }
            }
        }

        private static void InsertDefaultData()
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                // تشفير كلمة مرور الأدمن الافتراضية
                // ملاحظة: تأكد من تنصيب BCrypt.Net-Next
                string hashedPassword = BCrypt.Net.BCrypt.HashPassword("admin");

                string sql = "INSERT INTO Users (Username, Password, FullName, Role, CreatedDate) VALUES ('admin', @pass, 'المدير العام', 'Admin', @date)";
                using (var cmd = new SQLiteCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@pass", hashedPassword);
                    cmd.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}