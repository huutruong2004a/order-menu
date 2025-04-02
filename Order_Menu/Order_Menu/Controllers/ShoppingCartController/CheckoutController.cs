using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Order_Menu.Data;
using Order_Menu.Extensions;
using Order_Menu.Models;
using Order_Menu.Repositories.Interfaces.TableRepository;

namespace Order_Menu.Controllers.ShoppingCartController
{
    [Authorize]
    public class CheckoutController : Controller
    {
        private readonly IGetByIdAsyncTable _dishRepository;
        private readonly ApplicationDbContext _context;
        public CheckoutController(ApplicationDbContext context, IGetByIdAsyncTable dishRepository)
        {
            _dishRepository = dishRepository;
            _context = context;
        }
        // GET: Hiển thị form checkout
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
