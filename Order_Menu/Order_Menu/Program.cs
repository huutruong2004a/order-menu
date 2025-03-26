using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Order_Menu.Data;
using Order_Menu.Extensions;
using Order_Menu.Models;
using Order_Menu.Repositories.DishRepository;
using Order_Menu.Repositories.Interfaces.DishRepository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddDefaultTokenProviders()
    .AddDefaultUI()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddControllersWithViews();

builder.Services.DishServices();
builder.Services.CategoryServices();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.LogoutPath = "/Identity/Account/Logout";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
});

var app = builder.Build();

// Correct middleware order
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "Admin",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute( 
    name: "dish_index",
    pattern: "{area:exists}/{controller=DishIndex}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "dish_detail",
    pattern: "{area:exists}/{controller=DishDetail}/{action=Details}/{id?}");

app.MapControllerRoute(
    name: "dish_add",
    pattern: "{area:exists}/{controller=DishAdd}/{action=Add}/{id?}");

app.MapControllerRoute(
    name: "dish_delete",
    pattern: "{area:exists}/{controller=DishDelete}/{action=Delete}/{id?}");

app.MapControllerRoute(
    name: "dish_update",
    pattern: "{area:exists}/{controller=DishUpdate}/{action=Update}/{id?}");

app.MapControllerRoute(
    name: "category_index",
    pattern: "{area:exists}/{controller=Category}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "category_add",
    pattern: "{area:exists}/Category/Add",
    defaults: new { controller = "AddCategory", action = "Add" });

app.MapControllerRoute(
    name: "category_delete",
    pattern: "{area:exists}/Category/Delete/{id?}",
    defaults: new { controller = "DeleteCategory", action = "Delete" });

app.MapControllerRoute(
    name: "category_display",
    pattern: "{area:exists}/Category/Display/{id?}",
    defaults: new { controller = "DisplayCategory", action = "Display" });

app.MapControllerRoute(
    name: "category_update",
    pattern: "{area:exists}/Category/Update/{id?}",
    defaults: new { controller = "UpdateCategory", action = "Update" });

app.MapControllerRoute(
    name: "Account_index",
    pattern: "{area:exists}/Account/Index/{id.user?}",
    defaults: new { controller = "AccountIndex", action = "Index" });

app.MapControllerRoute(
    name: "Account_EditRole",
    pattern: "{area:exists}/Account/EditRole/{id.user?}",
    defaults: new { controller = "AccountEditRole", action = "EditRole" });

app.MapControllerRoute(
    name: "Account_Delete",
    pattern: "{area:exists}/Account/Delete/{id?}",
    defaults: new { controller = "AccountDelete", action = "Delete" });

app.MapControllerRoute(
    name: "Account_Create",
    pattern: "{area:exists}/Account/Create/{id?}",
    defaults: new { controller = "AccountCreate", action = "Create" });

/*app.MapControllerRoute(
    name: "Account_index",
    pattern: "{area:exists}/{controller=AccountIndex}/{action=Index}/{id.user?}");

app.MapControllerRoute(
    name: "Account_index",
    pattern: "{area:exists}/{controller=AccountIndex}/{action=Index}/{id.user?}");

app.MapControllerRoute(
    name: "Account_index",
    pattern: "{area:exists}/{controller=AccountIndex}/{action=Index}/{id.user?}");*/

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();
