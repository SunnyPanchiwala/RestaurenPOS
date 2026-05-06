using RestaurantPOS.BLL.Reports;

namespace RestaurantPOS.BLL.Services
{
    public interface IReportService
    {
        Task<SalesSummary> GetSummaryAsync(DateTime from, DateTime to);
    }
}
