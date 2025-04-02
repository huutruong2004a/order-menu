using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Order_Menu.Models;
using Order_Menu.Repositories.Interfaces.ICategoryRepository;
using Order_Menu.Repositories.Interfaces.TableRepository;

namespace Order_Menu.Controllers.TableController
{

    public class DisplayTableController : Controller
    {
        private readonly IGetByIdAsyncTable _getTableById;
        private const string PATH = "~/Views/Table/";
        public DisplayTableController(IGetByIdAsyncTable GetTableId)
        {
            _getTableById = GetTableId;
        }
        public async Task<IActionResult> Display(int id)
        {
            var table = await _getTableById.GetByIdAsync(id);
            if (table == null)
            {
                return NotFound();
            }
            return View(PATH + "Display.cshtml", table);
        }
    }
}
