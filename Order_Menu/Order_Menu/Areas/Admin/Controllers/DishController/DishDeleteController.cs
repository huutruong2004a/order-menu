using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Order_Menu.Models;
using Order_Menu.Repositories.Interfaces.DishRepository;
using System.Threading.Tasks;

namespace Order_Menu.Areas.Admin.Controllers.DishController
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Manager)]
    public class DishDeleteController : Controller
    {
        private readonly IDishDelete _dishDelete;
        private readonly IDishGetByIdAsync _dishGetById;

        public DishDeleteController(IDishGetByIdAsync dishGetById, IDishDelete dishDelete)
        {
            _dishGetById = dishGetById ?? throw new ArgumentNullException(nameof(dishGetById));
            _dishDelete = dishDelete ?? throw new ArgumentNullException(nameof(dishDelete));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var dish = await _dishGetById.GetByIdAsync(id);
            if (dish == null)
            {
                return NotFound(); 
            }

            ViewBag.Dish = dish; 
            return View("~/Areas/Admin/Views/Dish/DishDelete/Delete.cshtml", dish);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var dish = await _dishGetById.GetByIdAsync(id);
            if (dish == null)
            {
                return NotFound();
            }

            await _dishDelete.DeleteAsync(id);
            return RedirectToAction("Index", "DishIndex");
        }
    }
}
