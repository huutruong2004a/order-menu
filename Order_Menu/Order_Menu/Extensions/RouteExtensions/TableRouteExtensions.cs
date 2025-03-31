namespace Order_Menu.Extensions.RouteExtensions
{
    public static class TableRouteExtensions
    {
        public static void TableRoute(this WebApplication app)
        {
            app.MapControllerRoute(
                name: "Table_index",
                pattern: "{area:exists}/{controller=Table}/{action=Index}/{id?}");

            //app.MapControllerRoute(
            //    name: "category_add",
            //    pattern: "{area:exists}/Category/Add",
            //    defaults: new { controller = "AddCategory", action = "Add" });

            //app.MapControllerRoute(
            //    name: "category_delete",
            //    pattern: "{area:exists}/Category/Delete/{id?}",
            //    defaults: new { controller = "DeleteCategory", action = "Delete" });

            //app.MapControllerRoute(
            //    name: "category_display",
            //    pattern: "{area:exists}/Category/Display/{id?}",
            //    defaults: new { controller = "DisplayCategory", action = "Display" });

            //app.MapControllerRoute(
            //    name: "category_update",
            //    pattern: "{area:exists}/Category/Update/{id?}",
            //    defaults: new { controller = "UpdateCategory", action = "Update" });
        }

    }
}
