using RestaurantPOS.DAL.Models;

namespace RestaurantPOS.UI.ViewModels
{
    /// <summary>
    /// View-model for the printable invoice. Wraps an Order and exposes
    /// formatting helpers used by the View.
    /// </summary>
    public class InvoiceViewModel : BaseViewModel
    {
        public Order Order { get; }
        public string RestaurantName { get; }
        public string RestaurantAddress { get; }
        public string RestaurantPhone { get; }

        public InvoiceViewModel(Order order,
                                string restaurantName = "Restaurant POS",
                                string address = "123 Main St, City",
                                string phone = "(555) 123-4567")
        {
            Order = order;
            RestaurantName = restaurantName;
            RestaurantAddress = address;
            RestaurantPhone = phone;
        }

        public string InvoiceNumber => $"INV-{Order.Id:D6}";
        public string DateLabel => Order.Date.ToString("dd MMM yyyy, hh:mm tt");
        public string PaymentMethod => Order.Payment?.Method ?? "—";
        public string Reference => Order.Payment?.Reference ?? string.Empty;
        public bool ShowReference => !string.IsNullOrWhiteSpace(Reference);
        public bool IsCash => Order.Payment?.Method == "Cash";
        public decimal Tendered => Order.Payment?.Tendered ?? 0;
        public decimal Change => Order.Payment?.ChangeAmount ?? 0;
    }
}
