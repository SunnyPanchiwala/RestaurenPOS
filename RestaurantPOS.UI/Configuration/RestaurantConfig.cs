namespace RestaurantPOS.UI.Configuration
{
    /// <summary>
    /// Loaded once at startup from appsettings.json via App.xaml.cs.
    /// </summary>
    public static class RestaurantConfig
    {
        public static string UpiId      { get; set; } = "restaurant@upi";
        public static string PayeeName  { get; set; } = "Restaurant POS";
    }
}
