namespace Order_Menu.Extensions.RouteExtensions
{
    public static class OrderRouteExtension
    {
        public static void OrderRoute(this WebApplication app)
        {
            app.MapControllerRoute(
                name: "All_Order",
                pattern: "DishCart/AllOrders",
                defaults: new { controller = "DishCart", action = "AllOrders" });
        }
    }
}
