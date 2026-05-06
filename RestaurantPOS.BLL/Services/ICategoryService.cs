using RestaurantPOS.DAL.Models;

namespace RestaurantPOS.BLL.Services
{
    public interface ICategoryService
    {
        Task<List<Category>> GetAllAsync();
        Task<Category> AddAsync(string name);
        Task UpdateAsync(Category category);
        Task DeleteAsync(int id);
        Task SeedAsync();
    }
}
