using Order_Menu.Models;

namespace Order_Menu.Repositories.Interfaces.TableRepository
{
    public interface IAddAsyncTable
    {
        Task AddTableAsync(TableMenu table);
    }
}
