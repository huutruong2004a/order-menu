using Order_Menu.Models;

namespace Order_Menu.Repositories.Interfaces.ICategoryRepository
{
    public interface ICategoryGetByIdAsync
    {
        Task<Category> GetByIdAsync(int id);

    }
}
