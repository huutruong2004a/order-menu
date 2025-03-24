using Microsoft.EntityFrameworkCore;
using Order_Menu.Data;
using Order_Menu.Repositories.Interfaces.ICategoryRepository;

namespace Order_Menu.Repositories.Implementations.CategoryRepository
{
    public class CategoryDeleteAsync : ICategoryDeleteAsync
    {
        private readonly ApplicationDbContext _context;
        public CategoryDeleteAsync(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task DeleteAsync(int id)
        {
            var product = await _context.Categories.FindAsync(id);
            if (product == null)
                throw new KeyNotFoundException($"Category with ID {id} not found.");

            _context.Categories.Remove(product);
            await _context.SaveChangesAsync();
        }
    }
}
