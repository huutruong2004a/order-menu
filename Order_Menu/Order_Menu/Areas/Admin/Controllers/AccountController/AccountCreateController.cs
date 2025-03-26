using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Order_Menu.Models;

namespace Order_Menu.Areas.Admin.Controllers.AccountController
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class AccountCreateController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
