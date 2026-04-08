using System;
using System.Configuration;
using System.Data.SqlClient;
using VisaCenter.Models;

namespace VisaCenter.Services
{
    public sealed class AuthService
    {
        private readonly string _connectionString;

        public AuthService()
        {
            var settings = ConfigurationManager.ConnectionStrings["VisaCenterDb"];
            if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
            {
                throw new InvalidOperationException("В App.config не найдена строка подключения VisaCenterDb.");
            }

            _connectionString = settings.ConnectionString;
        }

        public Manager Authenticate(string login, string password, string selectedRole)
        {
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                return null;
            }

            const string sql = @"
SELECT TOP (1) ManagerId, FullName, Email, RoleName
FROM dbo.Managers
WHERE IsActive = 1
  AND (Email = @Login OR FullName = @Login)
  AND PasswordHash = @Password
  AND RoleName = @RoleName;";

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Login", login.Trim());
                command.Parameters.AddWithValue("@Password", password);
                command.Parameters.AddWithValue("@RoleName", selectedRole);
                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    return new Manager
                    {
                        Id = reader.GetInt32(0),
                        FullName = reader.GetString(1),
                        Email = reader.GetString(2),
                        RoleName = reader.GetString(3)
                    };
                }
            }
        }
    }
}
