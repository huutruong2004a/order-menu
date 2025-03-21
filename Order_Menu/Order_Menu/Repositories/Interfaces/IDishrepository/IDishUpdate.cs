using Order_Menu.Models;
using System.Threading.Tasks;

namespace Order_Menu.Repositories.Interfaces.DishRepository
{
    public interface IDishUpdate
    {
        Task UpdateAsync(Dish dish);
    }
}
