using System.Windows.Input;
using RestaurantPOS.DAL.Models;
using RestaurantPOS.UI.Commands;
using RestaurantPOS.UI.Services;

namespace RestaurantPOS.UI.ViewModels
{
    /// <summary>
    /// Shell that hosts the sidebar navigation and the active sub-view
    /// (POS, Admin, or Revenue Reports).
    /// </summary>
    public class ShellViewModel : BaseViewModel
    {
        private readonly INavigationService _navigation;
        private readonly PosViewModel _posVm;
        private readonly AdminViewModel _adminVm;
        private readonly RevenueViewModel _revenueVm;

        private BaseViewModel? _currentView;
        private User? _user;

        public ShellViewModel(
            PosViewModel pos,
            AdminViewModel admin,
            RevenueViewModel revenue,
            INavigationService nav)
        {
            _posVm     = pos;
            _adminVm   = admin;
            _revenueVm = revenue;
            _navigation = nav;

            ShowPosCommand     = new RelayCommand(_ => ShowPos());
            ShowAdminCommand   = new RelayCommand(_ => ShowAdmin(),   _ => IsAdmin);
            ShowRevenueCommand = new RelayCommand(_ => ShowRevenue(), _ => IsAdmin);
            LogoutCommand      = new RelayCommand(_ => _navigation.Logout());
        }

        public ICommand ShowPosCommand     { get; }
        public ICommand ShowAdminCommand   { get; }
        public ICommand ShowRevenueCommand { get; }
        public ICommand LogoutCommand      { get; }

        public BaseViewModel? CurrentView
        {
            get => _currentView;
            private set => SetProperty(ref _currentView, value);
        }

        public User? CurrentUser
        {
            get => _user;
            private set
            {
                SetProperty(ref _user, value);
                OnPropertyChanged(nameof(IsAdmin));
                OnPropertyChanged(nameof(DisplayName));
            }
        }

        public bool IsAdmin    => CurrentUser?.Role == "Admin";
        public string DisplayName => CurrentUser?.Username ?? string.Empty;

        public void Initialize(User user)
        {
            CurrentUser = user;
            ShowPos();  // default landing view
        }

        public void ShowPos()
        {
            _ = _posVm.LoadAsync();
            CurrentView = _posVm;
        }

        public void ShowAdmin()
        {
            if (!IsAdmin) return;
            _ = _adminVm.LoadAsync();
            CurrentView = _adminVm;
        }

        public void ShowRevenue()
        {
            if (!IsAdmin) return;
            _ = _revenueVm.LoadAsync();
            CurrentView = _revenueVm;
        }
    }
}
