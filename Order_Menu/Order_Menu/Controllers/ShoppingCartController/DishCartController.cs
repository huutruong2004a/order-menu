using Microsoft.AspNetCore.Mvc;
using Order_Menu.Data;
using Order_Menu.Extensions;
using Order_Menu.Models;
using Order_Menu.Repositories.Interfaces.DishRepository;
using Order_Menu.Repositories.Interfaces.TableRepository;

namespace Order_Menu.Controllers.ShoppingCartController
{
    public class DishCartController : Controller
    {
        private readonly IDishGetByIdAsync _dishIdRepository;
        private readonly IGetByIdAsyncTable _tableRepository;
        private readonly IDishGetAllAsync _dishRepository;
        private readonly ApplicationDbContext _context;

        public DishCartController(IDishGetByIdAsync dishIdRepository, ApplicationDbContext context, IGetByIdAsyncTable tableRepository, IDishGetAllAsync dishRepository)
        {
            _dishIdRepository = dishIdRepository;
            _context = context;
            _tableRepository = tableRepository;
            _dishRepository = dishRepository;
        }

        public async Task<IActionResult> AddToCart(int dishId, int quantity)
        {

            try
            {
                // Lấy thông tin món ăn từ database
                var dish = await GetProductFromDatabase(dishId);
                if (dish == null)
                {
                    return Json(new { success = false, message = "Dish not found" });
                }

                // Tạo cart item
                var cartItem = new CartItem
                {
                    DishId = dish.Id,
                    Name = dish.Name,
                    Price = dish.Price,
                    Quantity = quantity
                };

                // Lấy giỏ hàng từ session hoặc tạo mới
                var cart = HttpContext.Session.GetObjectFromJson<ShoppingCart>("Cart") ?? new ShoppingCart();
                cart.AddItem(cartItem);

                // Lưu giỏ hàng vào session
                HttpContext.Session.SetObjectAsJson("Cart", cart);

                // Tìm số lượng hiện tại của món ăn trong giỏ hàng
                var updatedItem = cart.Items.FirstOrDefault(item => item.DishId == dishId);
                int updatedQuantity = updatedItem?.Quantity ?? quantity;

                // Trả về thông tin chi tiết
                return Json(new
                {
                    success = true,
                    cartItemCount = cart.Items.Count, // Tổng số món trong giỏ hàng
                    dishName = dish.Name,            // Tên món ăn
                    dishQuantity = updatedQuantity   // Số lượng hiện tại của món ăn trong giỏ hàng
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        // Các actions khác... 
        private async Task<Dish?> GetProductFromDatabase(int dishId)
        {
            // Truy vấn cơ sở dữ liệu để lấy thông tin sản phẩm 
            var dish = await _dishIdRepository.GetByIdAsync(dishId);
            return dish ;
        }

        public IActionResult Index()
        {
            var cart = HttpContext.Session.GetObjectFromJson<ShoppingCart>("Cart") ??
new ShoppingCart();
            return View("~/Views/Cart/Index.cshtml", cart);
        }

        public IActionResult RemoveFromCart(int dishId)
        {
            var cart = HttpContext.Session.GetObjectFromJson<ShoppingCart>("Cart");

            if (cart is not null)
            {
                cart.RemoveItem(dishId);

                // Lưu lại giỏ hàng vào Session sau khi đã xóa mục 
                HttpContext.Session.SetObjectAsJson("Cart", cart);
            }

            return RedirectToAction("Index", "DishCart");
        }

        public IActionResult Checkout()
        {
            return View(new Order());
        }

        // POST: Xử lý đặt hàng
        [HttpPost]
        public async Task<IActionResult> Checkout(Order order)
        {
            // Lấy giỏ hàng từ session
            var cart = HttpContext.Session.GetObjectFromJson<ShoppingCart>("Cart");
            if (cart == null || !cart.Items.Any())
            {
                // Xử lý giỏ hàng trống
                return RedirectToAction("Index");
            }

            // Không sử dụng _userManager, TableId được truyền trực tiếp từ order
            if (order.TableId <= 0) // Kiểm tra nếu TableId không hợp lệ
            {
                // Có thể thêm logic mặc định hoặc trả về lỗi
                ModelState.AddModelError("TableId", "Vui lòng chọn bàn.");
                return View(order);
            }

            order.OrderDate = DateTime.UtcNow;
            order.Status = "Pending"; // Trạng thái mặc định
            order.TotalAmount = cart.Items.Sum(i => i.Price * i.Quantity);
            order.IsPaid = false; // Mặc định chưa thanh toán

            // Tạo danh sách OrderDetails từ giỏ hàng
            order.OrderDetails = cart.Items.Select(i => new OrderDetail
            {
                DishId = i.DishId,
                Quantity = i.Quantity,
                UnitPrice = i.Price
            }).ToList();

            // Thêm đơn hàng vào database
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            // Xóa giỏ hàng khỏi session
            HttpContext.Session.Remove("Cart");

            // Chuyển hướng đến trang xác nhận hoàn thành
            return View("OrderCompleted", order.Id);
        }
    }
}
