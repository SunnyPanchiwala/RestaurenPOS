using System;
using System.IO;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RestaurantPOS.BLL.Services;
using RestaurantPOS.DAL.Data;
using RestaurantPOS.UI.Configuration;
using RestaurantPOS.UI.Services;
using RestaurantPOS.UI.ViewModels;

namespace RestaurantPOS.UI
{
    /// <summary>
    /// Application entry point. Configures DI, EF Core, services, and ViewModels.
    /// </summary>
    public partial class App : Application
    {
        public IServiceProvider Services { get; private set; } = null!;

        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                var config = new ConfigurationBuilder()
                    .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                    .AddJsonFile("appsettings.json", optional: false)
                    .Build();

                // Populate static config from appsettings (UPI, etc.)
                RestaurantConfig.UpiId     = config["UpiSettings:UpiId"]     ?? "restaurant@upi";
                RestaurantConfig.PayeeName = config["UpiSettings:PayeeName"] ?? "Restaurant POS";

                var services = new ServiceCollection();

                services.AddDbContext<AppDbContext>(opt =>
                    opt.UseSqlServer(config.GetConnectionString("DefaultConnection")),
                    ServiceLifetime.Transient);

                // Services
                services.AddTransient<IAuthService, AuthService>();
                services.AddTransient<ICategoryService, CategoryService>();
                services.AddTransient<IMenuService, MenuService>();
                services.AddTransient<IOrderService, OrderService>();
                services.AddTransient<IPaymentService, PaymentService>();
                services.AddTransient<IReportService, ReportService>();

                // Navigation
                services.AddSingleton<INavigationService, NavigationService>();

                // ViewModels
                services.AddTransient<LoginViewModel>();
                services.AddTransient<ShellViewModel>();
                services.AddTransient<PosViewModel>();
                services.AddTransient<AdminViewModel>();
                services.AddTransient<RevenueViewModel>();

                Services = services.BuildServiceProvider();

                // Ensure database exists & seed data
                using (var scope = Services.CreateScope())
                {
                    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                    await db.Database.EnsureCreatedAsync();

                    // Apply additive schema changes for users upgrading from Phase 1.
                    await SchemaUpgrader.UpgradeAsync(db);

                    var auth = scope.ServiceProvider.GetRequiredService<IAuthService>();
                    await auth.SeedAdminAsync();

                    var cats = scope.ServiceProvider.GetRequiredService<ICategoryService>();
                    await cats.SeedAsync();

                    var menu = scope.ServiceProvider.GetRequiredService<IMenuService>();
                    await menu.SeedAsync();
                }

                // Show shell window with login
                var nav = Services.GetRequiredService<INavigationService>();
                nav.NavigateToLogin();

                var window = new MainWindow
                {
                    DataContext = nav
                };
                window.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Startup error:\n" + ex,
                    "Restaurant POS", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown();
            }
        }
    }
}
