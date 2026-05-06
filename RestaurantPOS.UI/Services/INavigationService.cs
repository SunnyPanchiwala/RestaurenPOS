using RestaurantPOS.DAL.Models;
using RestaurantPOS.UI.ViewModels;

namespace RestaurantPOS.UI.Services
{
    public interface INavigationService
    {
        BaseViewModel? CurrentViewModel { get; }
        event Action? CurrentViewModelChanged;

        void NavigateToLogin();
        void NavigateToShell(User user);
        void NavigateToPos();
        void NavigateToAdmin();
        void NavigateToRevenue();
        void Logout();

        User? CurrentUser { get; }
    }
}
