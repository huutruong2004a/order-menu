using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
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

        public async Task<IActionResult> AddToCart(int dishId, int quantity, int tableId)
        {

            try
            {
                var dish = await GetProductFromDatabase(dishId);
                if (dish == null)
                {
                    return Json(new { success = false, message = "Món ăn không tồn tại" });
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

                var updatedItem = cart.Items.FirstOrDefault(item => item.DishId == dishId);
                int updatedQuantity = updatedItem?.Quantity ?? quantity;

                return Json(new
                {
                    success = true,
                    cartItemCount = cart.Items.Count,
                    dishName = dish.Name,
                    dishQuantity = updatedQuantity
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
            // Lấy TableId từ session
            var tableId = HttpContext.Session.GetInt32("TableId") ?? 1;
            string cartKey = $"Cart_Table_{tableId}";
            var cart = HttpContext.Session.GetObjectFromJson<ShoppingCart>(cartKey);

            if (cart is not null)
            {
                cart.RemoveItem(dishId);
                HttpContext.Session.SetObjectAsJson(cartKey, cart);
            }

            return RedirectToAction("Index", "DishCart");
        }

        public IActionResult Checkout(int? tableId)
        {
            var cart = HttpContext.Session.GetObjectFromJson<ShoppingCart>("Cart") ?? new ShoppingCart();
            if (cart.Items.Count == 0)
            {
                return RedirectToAction("Index");
            }

            var order = new Order();
            if (tableId.HasValue)
            {
                order.TableId = tableId.Value;
            }

            // Lấy danh sách bàn để hiển thị trong dropdown (nếu cần)
            var tables = _context.Tables.ToList();
            ViewBag.Tables = new SelectList(tables, "Id", "TableNumber", order.TableId);

            return View("~/Views/Cart/Checkout.cshtml", order);

        }

        // POST: Xử lý đặt hàng
        [HttpPost]
        public async Task<IActionResult> Checkout(Order order)
        {

            var cart = HttpContext.Session.GetObjectFromJson<ShoppingCart>("Cart");
            if (cart == null || !cart.Items.Any())
            {
                return RedirectToAction("Index");
            }

            if (order.TableId <= 0)
            {
                ModelState.AddModelError("TableId", "Vui lòng chọn bàn.");
                var tables = _context.Tables.ToList();
                ViewBag.Tables = new SelectList(tables, "Id", "TableNumber", order.TableId);
                return View(order);
            }

            order.OrderDate = DateTime.UtcNow;
            order.Status = "Pending";
            order.TotalAmount = cart.Items.Sum(i => i.Price * i.Quantity);
            order.IsPaid = false;

            order.OrderDetails = cart.Items.Select(i => new OrderDetail
            {
                DishId = i.DishId,
                Quantity = i.Quantity,
                UnitPrice = i.Price
            }).ToList();

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            HttpContext.Session.Remove("Cart");

            // Chuyển hướng đến trang xác nhận với order.Id
            return RedirectToAction("OrderCompleted", new { id = order.Id });

        }
        // Thêm action OrderCompleted
        public IActionResult OrderCompleted(int id)
        {
            var order = _context.Orders.Include(o => o.OrderDetails)
                .ThenInclude(od => od.Dish)
                .FirstOrDefault(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            return View("~/Views/Cart/OrderCompleted.cshtml", order);
        }
    }
}
