using Order_Menu.Models;

namespace Order_Menu.Repositories.Interfaces.DishRepository
{
    public interface IDishAdd
    {
        Task AddAsync(Dish dish);
    }
}
