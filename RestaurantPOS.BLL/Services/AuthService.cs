using Microsoft.EntityFrameworkCore;
using RestaurantPOS.BLL.Helpers;
using RestaurantPOS.DAL.Data;
using RestaurantPOS.DAL.Models;

namespace RestaurantPOS.BLL.Services
{
    /// <summary>
    /// Authentication service - login + admin seeding.
    /// </summary>
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _db;

        public AuthService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<User?> LoginAsync(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return null;

            var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == username);
            if (user == null) return null;

            return PasswordHasher.Verify(password, user.PasswordHash) ? user : null;
        }

        /// <summary>
        /// Ensures a default admin user exists. Username: admin / Password: admin123
        /// </summary>
        public async Task SeedAdminAsync()
        {
            if (!await _db.Users.AnyAsync(u => u.Role == "Admin"))
            {
                _db.Users.Add(new User
                {
                    Username = "admin",
                    PasswordHash = PasswordHasher.Hash("admin123"),
                    Role = "Admin"
                });
                await _db.SaveChangesAsync();
            }

            // Add a default Staff account too if no staff exists
            if (!await _db.Users.AnyAsync(u => u.Role == "Staff"))
            {
                _db.Users.Add(new User
                {
                    Username = "staff",
                    PasswordHash = PasswordHasher.Hash("staff123"),
                    Role = "Staff"
                });
                await _db.SaveChangesAsync();
            }
        }
    }
}
