using RestaurantPOS.DAL.Models;

namespace RestaurantPOS.BLL.Services
{
    public interface IAuthService
    {
        Task<User?> LoginAsync(string username, string password);
        Task SeedAdminAsync();
    }
}
