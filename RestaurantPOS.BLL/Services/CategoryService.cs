using Microsoft.EntityFrameworkCore;
using RestaurantPOS.DAL.Data;
using RestaurantPOS.DAL.Models;

namespace RestaurantPOS.BLL.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _db;
        public CategoryService(AppDbContext db) => _db = db;

        public Task<List<Category>> GetAllAsync() =>
            _db.Categories.OrderBy(c => c.Name).ToListAsync();

        public async Task<Category> AddAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Category name is required.");

            var category = new Category { Name = name.Trim() };
            _db.Categories.Add(category);
            await _db.SaveChangesAsync();
            return category;
        }

        public async Task UpdateAsync(Category category)
        {
            _db.Categories.Update(category);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var c = await _db.Categories.FindAsync(id);
            if (c == null) return;
            _db.Categories.Remove(c);
            await _db.SaveChangesAsync();
        }

        public async Task SeedAsync()
        {
            if (await _db.Categories.AnyAsync()) return;

            _db.Categories.AddRange(
                new Category { Name = "Beverages" },
                new Category { Name = "Starters" },
                new Category { Name = "Main Course" },
                new Category { Name = "Desserts" }
            );
            await _db.SaveChangesAsync();
        }
    }
}
