using Microsoft.EntityFrameworkCore;
using Order_Menu.Data;
using Order_Menu.Models;
using Order_Menu.Repositories.Interfaces.ICategoryRepository;

namespace Order_Menu.Repositories.Implementations.CategoryRepository
{
    public class CategoryGetByIdAsync : ICategoryGetByIdAsync
    {
        private ApplicationDbContext _context;
        public CategoryGetByIdAsync(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<Category> GetByIdAsync(int id)
        {
            // Fetch the product along with the associated category  
            return await _context.Categories
                .Include(p => p.Dishes)
                .FirstOrDefaultAsync(p => p.Id == id) ?? throw new Exception("Không có dữ liệu");
        }
    }
}
