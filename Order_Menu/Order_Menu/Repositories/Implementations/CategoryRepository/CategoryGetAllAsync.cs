using Microsoft.EntityFrameworkCore;
using Order_Menu.Data;
using Order_Menu.Models;
using Order_Menu.Repositories.Interfaces.ICategoryRepository;

namespace Order_Menu.Repositories.Implementations.CategoryRepository
{
    public class CategoryGetAllAsync : ICategoryGetAllAsync
    {
        private ApplicationDbContext _context;
        public CategoryGetAllAsync(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            return await _context.Categories
                                .Include(p => p.Dishes) 
                                .ToListAsync();
        }
    }
}
