using Microsoft.AspNetCore.Mvc;
using Order_Menu.Repositories.Interfaces.DishRepository;
using System.Threading.Tasks;

namespace Order_Menu.Controllers
{
    public class DishDetailController : Controller
    {
        private readonly IDishGetByIdAsync _dishGetByIdAsync;

        public DishDetailController(IDishGetByIdAsync dishGetByIdAsync)
        {
            _dishGetByIdAsync = dishGetByIdAsync;
        }

        public async Task<IActionResult> Details(int id)
        {
            var dish = await _dishGetByIdAsync.GetByIdAsync(id);
            if (dish == null)
            {
                return NotFound();
            }
            return View("~/Views/Dish/DishDetails/Details.cshtml", dish);
        }
    }
}
