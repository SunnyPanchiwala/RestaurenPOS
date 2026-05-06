using RestaurantPOS.DAL.Models;

namespace RestaurantPOS.BLL.Services
{
    public interface IPaymentService
    {
        /// <summary>Creates and persists a payment for an existing order.</summary>
        Task<Payment> RecordPaymentAsync(int orderId, string method, decimal tendered, string? reference = null);

        Task<Payment?> GetByOrderIdAsync(int orderId);
    }
}
