using Microsoft.AspNetCore.Mvc;
using Order_Menu.Repositories.Interfaces.TableRepository;

namespace Order_Menu.Controllers.TableController
{
    public class HomeCustomerController : Controller
    {
        private readonly IGetByIdAsyncTable _getTableById;

        private const string PATH = "~/Views/Table/";

        public HomeCustomerController(IGetByIdAsyncTable getTableById)
        {
            _getTableById = getTableById;
        }
        public async Task<IActionResult> HomeCustomer(int id)
        {
            var table = await _getTableById.GetByIdAsync(id);
            if (table == null)
            {
                return NotFound();
            }

            // Lưu TableId vào session
            HttpContext.Session.SetInt32("TableId", id);
            return View(PATH + "HomeCustomer.cshtml", table);
        }
    }
}
