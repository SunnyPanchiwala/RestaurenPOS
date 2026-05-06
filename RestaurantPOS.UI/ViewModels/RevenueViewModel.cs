using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using RestaurantPOS.BLL.Reports;
using RestaurantPOS.BLL.Services;
using RestaurantPOS.UI.Commands;

namespace RestaurantPOS.UI.ViewModels
{
    /// <summary>
    /// ViewModel for the Revenue Reports screen. Queries paid orders over a date
    /// range and exposes KPIs, top-selling items, payment breakdown, and daily totals.
    /// </summary>
    public class RevenueViewModel : BaseViewModel
    {
        private readonly IReportService _reportService;

        private bool _isBusy;
        private string _statusMessage = "Select a date range and click Generate Report.";
        private DateTime _fromDate = DateTime.Today.AddDays(-30);
        private DateTime _toDate = DateTime.Today;
        private SalesSummary? _summary;

        public RevenueViewModel(IReportService reportService)
        {
            _reportService = reportService;

            GenerateReportCommand = new AsyncRelayCommand(GenerateReportAsync);
            ResetDateRangeCommand = new RelayCommand(_ => ResetDateRange());
        }

        // ──────────────────────────────────────────────────────────────────────
        //  Inputs
        // ──────────────────────────────────────────────────────────────────────

        public DateTime FromDate
        {
            get => _fromDate;
            set => SetProperty(ref _fromDate, value);
        }

        public DateTime ToDate
        {
            get => _toDate;
            set => SetProperty(ref _toDate, value);
        }

        // ──────────────────────────────────────────────────────────────────────
        //  State
        // ──────────────────────────────────────────────────────────────────────

        public bool IsBusy
        {
            get => _isBusy;
            private set => SetProperty(ref _isBusy, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            private set => SetProperty(ref _statusMessage, value);
        }

        public bool HasData => _summary != null;

        // ──────────────────────────────────────────────────────────────────────
        //  KPI properties (computed from summary)
        // ──────────────────────────────────────────────────────────────────────

        public decimal Revenue           => _summary?.Revenue           ?? 0;
        public int     OrderCount        => _summary?.OrderCount        ?? 0;
        public int     ItemsSold         => _summary?.ItemsSold         ?? 0;
        public decimal Tax               => _summary?.Tax               ?? 0;
        public decimal Discounts         => _summary?.Discounts         ?? 0;
        public decimal AverageOrderValue => _summary?.AverageOrderValue ?? 0;

        // ──────────────────────────────────────────────────────────────────────
        //  Collections
        // ──────────────────────────────────────────────────────────────────────

        public ObservableCollection<TopMenuItem>       TopItems         { get; } = new();
        public ObservableCollection<PaymentMethodSlice> PaymentBreakdown { get; } = new();
        public ObservableCollection<DailyRevenuePoint>  DailyRevenue     { get; } = new();

        // ──────────────────────────────────────────────────────────────────────
        //  Commands
        // ──────────────────────────────────────────────────────────────────────

        public ICommand GenerateReportCommand { get; }
        public ICommand ResetDateRangeCommand { get; }

        // Called by ShellViewModel.ShowRevenue() on first navigation
        public Task LoadAsync() => GenerateReportAsync();

        // ──────────────────────────────────────────────────────────────────────
        //  Private methods
        // ──────────────────────────────────────────────────────────────────────

        private async Task GenerateReportAsync()
        {
            if (IsBusy) return;
            IsBusy = true;
            StatusMessage = "Generating report…";

            try
            {
                var summary = await _reportService.GetSummaryAsync(FromDate, ToDate);
                _summary = summary;

                // Notify all KPI properties
                OnPropertyChanged(nameof(Revenue));
                OnPropertyChanged(nameof(OrderCount));
                OnPropertyChanged(nameof(ItemsSold));
                OnPropertyChanged(nameof(Tax));
                OnPropertyChanged(nameof(Discounts));
                OnPropertyChanged(nameof(AverageOrderValue));
                OnPropertyChanged(nameof(HasData));

                TopItems.Clear();
                foreach (var item  in summary.TopItems)         TopItems.Add(item);

                PaymentBreakdown.Clear();
                foreach (var slice in summary.PaymentBreakdown) PaymentBreakdown.Add(slice);

                DailyRevenue.Clear();
                foreach (var point in summary.Daily)            DailyRevenue.Add(point);

                StatusMessage = summary.OrderCount == 0
                    ? "No paid orders found in the selected date range."
                    : $"Report: {FromDate:dd MMM yyyy} – {ToDate:dd MMM yyyy}  ({summary.OrderCount} orders)";
            }
            catch (Exception ex)
            {
                StatusMessage = "Error generating report: " + ex.Message;
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void ResetDateRange()
        {
            FromDate = DateTime.Today.AddDays(-30);
            ToDate   = DateTime.Today;
        }
    }
}
