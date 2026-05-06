using Microsoft.EntityFrameworkCore;
using RestaurantPOS.DAL.Data;
using RestaurantPOS.DAL.Models;

namespace RestaurantPOS.BLL.Services
{
    public class OrderService : IOrderService
    {
        private readonly AppDbContext _db;
        public OrderService(AppDbContext db) => _db = db;

        public async Task<Order> PlaceOrderAsync(
            IEnumerable<OrderItem> items,
            decimal subTotal,
            decimal taxAmount,
            decimal discountAmount)
        {
            var list = items?.ToList() ?? new List<OrderItem>();
            if (list.Count == 0)
                throw new InvalidOperationException("Cannot place an empty order.");

            var total = subTotal + taxAmount - discountAmount;
            if (total < 0) total = 0;

            var order = new Order
            {
                Date = DateTime.Now,
                SubTotal = subTotal,
                TaxAmount = taxAmount,
                DiscountAmount = discountAmount,
                TotalAmount = total,
                PaymentStatus = "Pending",
                OrderItems = list
            };

            _db.Orders.Add(order);
            await _db.SaveChangesAsync();
            return order;
        }

        public Task<List<Order>> GetRecentAsync(int take = 50) =>
            _db.Orders
               .Include(o => o.OrderItems).ThenInclude(oi => oi.MenuItem)
               .Include(o => o.Payment)
               .OrderByDescending(o => o.Date)
               .Take(take)
               .ToListAsync();

        public Task<Order?> GetByIdAsync(int id) =>
            _db.Orders
               .Include(o => o.OrderItems).ThenInclude(oi => oi.MenuItem)
               .Include(o => o.Payment)
               .FirstOrDefaultAsync(o => o.Id == id);

        public Task<List<Order>> GetByDateRangeAsync(DateTime fromInclusive, DateTime toExclusive) =>
            _db.Orders
               .Include(o => o.OrderItems).ThenInclude(oi => oi.MenuItem)
               .Include(o => o.Payment)
               .Where(o => o.Date >= fromInclusive && o.Date < toExclusive)
               .OrderByDescending(o => o.Date)
               .ToListAsync();
    }
}
