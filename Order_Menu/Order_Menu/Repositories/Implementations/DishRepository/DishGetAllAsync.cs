using Microsoft.EntityFrameworkCore;
using Order_Menu.Data;
using Order_Menu.Models;
using Order_Menu.Repositories.Interfaces.DishRepository;

namespace Order_Menu.Repositories.DishRepository
{
    public class DishGetAllAsync : IDishGetAllAsync
    {
        private readonly ApplicationDbContext _context;

        public DishGetAllAsync(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Dish>> GetAllAsync()
        {
            return await _context.Dishes.Include(d => d.Category).ToListAsync();
        }
    }
}
