using System.Windows;
using System.Windows.Media;
using RestaurantPOS.UI.ViewModels;

namespace RestaurantPOS.UI.Views
{
    public partial class PaymentDialog : Window
    {
        private readonly PaymentDialogViewModel _vm;

        // Shared brushes – resolved once in the constructor
        private Brush _primaryBrush  = Brushes.Transparent;
        private Brush _mutedFg       = Brushes.Gray;
        private Brush _selectedFg    = Brushes.White;

        public PaymentDialog(PaymentDialogViewModel vm)
        {
            InitializeComponent();
            _vm = vm;
            DataContext = _vm;

            _vm.RequestClose += () =>
            {
                DialogResult = _vm.Confirmed;
                Close();
            };

            // Resolve brushes from merged resource dictionaries
            _primaryBrush = (Brush)FindResource("PrimaryBrush");
            _mutedFg      = new SolidColorBrush(Color.FromRgb(0x64, 0x74, 0x8B));
            _selectedFg   = Brushes.White;

            UpdateMethodVisuals();
        }

        // ──────────────────────────────────────────────────────────────────────
        //  Method selection
        // ──────────────────────────────────────────────────────────────────────

        private void OnCancel(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void OnMethodCash(object sender, RoutedEventArgs e)
        {
            _vm.SelectedMethod = "Cash";
            UpdateMethodVisuals();
        }

        private void OnMethodCard(object sender, RoutedEventArgs e)
        {
            _vm.SelectedMethod = "Card";
            UpdateMethodVisuals();
        }

        private void OnMethodUpi(object sender, RoutedEventArgs e)
        {
            _vm.SelectedMethod = "UPI";
            UpdateMethodVisuals();
        }

        private void UpdateMethodVisuals()
        {
            SetMethod(BtnCash, _vm.SelectedMethod == "Cash");
            SetMethod(BtnCard, _vm.SelectedMethod == "Card");
            SetMethod(BtnUpi,  _vm.SelectedMethod == "UPI");
        }

        private void SetMethod(System.Windows.Controls.Button btn, bool active)
        {
            btn.Background = active ? _primaryBrush : Brushes.Transparent;
            btn.Foreground = active ? _selectedFg   : _mutedFg;
        }

        // ──────────────────────────────────────────────────────────────────────
        //  Cash quick-amount buttons
        // ──────────────────────────────────────────────────────────────────────

        private void QuickExact(object sender, RoutedEventArgs e)  => _vm.QuickAmount(_vm.TotalDue);
        private void QuickPlus5(object sender, RoutedEventArgs e)  => _vm.QuickAmount(System.Math.Ceiling(_vm.TotalDue / 5m)  * 5m);
        private void QuickPlus10(object sender, RoutedEventArgs e) => _vm.QuickAmount(System.Math.Ceiling(_vm.TotalDue / 10m) * 10m);
        private void QuickPlus20(object sender, RoutedEventArgs e) => _vm.QuickAmount(System.Math.Ceiling(_vm.TotalDue / 20m) * 20m);
    }
}
