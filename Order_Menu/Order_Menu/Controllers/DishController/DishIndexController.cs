using Microsoft.AspNetCore.Mvc;
using Order_Menu.Repositories.Interfaces.DishRepository;
using System.Threading.Tasks;

namespace Order_Menu.Controllers
{
    public class DishIndexController : Controller
    {
        private readonly IDishGetAllAsync _dishGetAllAsync;

        public DishIndexController(IDishGetAllAsync dishGetAllAsync)
        {
            _dishGetAllAsync = dishGetAllAsync;
        }

        public async Task<IActionResult> Index()
        {
            var dishes = await _dishGetAllAsync.GetAllAsync();
            return View("~/Views/Dish/DishIndex/Index.cshtml",dishes);
        }
    }
}
