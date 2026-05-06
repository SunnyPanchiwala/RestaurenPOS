using RestaurantPOS.DAL.Models;

namespace RestaurantPOS.BLL.Services
{
    public interface IOrderService
    {
        /// <summary>
        /// Persists an order. SubTotal/Tax/Discount/Total are taken from the supplied
        /// values; OrderItems must be a fully-populated list.
        /// </summary>
        Task<Order> PlaceOrderAsync(IEnumerable<OrderItem> items, decimal subTotal = 0, decimal taxAmount = 0, decimal discountAmount = 0);

        Task<List<Order>> GetRecentAsync(int take = 50);

        Task<Order?> GetByIdAsync(int id);

        Task<List<Order>> GetByDateRangeAsync(DateTime fromInclusive, DateTime toExclusive);
    }
}
