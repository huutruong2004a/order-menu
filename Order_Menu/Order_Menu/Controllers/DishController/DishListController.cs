using Microsoft.AspNetCore.Mvc;
using Order_Menu.Repositories.Interfaces.DishRepository;
using System.Threading.Tasks;

namespace Order_Menu.Controllers
{
    public class DishListController : Controller
    {
        private readonly IDishGetAllAsync _dishGetAllAsync;

        public DishListController(IDishGetAllAsync dishGetAllAsync)
        {
            _dishGetAllAsync = dishGetAllAsync;
        }

        public async Task<IActionResult> Index()
        {
            var dishes = await _dishGetAllAsync.GetAllAsync();
            return View("~/Views/Dish/DishList/Index.cshtml", dishes);
        }
    }
}
