using RestaurantPOS.DAL.Models;

namespace RestaurantPOS.BLL.Services
{
    public interface IMenuService
    {
        Task<List<MenuItem>> GetAllAsync();
        Task<List<MenuItem>> GetAvailableAsync();
        Task<MenuItem> AddAsync(MenuItem item);
        Task UpdateAsync(MenuItem item);
        Task DeleteAsync(int id);
        Task ToggleAvailabilityAsync(int id);
        Task SeedAsync();
    }
}
