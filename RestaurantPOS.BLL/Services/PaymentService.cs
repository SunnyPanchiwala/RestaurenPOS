using Microsoft.EntityFrameworkCore;
using RestaurantPOS.DAL.Data;
using RestaurantPOS.DAL.Models;

namespace RestaurantPOS.BLL.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly AppDbContext _db;
        public PaymentService(AppDbContext db) => _db = db;

        public async Task<Payment> RecordPaymentAsync(int orderId, string method, decimal tendered, string? reference = null)
        {
            var order = await _db.Orders.FirstOrDefaultAsync(o => o.Id == orderId)
                        ?? throw new InvalidOperationException($"Order #{orderId} not found.");

            if (string.IsNullOrWhiteSpace(method))
                throw new ArgumentException("Payment method is required.");

            // For non-cash, treat tendered as exactly the bill total
            if (method != "Cash") tendered = order.TotalAmount;

            if (tendered < order.TotalAmount)
                throw new InvalidOperationException("Tendered amount is less than total.");

            var payment = new Payment
            {
                OrderId = order.Id,
                Method = method,
                Amount = order.TotalAmount,
                Tendered = tendered,
                ChangeAmount = method == "Cash" ? tendered - order.TotalAmount : 0,
                Reference = reference,
                PaidAt = DateTime.Now
            };

            _db.Payments.Add(payment);
            order.PaymentStatus = "Paid";
            await _db.SaveChangesAsync();

            return payment;
        }

        public Task<Payment?> GetByOrderIdAsync(int orderId) =>
            _db.Payments.FirstOrDefaultAsync(p => p.OrderId == orderId);
    }
}
