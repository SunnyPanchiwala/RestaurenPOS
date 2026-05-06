using System.Windows.Input;
using RestaurantPOS.DAL.Models;
using RestaurantPOS.UI.Commands;

namespace RestaurantPOS.UI.ViewModels
{
    /// <summary>
    /// Wraps a MenuItem in the active cart and tracks its quantity.
    /// </summary>
    public class CartItemViewModel : BaseViewModel
    {
        private int _quantity;

        public CartItemViewModel(MenuItem item, int quantity = 1)
        {
            MenuItem = item;
            _quantity = quantity;

            IncrementCommand = new RelayCommand(_ => Quantity++);
            DecrementCommand = new RelayCommand(_ => { if (Quantity > 1) Quantity--; });
        }

        public MenuItem MenuItem { get; }

        public string Name => MenuItem.Name;
        public decimal Price => MenuItem.Price;

        public int Quantity
        {
            get => _quantity;
            set
            {
                if (SetProperty(ref _quantity, value))
                    OnPropertyChanged(nameof(LineTotal));
            }
        }

        public decimal LineTotal => MenuItem.Price * Quantity;

        public ICommand IncrementCommand { get; }
        public ICommand DecrementCommand { get; }
    }
}
