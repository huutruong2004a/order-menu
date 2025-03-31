using Order_Menu.Models;

namespace Order_Menu.Repositories.Interfaces.DishRepository
{
    public interface IDishGetByIdAsync
    {
        Task<Dish?> GetByIdAsync(int id);
    }
}
