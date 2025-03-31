using Order_Menu.Data;
using Order_Menu.Models;
using Order_Menu.Repositories.Interfaces.ICategoryRepository;

namespace Order_Menu.Repositories.Implementations.CategoryRepository
{
    public class CategoryUpdateAsync : ICategoryUpdateAsync
    {
        private readonly ApplicationDbContext _context;
        public CategoryUpdateAsync(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task UpdateAsync(Category category)
        {
            if (category == null)
                throw new ArgumentNullException(nameof(category));

            _context.Categories.Update(category);
            await _context.SaveChangesAsync();
        }
    }
}
