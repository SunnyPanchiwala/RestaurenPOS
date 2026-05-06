using System.ComponentModel;
using System.Windows;
using RestaurantPOS.UI.Services;

namespace RestaurantPOS.UI
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // Bridge NavigationService events into INotifyPropertyChanged surface
            if (DataContext is INavigationService nav)
            {
                nav.CurrentViewModelChanged += () =>
                {
                    Dispatcher.Invoke(() =>
                    {
                        DataContext = null;
                        DataContext = nav;
                    });
                };
            }
        }
    }
}
