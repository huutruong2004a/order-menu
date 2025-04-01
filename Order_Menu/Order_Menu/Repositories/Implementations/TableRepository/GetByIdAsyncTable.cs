using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Order_Menu.Data;
using Order_Menu.Repositories.Interfaces.TableRepository;
using Order_Menu.Models;


namespace Order_Menu.Repositories.Implementations.TableRepository
{
    public class GetByIdAsyncTable : IGetByIdAsyncTable
    {
        private readonly ApplicationDbContext _context;
        public GetByIdAsyncTable(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<TableMenu> GetByIdAsync(int id)
        {
            return await _context.Tables
                .Include(p => p.Orders)
                .FirstOrDefaultAsync(p => p.Id == id);
        }
    }
}
