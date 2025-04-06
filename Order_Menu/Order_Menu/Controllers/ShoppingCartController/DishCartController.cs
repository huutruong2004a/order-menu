using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Newtonsoft.Json;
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
                    Quantity = quantity,
                    Slug = dish.ImageUrl
                };


                var cartKey = GetCartSessionKey();
                var cart = HttpContext.Session.GetObjectFromJson<ShoppingCart>(cartKey) ?? new ShoppingCart();
                cart.AddItem(cartItem);

                HttpContext.Session.SetObjectAsJson(cartKey, cart);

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
            return dish;
        }


        public IActionResult Index(int? tableId)
        {
            if (tableId.HasValue)
            {
                HttpContext.Session.SetInt32("TableId", tableId.Value);
            }

            var cartKey = GetCartSessionKey();
            var cart = HttpContext.Session.GetObjectFromJson<ShoppingCart>(cartKey) ?? new ShoppingCart();
            return View("~/Views/Cart/Index.cshtml", cart);
        }

        public IActionResult RemoveFromCart(int dishId)
        {

            var cartKey = GetCartSessionKey();
            var cart = HttpContext.Session.GetObjectFromJson<ShoppingCart>(cartKey);
            if (cart is not null)
            {
                cart.RemoveItem(dishId);

                // Lưu lại giỏ hàng vào Session sau khi đã xóa mục 
                HttpContext.Session.SetObjectAsJson(cartKey, cart);
            }

            return RedirectToAction("Index", "DishCart");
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


        //Lấy key Session theo TableId
        private string GetCartSessionKey()
        {
            var tableId = HttpContext.Session.GetInt32("TableId") ?? 0;
            return $"Cart_Table_{tableId}";
        }
        public IActionResult ClearCart()
        {
            var cartKey = GetCartSessionKey();
            HttpContext.Session.Remove(cartKey); // Xóa toàn bộ giỏ hàng khỏi session

            return RedirectToAction("Index"); // Quay về trang giỏ hàng
        }

        [HttpPost]
        public async Task<IActionResult> QuickCheckout([FromForm] int TableId, [FromForm] string? Note)
        {
            var cartKey = GetCartSessionKey();
            var cart = HttpContext.Session.GetObjectFromJson<ShoppingCart>(cartKey);
            if (cart == null || !cart.Items.Any())
            {
                return RedirectToAction("Index");
            }

            var order = new Order
            {
                TableId = TableId,
                Note = Note,
                OrderDate = DateTime.UtcNow,
                Status = "Pending",
                TotalAmount = cart.Items.Sum(i => i.Price * i.Quantity),
                IsPaid = false,
                OrderDetails = cart.Items.Select(i => new OrderDetail
                {
                    DishId = i.DishId,
                    Quantity = i.Quantity,
                    UnitPrice = i.Price
                }).ToList()
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            HttpContext.Session.Remove(cartKey);

            return RedirectToAction("OrderCompleted", new { id = order.Id });
        }


        [Authorize(Roles = "Staff, Manager, Admin")]
        // Hiển thị tất cả đơn hàng cho nhân viên / quản lý
        public IActionResult AllOrders()
        {
            var orders = _context.Orders
                .Include(o => o.OrderDetails)
                .Include(o => o.Table)
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            return View("~/Views/Order/AllOrders.cshtml", orders);
        }

        // Chi tiết đơn
        public IActionResult ViewOrder(int id)
        {
            var order = _context.Orders
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Dish)
                .FirstOrDefault(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            return View("~/Views/Order/ViewOrder.cshtml", order);
        }

        // POST: Đánh dấu hoàn thành đơn hàng
        [HttpPost]
        public IActionResult MarkAsCompleted(int id)
        {
            var order = _context.Orders.FirstOrDefault(o => o.Id == id);
            if (order != null && order.Status != "Completed")
            {
                order.Status = "Completed";
                _context.SaveChanges();
            }

            return RedirectToAction("AllOrders");
        }

    }
}
