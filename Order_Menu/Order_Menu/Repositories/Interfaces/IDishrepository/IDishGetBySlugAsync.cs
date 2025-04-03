using Order_Menu.Models;

namespace Order_Menu.Repositories.Interfaces.IDishrepository
{
    public interface IDishGetBySlugAsync
    {
        Task<Dish?> GetBySlugAsync(string slug);
    }
}
