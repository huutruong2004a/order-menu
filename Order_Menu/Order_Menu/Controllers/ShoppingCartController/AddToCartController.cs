using Microsoft.AspNetCore.Mvc;
using Order_Menu.Extensions;
using Order_Menu.Models;
using Order_Menu.Repositories.Interfaces.DishRepository;

namespace Order_Menu.Controllers.ShoppingCartController
{
    public class AddToCartController : Controller
    {
        private readonly IDishGetByIdAsync _dishRepository;

        public AddToCartController(IDishGetByIdAsync dishRepository)
        {
            _dishRepository = dishRepository;
        }
        public async Task<IActionResult> AddToCart(int dishId, int quantity)
        {
            // Giả sử bạn có phương thức lấy thông tin sản phẩm từ productId 
            var dish = await GetProductFromDatabase(dishId);

            if (dish == null)
            {
                // Handle the case where the dish is not found
                return NotFound();
            }

            var cartItem = new CartItem
            {
                DishId = dishId,
                Name = dish.Name,
                Price = dish.Price,
                Quantity = quantity
            };
            var cart = HttpContext.Session.GetObjectFromJson<ShoppingCart>("Cart") ?? new ShoppingCart();
            cart.AddItem(cartItem);

            HttpContext.Session.SetObjectAsJson("Cart", cart);

            return RedirectToAction("Index");
        }
        // Các actions khác... 
        private async Task<Dish?> GetProductFromDatabase(int dishId)
        {
            // Truy vấn cơ sở dữ liệu để lấy thông tin sản phẩm 
            var dish = await _dishRepository.GetByIdAsync(dishId);
            return dish;
        }
    }
}
