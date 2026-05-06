using Microsoft.EntityFrameworkCore;
using RestaurantPOS.DAL.Data;
using RestaurantPOS.DAL.Models;

namespace RestaurantPOS.BLL.Services
{
    public class MenuService : IMenuService
    {
        private readonly AppDbContext _db;
        public MenuService(AppDbContext db) => _db = db;

        public Task<List<MenuItem>> GetAllAsync() =>
            _db.MenuItems.Include(m => m.Category).OrderBy(m => m.Name).ToListAsync();

        public Task<List<MenuItem>> GetAvailableAsync() =>
            _db.MenuItems.Include(m => m.Category)
                         .Where(m => m.IsAvailable)
                         .OrderBy(m => m.Name)
                         .ToListAsync();

        public async Task<MenuItem> AddAsync(MenuItem item)
        {
            _db.MenuItems.Add(item);
            await _db.SaveChangesAsync();
            await _db.Entry(item).Reference(m => m.Category).LoadAsync();
            return item;
        }

        public async Task UpdateAsync(MenuItem item)
        {
            _db.MenuItems.Update(item);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var item = await _db.MenuItems.FindAsync(id);
            if (item == null) return;
            _db.MenuItems.Remove(item);
            await _db.SaveChangesAsync();
        }

        public async Task ToggleAvailabilityAsync(int id)
        {
            var item = await _db.MenuItems.FindAsync(id);
            if (item == null) return;
            item.IsAvailable = !item.IsAvailable;
            await _db.SaveChangesAsync();
        }

        public async Task SeedAsync()
        {
            if (await _db.MenuItems.AnyAsync()) return;
            var categories = await _db.Categories.ToListAsync();
            if (!categories.Any()) return;

            int Cat(string n) => categories.First(c => c.Name == n).Id;

            _db.MenuItems.AddRange(
                new MenuItem { Name = "Espresso",      Price = 3.50m,  CategoryId = Cat("Beverages") },
                new MenuItem { Name = "Cappuccino",    Price = 4.50m,  CategoryId = Cat("Beverages") },
                new MenuItem { Name = "Iced Tea",      Price = 3.00m,  CategoryId = Cat("Beverages") },
                new MenuItem { Name = "Garlic Bread",  Price = 5.00m,  CategoryId = Cat("Starters") },
                new MenuItem { Name = "Caesar Salad",  Price = 7.50m,  CategoryId = Cat("Starters") },
                new MenuItem { Name = "Margherita Pizza", Price = 11.00m, CategoryId = Cat("Main Course") },
                new MenuItem { Name = "Spaghetti Carbonara", Price = 13.00m, CategoryId = Cat("Main Course") },
                new MenuItem { Name = "Grilled Chicken", Price = 14.50m, CategoryId = Cat("Main Course") },
                new MenuItem { Name = "Cheesecake",    Price = 6.00m,  CategoryId = Cat("Desserts") },
                new MenuItem { Name = "Tiramisu",      Price = 6.50m,  CategoryId = Cat("Desserts") }
            );
            await _db.SaveChangesAsync();
        }
    }
}
