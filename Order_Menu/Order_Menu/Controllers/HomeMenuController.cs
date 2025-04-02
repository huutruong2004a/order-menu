using Microsoft.AspNetCore.Mvc;
using Order_Menu.Repositories.DishRepository;
using Order_Menu.Repositories.Interfaces.DishRepository;
using Order_Menu.Repositories.Interfaces.ICategoryRepository;

namespace Order_Menu.Controllers
{
    public class HomeMenuController : Controller
    {
        private readonly ICategoryGetAllAsync _categoryRepository;
        private readonly IDishGetAllAsync _dishRepository;
        public HomeMenuController(IDishGetAllAsync dishRepository, ICategoryGetAllAsync category)
        {
            _dishRepository = dishRepository;
            _categoryRepository = category;
        }

        //Hiển thị danh sách sản phẩm
        public async Task<IActionResult> Index()
        {
            var category = await _categoryRepository.GetAllAsync();
            var dish = await _dishRepository.GetAllAsync();
            ViewBag.Category = category;
            return View(dish);
        }
    }
}
