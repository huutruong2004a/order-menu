using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Order_Menu.Models;
using Order_Menu.Repositories.Interfaces.ICategoryRepository;
using Order_Menu.Repositories.Interfaces.TableRepository;

namespace Order_Menu.Areas.Admin.Controllers.TableController
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Manager)]
    public class AddTableController : Controller
    {
        private readonly IAddAsyncTable _addtable;
        public AddTableController(IAddAsyncTable addAsyncTable)
        {
            _addtable = addAsyncTable;
        }
        public IActionResult Index()
        {
            return View();
        }

        // Khi nhấn nút Create Table sẽ gọi action này
        [HttpPost]
        
        public async Task<IActionResult> CreateTable()
        {
            var table = new TableMenu()
            {
                Status = "Available"
            };
            await _addtable.AddTableAsync(table);
            table.TableNumber = table.Id.ToString();
            return Json(new { success = true, tableId = table.Id, tableNumber = table.TableNumber });
        }

    }
}
