using Microsoft.AspNetCore.Mvc;
using Order_Menu.Extensions;
using Order_Menu.Models;
using Order_Menu.Repositories.Interfaces.DishRepository;

namespace Order_Menu.Controllers.ShoppingCartController
{
    public class CartController : Controller
    {
        private readonly IDishGetAllAsync _dishRepository;

        public CartController(IDishGetAllAsync dishRepository)
        {
            _dishRepository = dishRepository;
        }
        public IActionResult Index()
        {
            var cart = HttpContext.Session.GetObjectFromJson<ShoppingCart>("Cart") ??
            new ShoppingCart();
            return View("~/Views/Cart/Index.cshtml",cart);
        }
    }
}
