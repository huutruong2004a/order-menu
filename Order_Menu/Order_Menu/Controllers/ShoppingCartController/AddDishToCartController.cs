using Microsoft.AspNetCore.Mvc;
using Order_Menu.Data;
using Order_Menu.Extensions;
using Order_Menu.Models;
using Order_Menu.Repositories.Interfaces.DishRepository;

namespace Order_Menu.Controllers.ShoppingCartController
{
    public class AddDishToCartController : Controller
    {
        private readonly IDishGetByIdAsync _dishRepository;
        private readonly ApplicationDbContext _context;

        public AddDishToCartController(IDishGetByIdAsync dishRepository, ApplicationDbContext context)
        {
            _dishRepository = dishRepository;
            _context = context;
        }
        public async Task<IActionResult> AddToCart(int dishId, int quantity)
        {
            // Giả sử bạn có phương thức lấy thông tin sản phẩm từ productId 
            var dish = await GetProductFromDatabase(dishId);

            // Kiểm tra xem món ăn có tồn tại không
            if (dish == null)
            {
                // Tùy chọn, truyền thông báo lỗi đến view
                TempData["ErrorMessage"] = $"Không tìm thấy món ăn với ID {dishId}.";
                return RedirectToAction("Index", "Home"); // Hoặc trả về một view "NotFound"
            }

            var cartItem = new CartItem
            {
                DishId = dish.Id,
                Name = dish.Name,
                Price = dish.Price,
                Quantity = quantity
            };
            var cart = HttpContext.Session.GetObjectFromJson<ShoppingCart>("Cart") ?? new ShoppingCart();
            cart.AddItem(cartItem);

            HttpContext.Session.SetObjectAsJson("Cart", cart);

            return RedirectToAction("Index", "Cart");
        }
        // Các actions khác... 
        private async Task<Dish?> GetProductFromDatabase(int dishId)
        {
            // Truy vấn cơ sở dữ liệu để lấy thông tin sản phẩm 
            var dish = await _dishRepository.GetByIdAsync(dishId);
            return dish;
        }
        /*// Lấy món ăn từ cơ sở dữ liệu
        var dish = await GetProductFromDatabase(dishId);

        // Kiểm tra xem món ăn có tồn tại không
        if (dish == null)
        {
            // Tùy chọn, truyền thông báo lỗi đến view
            TempData["ErrorMessage"] = $"Không tìm thấy món ăn với ID {dishId}.";
            return RedirectToAction("Index", "Home"); // Hoặc trả về một view "NotFound"
        }

        // Tạo mục giỏ hàng vì món ăn không phải là null
        var cartItem = new CartItem
        {
            DishId = dishId,
            Name = dish.Name,
            Price = dish.Price,
            Quantity = quantity
        };

        // Lấy hoặc tạo giỏ hàng từ session
        var cart = HttpContext.Session.GetObjectFromJson<ShoppingCart>("Cart") ?? new ShoppingCart();
        cart.AddItem(cartItem);

        // Lưu giỏ hàng đã cập nhật trở lại session
        HttpContext.Session.SetObjectAsJson("Cart", cart);

        return RedirectToAction("Index", "Cart");
    }
    private async Task<Dish> GetProductFromDatabase(int dishId)
    {
        // Truy vấn cơ sở dữ liệu để lấy thông tin sản phẩm 
        var dish = await _dishRepository.GetByIdAsync(dishId);
        return dish;
    }*/
    }
}
