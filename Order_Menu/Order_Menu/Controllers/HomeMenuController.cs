using Microsoft.AspNetCore.Mvc;
using Order_Menu.Repositories.DishRepository;
using Order_Menu.Repositories.Interfaces.DishRepository;
using Order_Menu.Repositories.Interfaces.ICategoryRepository;
using Order_Menu.Repositories.Interfaces.IDishrepository;

namespace Order_Menu.Controllers
{
    public class HomeMenuController : Controller
    {
        private readonly ICategoryGetAllAsync _categoryRepository;
        private readonly IDishGetAllAsync _dishRepository;
        private readonly IDishGetNewestDishesAsync _dishGetNewestDishesAsync;
        public HomeMenuController(IDishGetAllAsync dishRepository, ICategoryGetAllAsync category, IDishGetNewestDishesAsync getnewDish)
        {
            _dishRepository = dishRepository;
            _categoryRepository = category;
            _dishGetNewestDishesAsync = getnewDish;
        }

        //Hiển thị danh sách sản phẩm
        public async Task<IActionResult> Index()
        {
            var category = await _categoryRepository.GetAllAsync();
            var dish = await _dishRepository.GetAllAsync();
            var newestDishes = await _dishGetNewestDishesAsync.GetNewestDishesAsync(4);
            ViewBag.Category = category;
            ViewBag.NewestDishes = newestDishes;
            return View(dish);
        }
    }
}
