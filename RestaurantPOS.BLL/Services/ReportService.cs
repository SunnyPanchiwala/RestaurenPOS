using Microsoft.EntityFrameworkCore;
using RestaurantPOS.BLL.Reports;
using RestaurantPOS.DAL.Data;

namespace RestaurantPOS.BLL.Services
{
    /// <summary>
    /// Computes sales reports over a date range. Only Paid orders contribute to
    /// revenue; pending/abandoned orders are excluded.
    /// </summary>
    public class ReportService : IReportService
    {
        private readonly AppDbContext _db;
        public ReportService(AppDbContext db) => _db = db;

        public async Task<SalesSummary> GetSummaryAsync(DateTime from, DateTime to)
        {
            // Treat 'to' as inclusive end-of-day
            var fromUtc = from.Date;
            var toExcl = to.Date.AddDays(1);

            var orders = await _db.Orders
                .Include(o => o.OrderItems).ThenInclude(oi => oi.MenuItem)
                .Include(o => o.Payment)
                .Where(o => o.PaymentStatus == "Paid"
                            && o.Date >= fromUtc
                            && o.Date < toExcl)
                .ToListAsync();

            var summary = new SalesSummary
            {
                From = fromUtc,
                To = to.Date,
                OrderCount = orders.Count,
                Revenue = orders.Sum(o => o.TotalAmount),
                Tax = orders.Sum(o => o.TaxAmount),
                Discounts = orders.Sum(o => o.DiscountAmount),
                ItemsSold = orders.Sum(o => o.OrderItems.Sum(oi => oi.Quantity))
            };

            summary.TopItems = orders
                .SelectMany(o => o.OrderItems)
                .GroupBy(oi => oi.MenuItem?.Name ?? $"#{oi.MenuItemId}")
                .Select(g => new TopMenuItem
                {
                    Name = g.Key,
                    Quantity = g.Sum(x => x.Quantity),
                    Revenue = g.Sum(x => x.Quantity * x.Price)
                })
                .OrderByDescending(x => x.Quantity)
                .Take(10)
                .ToList();

            summary.PaymentBreakdown = orders
                .Where(o => o.Payment != null)
                .GroupBy(o => o.Payment!.Method)
                .Select(g => new PaymentMethodSlice
                {
                    Method = g.Key,
                    Count = g.Count(),
                    Total = g.Sum(o => o.TotalAmount)
                })
                .OrderByDescending(x => x.Total)
                .ToList();

            summary.Daily = orders
                .GroupBy(o => o.Date.Date)
                .Select(g => new DailyRevenuePoint
                {
                    Day = g.Key,
                    Revenue = g.Sum(o => o.TotalAmount),
                    OrderCount = g.Count()
                })
                .OrderBy(p => p.Day)
                .ToList();

            return summary;
        }
    }
}
