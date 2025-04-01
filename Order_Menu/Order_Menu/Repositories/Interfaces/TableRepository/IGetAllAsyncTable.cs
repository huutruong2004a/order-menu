using Order_Menu.Models;

namespace Order_Menu.Repositories.Interfaces.TableRepository
{
    public interface IGetAllAsyncTable
    {
        Task<IEnumerable<TableMenu>> GetAllAsync();
    }
}
