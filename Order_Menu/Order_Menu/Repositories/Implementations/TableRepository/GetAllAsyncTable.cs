using Order_Menu.Data;
using Order_Menu.Models;
using Order_Menu.Repositories.Interfaces.TableRepository;
using Microsoft.EntityFrameworkCore;

namespace Order_Menu.Repositories.Implementations.TableRepository
{
    public class GetAllAsyncTable : IGetAllAsyncTable
    {
        private readonly ApplicationDbContext _context;

        public GetAllAsyncTable(ApplicationDbContext context)
        {
            _context = context;
        }   

        public async Task<IEnumerable<TableMenu>> GetAllAsync()
        {
            return await _context.Tables.Include(d => d.Orders).ToListAsync();
        }
    }
}
