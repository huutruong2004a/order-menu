namespace Order_Menu.Extensions.RouteExtensions
{
    public static class DishRouteExtensions
    {
        public static void DishRoute( this WebApplication app) 
        {
            app.MapControllerRoute(
                name: "dish_index",
                pattern: "{area:exists}/{controller=DishIndex}/{action=Index}/{id?}");

            app.MapControllerRoute(
                name: "dish_detail",
                pattern: "{area:exists}/{controller=DishDetail}/{action=Details}/{id?}");

            app.MapControllerRoute(
                name: "dish_detail",
                pattern: "{area:exists}/{controller=DishDetail}/{action=Details}/{slug?}");

            app.MapControllerRoute(
                name: "dish_add",
                pattern: "{area:exists}/{controller=DishAdd}/{action=Add}/{id?}");

            app.MapControllerRoute(
                name: "dish_delete",
                pattern: "{area:exists}/{controller=DishDelete}/{action=Delete}/{id?}");

            app.MapControllerRoute(
                name: "dish_update",
                pattern: "{area:exists}/{controller=DishUpdate}/{action=Update}/{id?}");


        }
    }
}
