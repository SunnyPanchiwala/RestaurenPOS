using Microsoft.Extensions.DependencyInjection;
using RestaurantPOS.DAL.Models;
using RestaurantPOS.UI.ViewModels;

namespace RestaurantPOS.UI.Services
{
    /// <summary>
    /// Resolves ViewModels from the DI container and exposes the active one
    /// for the shell to display via DataTemplates.
    /// </summary>
    public class NavigationService : INavigationService
    {
        private readonly IServiceProvider _provider;
        private BaseViewModel? _current;

        public NavigationService(IServiceProvider provider) => _provider = provider;

        public BaseViewModel? CurrentViewModel
        {
            get => _current;
            private set
            {
                _current = value;
                CurrentViewModelChanged?.Invoke();
            }
        }

        public event Action? CurrentViewModelChanged;

        public User? CurrentUser { get; private set; }

        public void NavigateToLogin()
        {
            CurrentUser = null;
            CurrentViewModel = _provider.GetRequiredService<LoginViewModel>();
        }

        public void NavigateToShell(User user)
        {
            CurrentUser = user;
            var shell = _provider.GetRequiredService<ShellViewModel>();
            shell.Initialize(user);
            CurrentViewModel = shell;
        }

        public void NavigateToPos()
        {
            if (CurrentViewModel is ShellViewModel shell)
                shell.ShowPos();
        }

        public void NavigateToAdmin()
        {
            if (CurrentViewModel is ShellViewModel shell)
                shell.ShowAdmin();
        }

        public void NavigateToRevenue()
        {
            if (CurrentViewModel is ShellViewModel shell)
                shell.ShowRevenue();
        }

        public void Logout() => NavigateToLogin();
    }
}
