using Microsoft.EntityFrameworkCore;
using Order_Menu.Data;
using Order_Menu.Models;
using Order_Menu.Repositories.Interfaces.TableRepository;

namespace Order_Menu.Repositories.Implementations.TableRepository
{
    public class AddAsyncTable : IAddAsyncTable
    {
        private ApplicationDbContext _context;
        public AddAsyncTable(ApplicationDbContext context)
        {
            _context = context;
        }
        //public async Task AddAsync(TableMenu table)
        //{
        //    table.TableNumber = "temp";

        //    _context.Tables.Add(table);
        //    await _context.SaveChangesAsync();  

        //    table.TableNumber = table.Id.ToString();

        //    _context.Tables.Update(table);
        //    await _context.SaveChangesAsync();
        //}

        public async Task AddTableAsync(TableMenu table)
        {
            // Lấy danh sách ID đã có
            var existingIds = _context.Tables
                .Select(t => t.Id)
                .OrderBy(id => id)
                .ToList();

            int newId = 1;

            // Tìm ID trống nhỏ nhất
            foreach (var id in existingIds)
            {
                if (id != newId) break;
                newId++;
            }

            // Kiểm tra lại xem ID có tồn tại không (không cần thiết vì đã tìm ID trống)
            table.Id = newId;
            table.TableNumber = table.Id.ToString();

            _context.Tables.Add(table);
            await _context.SaveChangesAsync();
        }


    }
}
