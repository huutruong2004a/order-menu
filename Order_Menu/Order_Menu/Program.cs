using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Order_Menu.Data;
using Order_Menu.Repositories.DishRepository;
using Order_Menu.Repositories.Interfaces.DishRepository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IDishAdd, DishAdd>();
builder.Services.AddScoped<IDishUpdate, DishUpdate>();
builder.Services.AddScoped<IDishDelete, DishDelete>();
builder.Services.AddScoped<IDishGetAllAsync, DishGetAllAsync>();
builder.Services.AddScoped<IDishGetByIdAsync, DishGetByIdAsync>();


var app = builder.Build();
app.MapControllerRoute(
    name: "dish_index",
    pattern: "{controller=DishIndex}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "dish_detail",
    pattern: "{controller=DishDetail}/{action=Details}/{id?}");

app.MapControllerRoute(
    name: "dish_add",
    pattern: "{controller=DishAdd}/{action=Add}/{id?}");

app.MapControllerRoute(
    name: "dish_delete",
    pattern: "{controller=DishDelete}/{action=Delete}/{id?}");

app.MapControllerRoute(
    name: "dish_update",
    pattern: "{controller=DishUpdate}/{action=Update}/{id?}");


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment()) 
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dish}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();


app.Run();
