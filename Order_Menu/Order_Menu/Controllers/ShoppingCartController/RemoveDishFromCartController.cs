using Microsoft.AspNetCore.Mvc;
using Order_Menu.Extensions;
using Order_Menu.Models;

namespace Order_Menu.Controllers.ShoppingCartController
{
    public class RemoveDishFromCartController : Controller
    {
        public IActionResult RemoveFromCart(int dishId)
        {
            var cart = HttpContext.Session.GetObjectFromJson<ShoppingCart>("Cart");

            if (cart is not null)
            {
                cart.RemoveItem(dishId);

                // Lưu lại giỏ hàng vào Session sau khi đã xóa mục 
                HttpContext.Session.SetObjectAsJson("Cart", cart);
            }

            return RedirectToAction("Index", "IndexCart");
        }
    }
}
