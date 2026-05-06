namespace RestaurantPOS.BLL.Reports
{
    /// <summary>
    /// Top-level KPIs for a date range.
    /// </summary>
    public class SalesSummary
    {
        public DateTime From { get; set; }
        public DateTime To { get; set; }

        public int OrderCount { get; set; }
        public int ItemsSold { get; set; }
        public decimal Revenue { get; set; }
        public decimal Tax { get; set; }
        public decimal Discounts { get; set; }
        public decimal AverageOrderValue =>
            OrderCount == 0 ? 0 : Revenue / OrderCount;

        public List<TopMenuItem> TopItems { get; set; } = new();
        public List<PaymentMethodSlice> PaymentBreakdown { get; set; } = new();
        public List<DailyRevenuePoint> Daily { get; set; } = new();
    }

    public class TopMenuItem
    {
        public string Name { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Revenue { get; set; }
    }

    public class PaymentMethodSlice
    {
        public string Method { get; set; } = string.Empty;
        public int Count { get; set; }
        public decimal Total { get; set; }
    }

    public class DailyRevenuePoint
    {
        public DateTime Day { get; set; }
        public decimal Revenue { get; set; }
        public int OrderCount { get; set; }
    }
}
