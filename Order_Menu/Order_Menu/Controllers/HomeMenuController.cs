using Microsoft.AspNetCore.Mvc;
using Order_Menu.Repositories.DishRepository;
using Order_Menu.Repositories.Interfaces.DishRepository;

namespace Order_Menu.Controllers
{
    public class HomeMenuController : Controller
    {
        private readonly IDishGetAllAsync _dishRepository;
        public HomeMenuController(IDishGetAllAsync dishRepository)
        {
            _dishRepository = dishRepository;
        }

        //Hiển thị danh sách sản phẩm
        public async Task<IActionResult> Index()
        {
            var dish = await _dishRepository.GetAllAsync();
            return View(dish);
        }
    }
}
