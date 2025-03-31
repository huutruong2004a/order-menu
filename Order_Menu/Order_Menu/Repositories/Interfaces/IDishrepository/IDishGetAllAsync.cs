using Order_Menu.Models;

namespace Order_Menu.Repositories.Interfaces.DishRepository
{
    public interface IDishGetAllAsync
    {
        Task<IEnumerable<Dish>> GetAllAsync();
    }
}
