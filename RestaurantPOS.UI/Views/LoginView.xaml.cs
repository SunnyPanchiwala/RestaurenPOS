using System.Windows.Controls;
using RestaurantPOS.UI.ViewModels;

namespace RestaurantPOS.UI.Views
{
    public partial class LoginView : UserControl
    {
        public LoginView()
        {
            InitializeComponent();
        }

        // PasswordBox.Password is not bindable for security reasons; bridge it manually.
        private void PasswordBox_OnPasswordChanged(object sender, System.Windows.RoutedEventArgs e)
        {
            if (DataContext is LoginViewModel vm && sender is PasswordBox pb)
                vm.Password = pb.Password;
        }
    }
}
