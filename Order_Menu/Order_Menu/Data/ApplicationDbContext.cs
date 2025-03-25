using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Order_Menu.Models;

namespace Order_Menu.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
    public DbSet<Dish> Dishes { get; set; } 
    public DbSet<Category> Categories { get; set; }
    public DbSet<DishImage> DishImages { get; set; }

}
