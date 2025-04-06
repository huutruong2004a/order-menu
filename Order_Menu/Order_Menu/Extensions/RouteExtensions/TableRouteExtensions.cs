namespace Order_Menu.Extensions.RouteExtensions
{
    public static class TableRouteExtensions
    {
        public static void TableRoute(this WebApplication app)
        {
            app.MapControllerRoute(
                name: "Table_index",
                pattern: "{area:exists}/{controller=Table}/{action=Index}/{id?}");

            app.MapControllerRoute(
                name: "AddTable",
                pattern: "{area:exists}/Table/Add",
                defaults: new { controller = "AddTable", action = "Add" });

            app.MapControllerRoute(
                name: "Table_delete",
                pattern: "{area:exists}/Table/Delete/{id?}",
                defaults: new { controller = "DeleteTable", action = "Delete" });

            app.MapControllerRoute(
                name: "table_display",
                pattern: "{area:exists}/Table/Display/{id?}",
                defaults: new { controller = "DisplayTable", action = "Display" });

            app.MapControllerRoute(
                name: "table_display",
                pattern: "/Table/Display/{id?}",
                defaults: new { controller = "DisplayTable", action = "Display" });

            app.MapControllerRoute(
               name: "table_Dish_display",
               pattern: "/Table/Details/{slug?}",
               defaults: new { controller = "DishTableDetail", action = "Details" });

            app.MapControllerRoute(
                name: "home_display_custom",
                pattern: "/Table/HomeCustomer/{id?}",
                defaults: new { controller = "HomeCustomer", action = "HomeCustomer" });

            //app.MapControllerRoute(
            //    name: "category_update",
            //    pattern: "{area:exists}/Category/Update/{id?}",
            //    defaults: new { controller = "UpdateCategory", action = "Update" });
        }

    }
}
