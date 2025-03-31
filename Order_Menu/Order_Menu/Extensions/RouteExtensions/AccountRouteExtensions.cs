namespace Order_Menu.Extensions.RouteExtensions
{
    public static class AccountRouteExtensions
    {
        public static void AccountRoute(this WebApplication app) {
            app.MapControllerRoute(
                name: "account_index",
                pattern: "{area:exists}/{controller=Account}/{action=Index}/{id?}");

            app.MapControllerRoute(
                name: "Account_EditRole",
                pattern: "{area:exists}/Account/EditRole/{id.user?}",
                defaults: new { controller = "EditRoleAccount", action = "EditRole" });

            app.MapControllerRoute(
                name: "Account_Delete",
                pattern: "{area:exists}/Account/Delete/{id?}",
                defaults: new { controller = "DeleteAccount", action = "Delete" });

            app.MapControllerRoute(
                name: "Account_Create",
                pattern: "{area:exists}/Account/Create/{id?}",
                defaults: new { controller = "CreateAccount", action = "Create" });

        }

    }
}
