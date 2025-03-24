using Order_Menu.Models;

namespace Order_Menu.Repositories.Interfaces.ICategoryRepository
{
    public interface ICategoryUpdateAsync
    {
        Task UpdateAsync(Category category);

    }
}
