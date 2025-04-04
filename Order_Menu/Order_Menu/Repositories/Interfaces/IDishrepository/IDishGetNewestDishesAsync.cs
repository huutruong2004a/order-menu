using Order_Menu.Models;

namespace Order_Menu.Repositories.Interfaces.IDishrepository
{
    public interface IDishGetNewestDishesAsync
    {
        Task<IEnumerable<Dish>> GetNewestDishesAsync(int count);
    }
}
