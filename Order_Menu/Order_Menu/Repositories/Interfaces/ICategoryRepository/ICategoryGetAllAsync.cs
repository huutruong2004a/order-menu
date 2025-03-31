using Order_Menu.Models;

namespace Order_Menu.Repositories.Interfaces.ICategoryRepository
{
    public interface ICategoryGetAllAsync
    {
        Task<IEnumerable<Category>> GetAllAsync();
    }
}
