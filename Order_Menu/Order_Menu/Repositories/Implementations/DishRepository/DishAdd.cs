using Order_Menu.Data;
using Order_Menu.Models;
using Order_Menu.Repositories.Interfaces.DishRepository;

namespace Order_Menu.Repositories.DishRepository
{
    public class DishAdd : IDishAdd
    {
        private readonly ApplicationDbContext _context;

        public DishAdd(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Dish dish)
        {
            _context.Dishes.Add(dish);
            await _context.SaveChangesAsync();
        }
    }
}
