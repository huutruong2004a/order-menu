using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Order_Menu.Models;
using Order_Menu.Repositories.Interfaces.DishRepository;
using Order_Menu.Repositories.Interfaces.IDishrepository;
using System.Threading.Tasks;

namespace Order_Menu.Areas.Admin.Controllers.DishController
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Manager)]
    public class DishDetailController : Controller
    {
        private readonly IDishGetByIdAsync _dishGetByIdAsync;
        private readonly IDishGetBySlugAsync _dishGetBySlugAsync;

        public DishDetailController(IDishGetByIdAsync dishGetByIdAsync, IDishGetBySlugAsync dishGetBySlug)
        {
            _dishGetByIdAsync = dishGetByIdAsync;
            _dishGetBySlugAsync = dishGetBySlug;
        }

        //public async Task<IActionResult> Details(int id)
        //{
        //    var dish = await _dishGetByIdAsync.GetByIdAsync(id);
        //    if (dish == null)
        //    {
        //        return NotFound();
        //    }
        //    return View("~/Areas/Admin/Views/Dish/DishDetails/Details.cshtml", dish);
        //}

        public async Task<IActionResult> Details(string slug)
        {
            var dish = await _dishGetBySlugAsync.GetBySlugAsync(slug);
            if (dish == null)
            {
                return NotFound("Món ăn không tồn tại.");
            }
            return View("~/Areas/Admin/Views/Dish/DishDetails/Details.cshtml", dish);
        }
    }
}
