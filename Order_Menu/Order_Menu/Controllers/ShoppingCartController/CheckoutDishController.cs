using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Order_Menu.Data;
using Order_Menu.Extensions;
using Order_Menu.Models;
using Order_Menu.Repositories.Interfaces.TableRepository;
using System.Linq;
using System.Threading.Tasks;

namespace Order_Menu.Controllers.ShoppingCartController
{
    public class CheckoutDishController : Controller
    {
        private readonly IGetByIdAsyncTable _dishRepository;
        private readonly ApplicationDbContext _context;

        public CheckoutDishController(ApplicationDbContext context, IGetByIdAsyncTable dishRepository)
        {
            _dishRepository = dishRepository;
            _context = context;
        }

        // GET: Hiển thị form checkout
        public IActionResult Checkout()
        {
            var tables = _context.Tables
                .Select(t => new SelectListItem
                {
                    Value = t.Id.ToString(),
                    Text = "Bàn số " + t.Id
                })
                .ToList();

            ViewBag.Tables = tables;

            var order = new Order();

            //if (HttpContext.Session.GetInt32("TableId") != null)
            //{
            //    order.TableId = HttpContext.Session.GetInt32("TableId").Value;
            //}

            int? tableIdFromSession = HttpContext.Session.GetInt32("TableId");

            if (tableIdFromSession.HasValue)
            {
                order.TableId = tableIdFromSession.Value;
            }

            return View("~/Views/Cart/Checkout.cshtml", order);
        }

        // POST: Xử lý đặt hàng
        [HttpPost]
        public async Task<IActionResult> Checkout(Order order)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Tables = _context.Tables
                    .Select(t => new SelectListItem
                    {
                        Value = t.Id.ToString(),
                        Text = "Bàn số " + t.Id
                    })
                    .ToList();
                return View("~/Views/Cart/Checkout.cshtml", order);
            }

            if (order.TableId <= 0)
            {
                ModelState.AddModelError("TableId", "Vui lòng chọn bàn.");
                ViewBag.Tables = _context.Tables
                    .Select(t => new SelectListItem
                    {
                        Value = t.Id.ToString(),
                        Text = "Bàn số " + t.Id
                    })
                    .ToList();
                return View("~/Views/Cart/Checkout.cshtml", order);
            }

            var cart = HttpContext.Session.GetObjectFromJson<ShoppingCart>("Cart");
            if (cart == null || !cart.Items.Any())
            {
                return RedirectToAction("Index", "Cart");
            }

            HttpContext.Session.SetInt32("TableId", order.TableId);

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

            return RedirectToAction("OrderCompleted", new { orderId = order.Id });
        }

        // Hiển thị trang OrderCompleted
        public IActionResult OrderCompleted(int orderId)
        {
            var order = _context.Orders.FirstOrDefault(o => o.Id == orderId);
            if (order == null)
            {
                return RedirectToAction("Index", "HomeMenu");
            }

            ViewBag.OrderId = order.Id;
            return View("~/Views/Cart/OrderCompleted.cshtml", order);
        }
    }
}
