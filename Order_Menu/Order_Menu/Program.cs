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
    options.LogoutPath = "/Identity/Account/AccessDenied"; 
});

var app = builder.Build();

// 🔹 Thứ tự middleware được sửa lại đúng chuẩn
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
        pattern: "{area:exists}/{controller=Products}/{action=Index}/{id?}");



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
        name: "category_Delete",
        pattern: "{area:exists}/Category/Delete/{id?}",
        defaults: new { controller = "DeleteCategory", action = "Delete" });

app.MapControllerRoute(
        name: "category_Display",
        pattern: "{area:exists}/Category/Display/{id?}",  
        defaults: new { controller = "DisplayCategory", action = "Display" });

app.MapControllerRoute(
        name: "category_Update",
        pattern: "{area:exists}/Category/Update/{id?}",
        defaults: new { controller = "UpdateCategory", action = "Update" });

app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();


// 🔹 Không cần gọi lại UseRouting() ở đây vì đã gọi ở trên
app.Run();
