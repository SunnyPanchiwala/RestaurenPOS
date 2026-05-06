using System.Threading.Tasks;
using System.Windows.Input;
using RestaurantPOS.BLL.Services;
using RestaurantPOS.UI.Commands;
using RestaurantPOS.UI.Services;

namespace RestaurantPOS.UI.ViewModels
{
    /// <summary>
    /// ViewModel for the Login screen. Validates credentials and routes to the shell.
    /// </summary>
    public class LoginViewModel : BaseViewModel
    {
        private readonly IAuthService _auth;
        private readonly INavigationService _navigation;

        private string _username = string.Empty;
        private string _password = string.Empty;
        private string _errorMessage = string.Empty;
        private bool _isBusy;

        public LoginViewModel(IAuthService auth, INavigationService navigation)
        {
            _auth = auth;
            _navigation = navigation;

            LoginCommand = new AsyncRelayCommand(LoginAsync, () => !IsBusy);
        }

        public string Username
        {
            get => _username;
            set { SetProperty(ref _username, value); ErrorMessage = string.Empty; }
        }

        public string Password
        {
            get => _password;
            set { SetProperty(ref _password, value); ErrorMessage = string.Empty; }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public bool IsBusy
        {
            get => _isBusy;
            set => SetProperty(ref _isBusy, value);
        }

        public ICommand LoginCommand { get; }

        private async Task LoginAsync()
        {
            ErrorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "Please enter username and password.";
                return;
            }

            IsBusy = true;
            try
            {
                var user = await _auth.LoginAsync(Username.Trim(), Password);
                if (user == null)
                {
                    ErrorMessage = "Invalid username or password.";
                    return;
                }

                // Successful login -> shell
                Password = string.Empty;
                _navigation.NavigateToShell(user);
            }
            catch (System.Exception ex)
            {
                ErrorMessage = "Login failed: " + ex.Message;
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
