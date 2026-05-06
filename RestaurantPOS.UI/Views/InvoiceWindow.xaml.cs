using System.Printing;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using RestaurantPOS.UI.ViewModels;

namespace RestaurantPOS.UI.Views
{
    public partial class InvoiceWindow : Window
    {
        public InvoiceWindow(InvoiceViewModel vm)
        {
            InitializeComponent();
            DataContext = vm;
        }

        private void OnClose(object sender, RoutedEventArgs e) => Close();

        private void OnPrint(object sender, RoutedEventArgs e)
        {
            var dlg = new PrintDialog();
            if (dlg.ShowDialog() != true) return;

            // Force layout to the printable area width
            var capability = dlg.PrintQueue.GetPrintCapabilities(dlg.PrintTicket);
            var printArea = capability.PageImageableArea;
            double availableWidth = printArea?.ExtentWidth ?? dlg.PrintableAreaWidth;
            double availableHeight = printArea?.ExtentHeight ?? dlg.PrintableAreaHeight;
            double offsetX = printArea?.OriginWidth ?? 0;
            double offsetY = printArea?.OriginHeight ?? 0;

            // Snapshot the visual we want to print
            var visual = PrintRoot;
            var originalSize = new Size(visual.ActualWidth, visual.ActualHeight);

            // Wrap into a fixed page so the printer respects sizes
            var page = new FixedPage
            {
                Width = dlg.PrintableAreaWidth,
                Height = dlg.PrintableAreaHeight
            };

            // Re-host the visual in a print-only ContentControl by visual-cloning via XAML
            // For simplicity, just print the existing visual in-place (it remains parented to the
            // window during printing, which is acceptable here).
            var transform = visual.LayoutTransform;
            var scale = System.Math.Min(availableWidth / originalSize.Width, 1.0);
            visual.LayoutTransform = new ScaleTransform(scale, scale);
            visual.Measure(new Size(availableWidth, double.PositiveInfinity));
            visual.Arrange(new Rect(new Point(offsetX, offsetY),
                                    new Size(availableWidth, availableHeight)));

            try
            {
                dlg.PrintVisual(visual, "Invoice " + (DataContext as InvoiceViewModel)?.InvoiceNumber);
            }
            finally
            {
                // Restore original layout
                visual.LayoutTransform = transform;
                visual.UpdateLayout();
            }
        }
    }
}
