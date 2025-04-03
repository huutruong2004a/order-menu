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
                pattern: "{area:exists}/DishCart/Index",
                defaults: new { controller = "DishCart", action = "Index" });

            app.MapControllerRoute(
                name: "Cart_Add",
                pattern: "DishCart/AddToCart",
                defaults: new { controller = "DishCart", action = "AddToCart" });

            app.MapControllerRoute(
                name: "Cart_Checkout",
                pattern: "DishCart/Checkout",
                defaults: new { controller = "DishCart", action = "Checkout" });          
        }
    }
}
