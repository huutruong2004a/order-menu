
using Microsoft.EntityFrameworkCore;
using Order_Menu.Data;
using Order_Menu.Models;
using Order_Menu.Repositories.Interfaces.DishRepository;
using System.Threading.Tasks;

namespace Order_Menu.Repositories.DishRepository
{
    public class DishUpdate : IDishUpdate
    {
        private readonly ApplicationDbContext _context;

        public DishUpdate(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Dish> GetByIdAsync(int id)
        {
            return await _context.Dishes.FindAsync(id) ?? throw new Exception("Dish not found"); ;
        }

        public async Task UpdateAsync(Dish dish)
        {
            var existingDish = await _context.Dishes.FindAsync(dish.Id);
            if (existingDish != null)
            {
                existingDish.Name = dish.Name;
                existingDish.Price = dish.Price;
                existingDish.Description = dish.Description;
                existingDish.ImageUrl = dish.ImageUrl;
                existingDish.IsAvailable = dish.IsAvailable;
                existingDish.IsBestSeller = dish.IsBestSeller;
                existingDish.CategoryId = dish.CategoryId;
                existingDish.Slug = SlugHelper.GenerateSlug(dish.Name);

                await _context.SaveChangesAsync();
            }
        }

    }
}
