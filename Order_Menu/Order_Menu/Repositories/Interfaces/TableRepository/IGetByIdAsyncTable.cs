using Order_Menu.Models;

namespace Order_Menu.Repositories.Interfaces.TableRepository
{
    public interface IGetByIdAsyncTable
    {
        Task<TableMenu> GetByIdAsync(int id);
    }
}
