namespace Order_Menu.Extensions.RouteExtensions
{
    public static class CartRouteExtensions
    {
        public static void CartRoute(this WebApplication app)
        {
            /*app.MapControllerRoute(
            name: "Cart_index",
            pattern: "{area:exists}/{controller=IndexCart}/{action=Index}/{id?}");*/

            app.MapControllerRoute(
                name: "Cart_index",
                pattern: "{area:exists}/ShoppingCart/Index",
                defaults: new { controller = "IndexCart", action = "Index" });
        }
    }
}
