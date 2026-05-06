using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using RestaurantPOS.BLL.Services;
using RestaurantPOS.DAL.Models;
using RestaurantPOS.UI.Commands;

namespace RestaurantPOS.UI.ViewModels
{
    /// <summary>
    /// ViewModel for the Admin panel. Manages categories and menu items.
    /// </summary>
    public class AdminViewModel : BaseViewModel
    {
        private readonly IMenuService _menuService;
        private readonly ICategoryService _categoryService;

        // Form-bound fields for adding new items
        private string _newCategoryName = string.Empty;
        private string _newMenuItemName = string.Empty;
        private decimal _newMenuItemPrice;
        private Category? _newMenuItemCategory;
        private MenuItem? _selectedMenuItem;
        private string _statusMessage = string.Empty;

        public AdminViewModel(IMenuService menuService, ICategoryService categoryService)
        {
            _menuService = menuService;
            _categoryService = categoryService;

            AddCategoryCommand     = new AsyncRelayCommand(AddCategoryAsync);
            DeleteCategoryCommand  = new AsyncRelayCommand(p => DeleteCategoryAsync(p as Category));
            AddMenuItemCommand     = new AsyncRelayCommand(AddMenuItemAsync);
            UpdateMenuItemCommand  = new AsyncRelayCommand(p => UpdateMenuItemAsync(p as MenuItem));
            DeleteMenuItemCommand  = new AsyncRelayCommand(p => DeleteMenuItemAsync(p as MenuItem));
            ToggleAvailabilityCommand = new AsyncRelayCommand(p => ToggleAvailabilityAsync(p as MenuItem));
        }

        public ObservableCollection<Category> Categories { get; } = new();
        public ObservableCollection<MenuItem> MenuItems { get; } = new();

        public string NewCategoryName
        {
            get => _newCategoryName;
            set => SetProperty(ref _newCategoryName, value);
        }

        public string NewMenuItemName
        {
            get => _newMenuItemName;
            set => SetProperty(ref _newMenuItemName, value);
        }

        public decimal NewMenuItemPrice
        {
            get => _newMenuItemPrice;
            set => SetProperty(ref _newMenuItemPrice, value);
        }

        public Category? NewMenuItemCategory
        {
            get => _newMenuItemCategory;
            set => SetProperty(ref _newMenuItemCategory, value);
        }

        public MenuItem? SelectedMenuItem
        {
            get => _selectedMenuItem;
            set => SetProperty(ref _selectedMenuItem, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public ICommand AddCategoryCommand { get; }
        public ICommand DeleteCategoryCommand { get; }
        public ICommand AddMenuItemCommand { get; }
        public ICommand UpdateMenuItemCommand { get; }
        public ICommand DeleteMenuItemCommand { get; }
        public ICommand ToggleAvailabilityCommand { get; }

        public async Task LoadAsync()
        {
            try
            {
                StatusMessage = "Loading...";
                var cats = await _categoryService.GetAllAsync();
                Categories.Clear();
                foreach (var c in cats) Categories.Add(c);

                var items = await _menuService.GetAllAsync();
                MenuItems.Clear();
                foreach (var i in items) MenuItems.Add(i);

                if (NewMenuItemCategory == null)
                    NewMenuItemCategory = Categories.FirstOrDefault();

                StatusMessage = string.Empty;
            }
            catch (System.Exception ex)
            {
                StatusMessage = "Error: " + ex.Message;
            }
        }

        private async Task AddCategoryAsync()
        {
            if (string.IsNullOrWhiteSpace(NewCategoryName))
            {
                StatusMessage = "Category name required.";
                return;
            }
            try
            {
                var c = await _categoryService.AddAsync(NewCategoryName);
                Categories.Add(c);
                NewCategoryName = string.Empty;
                StatusMessage = "Category added.";
            }
            catch (System.Exception ex)
            {
                StatusMessage = "Error: " + ex.Message;
            }
        }

        private async Task DeleteCategoryAsync(Category? c)
        {
            if (c == null) return;
            if (MessageBox.Show($"Delete category '{c.Name}'?", "Confirm",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
            try
            {
                await _categoryService.DeleteAsync(c.Id);
                Categories.Remove(c);
                StatusMessage = "Category deleted.";
            }
            catch (System.Exception ex)
            {
                StatusMessage = "Error: " + ex.Message;
            }
        }

        private async Task AddMenuItemAsync()
        {
            if (string.IsNullOrWhiteSpace(NewMenuItemName) || NewMenuItemCategory == null)
            {
                StatusMessage = "Item name and category required.";
                return;
            }
            if (NewMenuItemPrice <= 0)
            {
                StatusMessage = "Price must be greater than zero.";
                return;
            }
            try
            {
                var item = new MenuItem
                {
                    Name = NewMenuItemName.Trim(),
                    Price = NewMenuItemPrice,
                    CategoryId = NewMenuItemCategory.Id,
                    IsAvailable = true
                };
                var saved = await _menuService.AddAsync(item);
                MenuItems.Add(saved);

                NewMenuItemName = string.Empty;
                NewMenuItemPrice = 0;
                StatusMessage = "Menu item added.";
            }
            catch (System.Exception ex)
            {
                StatusMessage = "Error: " + ex.Message;
            }
        }

        private async Task UpdateMenuItemAsync(MenuItem? item)
        {
            if (item == null) return;
            try
            {
                await _menuService.UpdateAsync(item);
                StatusMessage = "Menu item updated.";
            }
            catch (System.Exception ex)
            {
                StatusMessage = "Error: " + ex.Message;
            }
        }

        private async Task DeleteMenuItemAsync(MenuItem? item)
        {
            if (item == null) return;
            if (MessageBox.Show($"Delete menu item '{item.Name}'?", "Confirm",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
            try
            {
                await _menuService.DeleteAsync(item.Id);
                MenuItems.Remove(item);
                StatusMessage = "Menu item deleted.";
            }
            catch (System.Exception ex)
            {
                StatusMessage = "Error: " + ex.Message;
            }
        }

        private async Task ToggleAvailabilityAsync(MenuItem? item)
        {
            if (item == null) return;
            try
            {
                await _menuService.ToggleAvailabilityAsync(item.Id);
                item.IsAvailable = !item.IsAvailable;

                // Refresh the row in the grid
                int idx = MenuItems.IndexOf(item);
                if (idx >= 0)
                {
                    MenuItems.RemoveAt(idx);
                    MenuItems.Insert(idx, item);
                }
                StatusMessage = $"'{item.Name}' is now {(item.IsAvailable ? "Available" : "Unavailable")}.";
            }
            catch (System.Exception ex)
            {
                StatusMessage = "Error: " + ex.Message;
            }
        }
    }
}
