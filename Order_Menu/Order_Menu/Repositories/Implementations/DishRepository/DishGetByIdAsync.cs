using Microsoft.EntityFrameworkCore;
using Order_Menu.Data;
using Order_Menu.Models;
using Order_Menu.Repositories.Interfaces.DishRepository;

namespace Order_Menu.Repositories.DishRepository
{
    public class DishGetByIdAsync : IDishGetByIdAsync
    {
        private readonly ApplicationDbContext _context;

        public DishGetByIdAsync(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Dish?> GetByIdAsync(int id)
        {
            return await _context.Dishes
                .Include(d => d.Category)
                .Include(d => d.Images)
                .FirstOrDefaultAsync(d => d.Id == id);
        }
    }
}
