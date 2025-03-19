using Order_Menu.Models;
using Order_Menu.Repositories.Interfaces.ICategoryRepository;

namespace Order_Menu.Repositories.Implementations.CategoryRepository
{
    public class CategoryGetAllAsync : ICategoryGetAllAsync
    {
        public Task<IEnumerable<Category>> GetAllAsync()
        {
            throw new NotImplementedException();//tự thay code vào
        }
    }
}
