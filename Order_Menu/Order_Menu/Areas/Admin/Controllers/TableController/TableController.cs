using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Order_Menu.Models;
using Order_Menu.Repositories.Interfaces.ICategoryRepository;
using Order_Menu.Repositories.Interfaces.TableRepository;

namespace Order_Menu.Areas.Admin.Controllers.TableController
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class TableController : Controller
    {
        private readonly IGetAllAsyncTable _table;
        public TableController(IGetAllAsyncTable getAllAsyncTable)
        {
            _table = getAllAsyncTable;
        }
        public async Task<IActionResult> Index()
        {
            var tables = await _table.GetAllAsync();
            return View("~/Areas/Admin/Views/Table/Index.cshtml", tables);
        }
    }
}
