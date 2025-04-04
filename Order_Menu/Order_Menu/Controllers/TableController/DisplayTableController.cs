using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Order_Menu.Extensions;
using Order_Menu.Models;
using Order_Menu.Repositories.Interfaces.DishRepository;
using Order_Menu.Repositories.Interfaces.ICategoryRepository;
using Order_Menu.Repositories.Interfaces.IDishrepository;
using Order_Menu.Repositories.Interfaces.TableRepository;

namespace Order_Menu.Controllers.TableController
{

    public class DisplayTableController : Controller
    {
        private readonly ICategoryGetAllAsync _categoryRepository;
        private readonly IDishGetAllAsync _dishRepository;
        private readonly IGetByIdAsyncTable _getTableById;
        private readonly IGetAllAsyncTable _tableRepository;
        private readonly IDishGetNewestDishesAsync _dishGetNewestDishesAsync;
        private const string PATH = "~/Views/Table/";
        public DisplayTableController(IGetByIdAsyncTable GetTableId, IDishGetNewestDishesAsync getnewDish, ICategoryGetAllAsync categoryRepository, IDishGetAllAsync dishRepository, IGetAllAsyncTable tableRepository)
        {
            _getTableById = GetTableId;
            _categoryRepository = categoryRepository;
            _dishRepository = dishRepository;
            _tableRepository = tableRepository;
            _dishGetNewestDishesAsync = getnewDish;

        }
        public async Task<IActionResult> Display(int id)
        {

            var category = await _categoryRepository.GetAllAsync();
            var dish = await _dishRepository.GetAllAsync();
            var newestDishes = await _dishGetNewestDishesAsync.GetNewestDishesAsync(4);
            var bestsellerDishes = dish.Where(d => d.IsBestSeller).Take(4).ToList();
            ViewBag.Category = category;
            ViewBag.Dishes = dish;
            ViewBag.NewestDishes = newestDishes;
            ViewBag.BestsellerDishes = bestsellerDishes;
            var table = await _getTableById.GetByIdAsync(id);
            if (table == null)
            {
                return NotFound();
            }

            // Lưu TableId vào session
            HttpContext.Session.SetInt32("TableId", id);
            return View(PATH + "Display.cshtml", table);
        }
        
        // Thêm action để chuyển hướng đến Checkout với TableId
        public IActionResult GoToCheckout(int id)
        {
            return RedirectToAction("Checkout", "DishCart", new { tableId = id });
        }
    }
}
