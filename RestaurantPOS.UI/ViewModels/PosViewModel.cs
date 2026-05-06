using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using RestaurantPOS.BLL.Services;
using RestaurantPOS.DAL.Models;
using RestaurantPOS.UI.Commands;
using RestaurantPOS.UI.Views;

namespace RestaurantPOS.UI.ViewModels
{
    /// <summary>
    /// ViewModel powering the POS screen. Lists available menu items, manages the cart,
    /// collects payment via PaymentDialog, and shows the invoice on completion.
    /// </summary>
    public class PosViewModel : BaseViewModel
    {
        private readonly IMenuService _menuService;
        private readonly ICategoryService _categoryService;
        private readonly IOrderService _orderService;
        private readonly IPaymentService _paymentService;

        private string _statusMessage = string.Empty;
        private Category? _selectedCategory;

        public PosViewModel(
            IMenuService menuService,
            ICategoryService categoryService,
            IOrderService orderService,
            IPaymentService paymentService)
        {
            _menuService    = menuService;
            _categoryService = categoryService;
            _orderService   = orderService;
            _paymentService = paymentService;

            AddToCartCommand      = new RelayCommand(p => AddToCart(p as MenuItem));
            RemoveFromCartCommand = new RelayCommand(p => RemoveFromCart(p as CartItemViewModel));
            ClearCartCommand      = new RelayCommand(_ => ClearCart(), _ => Cart.Count > 0);
            PlaceOrderCommand     = new AsyncRelayCommand(_ => PlaceOrderAsync(), _ => Cart.Count > 0);
            FilterByCategoryCommand = new RelayCommand(p => SelectedCategory = p as Category);

            Cart.CollectionChanged += (_, __) =>
            {
                OnPropertyChanged(nameof(TotalAmount));
                OnPropertyChanged(nameof(ItemCount));
                CommandManager.InvalidateRequerySuggested();
            };
        }

        public ObservableCollection<MenuItem>         MenuItems       { get; } = new();
        public ObservableCollection<MenuItem>         FilteredMenuItems { get; } = new();
        public ObservableCollection<Category>         Categories      { get; } = new();
        public ObservableCollection<CartItemViewModel> Cart           { get; } = new();

        public Category? SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                if (SetProperty(ref _selectedCategory, value))
                    ApplyCategoryFilter();
            }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public decimal TotalAmount => Cart.Sum(c => c.LineTotal);
        public int ItemCount       => Cart.Sum(c => c.Quantity);

        public ICommand AddToCartCommand        { get; }
        public ICommand RemoveFromCartCommand   { get; }
        public ICommand ClearCartCommand        { get; }
        public ICommand PlaceOrderCommand       { get; }
        public ICommand FilterByCategoryCommand { get; }

        // ──────────────────────────────────────────────────────────────────────
        //  Load
        // ──────────────────────────────────────────────────────────────────────

        public async Task LoadAsync()
        {
            try
            {
                StatusMessage = "Loading menu...";
                var cats = await _categoryService.GetAllAsync();
                Categories.Clear();
                Categories.Add(new Category { Id = 0, Name = "All" });
                foreach (var c in cats) Categories.Add(c);

                var items = await _menuService.GetAvailableAsync();
                MenuItems.Clear();
                foreach (var i in items) MenuItems.Add(i);

                SelectedCategory = Categories.First();
                ApplyCategoryFilter();
                StatusMessage = string.Empty;
            }
            catch (Exception ex)
            {
                StatusMessage = "Error loading menu: " + ex.Message;
            }
        }

        // ──────────────────────────────────────────────────────────────────────
        //  Cart
        // ──────────────────────────────────────────────────────────────────────

        private void ApplyCategoryFilter()
        {
            FilteredMenuItems.Clear();
            var query = MenuItems.AsEnumerable();
            if (SelectedCategory != null && SelectedCategory.Id != 0)
                query = query.Where(m => m.CategoryId == SelectedCategory.Id);
            foreach (var m in query) FilteredMenuItems.Add(m);
        }

        private void AddToCart(MenuItem? item)
        {
            if (item == null) return;
            var existing = Cart.FirstOrDefault(c => c.MenuItem.Id == item.Id);
            if (existing != null)
            {
                existing.Quantity++;
                OnPropertyChanged(nameof(TotalAmount));
                OnPropertyChanged(nameof(ItemCount));
                return;
            }
            var vm = new CartItemViewModel(item);
            vm.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName is nameof(CartItemViewModel.LineTotal) or nameof(CartItemViewModel.Quantity))
                {
                    OnPropertyChanged(nameof(TotalAmount));
                    OnPropertyChanged(nameof(ItemCount));
                }
            };
            Cart.Add(vm);
        }

        private void RemoveFromCart(CartItemViewModel? vm)
        {
            if (vm == null) return;
            Cart.Remove(vm);
        }

        private void ClearCart() => Cart.Clear();

        // ──────────────────────────────────────────────────────────────────────
        //  Place Order → Payment → Invoice
        // ──────────────────────────────────────────────────────────────────────

        private async Task PlaceOrderAsync()
        {
            if (Cart.Count == 0) return;

            try
            {
                var subTotal = Cart.Sum(c => c.LineTotal);
                var orderItems = Cart.Select(c => new OrderItem
                {
                    MenuItemId = c.MenuItem.Id,
                    Quantity   = c.Quantity,
                    Price      = c.MenuItem.Price
                }).ToList();

                // Persist order (status = Pending)
                var order = await _orderService.PlaceOrderAsync(orderItems, subTotal);

                // ── Collect payment ──────────────────────────────────────────
                var payVm = new PaymentDialogViewModel(order.TotalAmount);
                var payDialog = new PaymentDialog(payVm)
                {
                    Owner = Application.Current.MainWindow
                };

                if (payDialog.ShowDialog() != true)
                {
                    // Operator cancelled – order stays Pending, cart cleared
                    ClearCart();
                    StatusMessage = $"Order #{order.Id} saved – payment pending.";
                    return;
                }

                // ── Record payment (marks order Paid) ────────────────────────
                await _paymentService.RecordPaymentAsync(
                    order.Id,
                    payVm.SelectedMethod,
                    payVm.Tendered,
                    string.IsNullOrWhiteSpace(payVm.Reference) ? null : payVm.Reference.Trim());

                // ── Show invoice ─────────────────────────────────────────────
                // Reload so OrderItems → MenuItem navigation props are populated
                var fullOrder = await _orderService.GetByIdAsync(order.Id);
                if (fullOrder != null)
                {
                    var invoiceVm  = new InvoiceViewModel(fullOrder);
                    var invoiceWin = new InvoiceWindow(invoiceVm)
                    {
                        Owner = Application.Current.MainWindow
                    };
                    invoiceWin.ShowDialog();
                }

                ClearCart();
                StatusMessage = $"Order #{order.Id} completed – {payVm.SelectedMethod}.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to process order: " + ex.Message,
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
