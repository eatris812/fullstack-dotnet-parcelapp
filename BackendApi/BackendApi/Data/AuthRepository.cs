using BackendApi.Models;
using Dapper;
using System.Data;
using System.Security.Cryptography;
using System.Text;

namespace BackendApi.Data
{
    public class AuthRepository
    {
        private readonly IDbConnection db;

        public AuthRepository(IDbConnection dbConnection)
        {
            this.db = dbConnection;
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            const string sql = "SELECT * FROM Users WHERE Email = @Email";
            return await this.db.QuerySingleOrDefaultAsync<User>(sql, new { Email = email });
        }

        public async Task<int> CreateUserAsync(User user, string rawPassword)
        {
            var existingUser = await this.GetUserByEmailAsync(user.Email);
            if (existingUser != null)
            {
                return 0; 
            }

            user.PasswordHash = this.HashPassword(rawPassword);

            const string sql = "INSERT INTO Users (Email, PasswordHash, Role) VALUES (@Email, @PasswordHash, @Role)";

            var result = await this.db.ExecuteAsync(sql, new {
                user.Email,
                user.PasswordHash,
                Role = (int)user.Role
            });

            return result;
        }

        public bool VerifyPassword(string inputPassword, string storedHash)
        {
            return this.HashPassword(inputPassword) == storedHash;
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }
}
