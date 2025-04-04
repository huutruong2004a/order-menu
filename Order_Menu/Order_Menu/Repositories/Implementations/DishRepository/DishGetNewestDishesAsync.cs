using Microsoft.EntityFrameworkCore;
using Order_Menu.Data;
using Order_Menu.Data.Migrations;
using Order_Menu.Models;
using Order_Menu.Repositories.Interfaces.DishRepository;
using Order_Menu.Repositories.Interfaces.IDishrepository;

namespace Order_Menu.Repositories.Implementations.DishRepository
{
    public class DishGetNewestDishesAsync : IDishGetNewestDishesAsync
    {
        private readonly ApplicationDbContext _context;
        
        public DishGetNewestDishesAsync(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Dish>> GetNewestDishesAsync(int count)
        {
            // If you have a CreatedDate property
            //return await _context.Dishes
            //    .OrderByDescending(d => d.CreatedDate)
            //    .Take(count)
            //    .ToListAsync();

            //OR if you're using Id to determine newest
             return await _context.Dishes
                 .OrderByDescending(d => d.Id)
                 .Take(count)
                 .ToListAsync();
        }
    }
}
