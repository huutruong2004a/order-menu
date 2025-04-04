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
            try
            {
                return await _context.Tables
              .Include(p => p.Orders)
              .FirstAsync(p => p.Id == id);
            }
            catch (InvalidOperationException ex)
            {
                throw new KeyNotFoundException($"Bàn số {id} không tồn tại.", ex);
            }

        }

    }
}
