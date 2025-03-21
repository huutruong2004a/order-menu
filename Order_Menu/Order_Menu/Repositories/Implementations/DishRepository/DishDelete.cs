using Order_Menu.Data;
using Order_Menu.Repositories.Interfaces.DishRepository;
using System.Threading.Tasks;

namespace Order_Menu.Repositories.DishRepository
{
    public class DishDelete : IDishDelete
    {
        private readonly ApplicationDbContext _context;

        public DishDelete(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task DeleteAsync(int id)
        {
            var dish = await _context.Dishes.FindAsync(id);
            if (dish != null)
            {
                _context.Dishes.Remove(dish);
                await _context.SaveChangesAsync();
            }
        }
    }
}
