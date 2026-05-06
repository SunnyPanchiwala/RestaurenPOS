using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using QRCoder;
using RestaurantPOS.UI.Commands;
using RestaurantPOS.UI.Configuration;

namespace RestaurantPOS.UI.ViewModels
{
    /// <summary>
    /// ViewModel for the payment-collection dialog. Pure UI state — does NOT
    /// touch the DB itself; the caller persists the payment after the dialog confirms.
    /// When UPI is selected a QR code is generated from the restaurant's UPI VPA.
    /// </summary>
    public class PaymentDialogViewModel : BaseViewModel
    {
        private string _selectedMethod = "Cash";
        private decimal _tendered;
        private string _reference = string.Empty;
        private string _error = string.Empty;
        private BitmapSource? _qrCodeImage;

        public bool Confirmed { get; private set; }

        public PaymentDialogViewModel(decimal totalDue)
        {
            TotalDue = totalDue;
            _tendered = totalDue;
            ConfirmCommand = new RelayCommand(_ => Confirm(), _ => CanConfirm);
        }

        // ──────────────────────────────────────────────────────────────────────
        //  Core
        // ──────────────────────────────────────────────────────────────────────

        public ObservableCollection<string> Methods { get; } = new() { "Cash", "Card", "UPI" };
        public decimal TotalDue { get; }

        public string SelectedMethod
        {
            get => _selectedMethod;
            set
            {
                if (SetProperty(ref _selectedMethod, value))
                {
                    if (value != "Cash") Tendered = TotalDue;
                    if (value == "UPI")  GenerateUpiQrCode();

                    OnPropertyChanged(nameof(IsCash));
                    OnPropertyChanged(nameof(IsCard));
                    OnPropertyChanged(nameof(IsUpi));
                    OnPropertyChanged(nameof(NeedsReference));
                    OnPropertyChanged(nameof(ChangeAmount));
                    OnPropertyChanged(nameof(CanConfirm));
                }
            }
        }

        public bool IsCash => SelectedMethod == "Cash";
        public bool IsCard => SelectedMethod == "Card";
        public bool IsUpi  => SelectedMethod == "UPI";

        // Kept for backwards compat with existing XAML binding
        public bool NeedsReference => SelectedMethod is "Card" or "UPI";

        /// <summary>UPI VPA displayed beneath the QR code.</summary>
        public string UpiId => RestaurantConfig.UpiId;

        // ──────────────────────────────────────────────────────────────────────
        //  Cash
        // ──────────────────────────────────────────────────────────────────────

        public decimal Tendered
        {
            get => _tendered;
            set
            {
                if (SetProperty(ref _tendered, value))
                {
                    OnPropertyChanged(nameof(ChangeAmount));
                    OnPropertyChanged(nameof(CanConfirm));
                }
            }
        }

        public decimal ChangeAmount => IsCash && Tendered >= TotalDue ? Tendered - TotalDue : 0;

        // ──────────────────────────────────────────────────────────────────────
        //  Card / UPI
        // ──────────────────────────────────────────────────────────────────────

        public string Reference
        {
            get => _reference;
            set => SetProperty(ref _reference, value);
        }

        // ──────────────────────────────────────────────────────────────────────
        //  UPI QR
        // ──────────────────────────────────────────────────────────────────────

        /// <summary>Rendered QR code PNG, bound to the Image in PaymentDialog.xaml.</summary>
        public BitmapSource? QrCodeImage
        {
            get => _qrCodeImage;
            private set
            {
                SetProperty(ref _qrCodeImage, value);
                OnPropertyChanged(nameof(QrCodeFailed));
            }
        }

        /// <summary>True after a UPI QR generation attempt that produced no image.</summary>
        public bool QrCodeFailed => IsUpi && _qrCodeImage is null;

        // ──────────────────────────────────────────────────────────────────────
        //  Validation / confirm
        // ──────────────────────────────────────────────────────────────────────

        public string Error
        {
            get => _error;
            set => SetProperty(ref _error, value);
        }

        public bool CanConfirm => Tendered >= TotalDue;

        public ICommand ConfirmCommand { get; }
        public event Action? RequestClose;

        private void Confirm()
        {
            if (Tendered < TotalDue)
            {
                Error = "Tendered amount is less than the total due.";
                return;
            }
            Confirmed = true;
            RequestClose?.Invoke();
        }

        public void QuickAmount(decimal amount) => Tendered = amount;

        // ──────────────────────────────────────────────────────────────────────
        //  QR generation
        // ──────────────────────────────────────────────────────────────────────

        private void GenerateUpiQrCode()
        {
            try
            {
                // UPI deep-link format accepted by all Indian banking apps
                var upiUri =
                    $"upi://pay" +
                    $"?pa={Uri.EscapeDataString(RestaurantConfig.UpiId)}" +
                    $"&pn={Uri.EscapeDataString(RestaurantConfig.PayeeName)}" +
                    $"&am={TotalDue:F2}" +
                    $"&cu=INR" +
                    $"&tn={Uri.EscapeDataString("Order Payment")}";

                var qrGenerator = new QRCodeGenerator();
                var qrData      = qrGenerator.CreateQrCode(upiUri, QRCodeGenerator.ECCLevel.Q);
                using var png   = new PngByteQRCode(qrData);
                var pngBytes    = png.GetGraphic(pixelsPerModule: 10);

                var bmp = new BitmapImage();
                bmp.BeginInit();
                bmp.StreamSource  = new MemoryStream(pngBytes);
                bmp.CacheOption   = BitmapCacheOption.OnLoad;
                bmp.EndInit();
                bmp.Freeze();

                QrCodeImage = bmp;
            }
            catch
            {
                QrCodeImage = null;
            }
        }
    }
}
