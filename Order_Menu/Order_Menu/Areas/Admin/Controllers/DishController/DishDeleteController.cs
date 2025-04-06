using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Order_Menu.Data;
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
        private readonly ApplicationDbContext _context;


        public DishDeleteController(IDishGetByIdAsync dishGetById, IDishDelete dishDelete, ApplicationDbContext context)
        {
            _dishGetById = dishGetById ?? throw new ArgumentNullException(nameof(dishGetById));
            _dishDelete = dishDelete ?? throw new ArgumentNullException(nameof(dishDelete));
            _context = context;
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
        /*public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var dish = await _dishGetById.GetByIdAsync(id);
            if (dish == null)
            {
                return NotFound();
            }

            await _dishDelete.DeleteAsync(id);
            return RedirectToAction("Index", "DishIndex");
        }*/
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var dish = await _dishGetById.GetByIdAsync(id);
            if (dish == null)
            {
                return NotFound();
            }

            // Kiểm tra xem món ăn có đang được sử dụng trong OrderDetails không
            var isInUse = await _context.OrderDetails.AnyAsync(od => od.DishId == id);
            if (isInUse)
            {
                TempData["Error"] = "Không thể xóa món ăn vì món ăn này đang được sử dụng trong một đơn hàng chưa hoàn thành.";
                return RedirectToAction("Delete", new { id });
            }

            await _dishDelete.DeleteAsync(id);
            return RedirectToAction("Index", "DishIndex");
        }

    }
}

