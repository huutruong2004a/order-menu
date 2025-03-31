using Order_Menu.Models;

namespace Order_Menu.Repositories.Interfaces.ICategoryRepository
{
    public interface ICategoryAddAsync
    {
        Task AddAsync(Category category);

    }
}
