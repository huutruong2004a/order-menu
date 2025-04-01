using Order_Menu.Data;
using Order_Menu.Repositories.Interfaces.TableRepository;

namespace Order_Menu.Repositories.Implementations.TableRepository
{
    public class DeleteAsyncTable : IDeleteAsyncTable
    {
        private readonly ApplicationDbContext _context;
        public DeleteAsyncTable(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task DeleteAsync(int id)
        {
            var table = await _context.Tables.FindAsync(id);
            if (table == null)
                throw new KeyNotFoundException($"Bàn {id} không tồn tại.");

            _context.Tables.Remove(table);
            await _context.SaveChangesAsync();
        }
    }
}
