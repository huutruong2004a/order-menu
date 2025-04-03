using Microsoft.EntityFrameworkCore;
using Order_Menu.Data;
using Order_Menu.Models;
using Order_Menu.Repositories.Interfaces.IDishrepository;

namespace Order_Menu.Repositories.DishRepository
{
    public class DishGetBySlugAsync : IDishGetBySlugAsync
    {
        private readonly ApplicationDbContext _context;

        public DishGetBySlugAsync(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Dish?> GetBySlugAsync(string slug)
        {
            return await _context.Dishes
                .Include(d => d.Category)
                .Include(d => d.Images)
                .FirstOrDefaultAsync(d => d.Slug == slug);
        }
    }
}
 