using System.Threading.Tasks;
using Order_Menu.Models;

namespace Order_Menu.Repositories.Interfaces.DishRepository
{
    public interface IDishDelete
    {
        Task DeleteAsync(int id);

    }
}
