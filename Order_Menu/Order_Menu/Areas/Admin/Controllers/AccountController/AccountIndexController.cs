using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Order_Menu.Models;

namespace Order_Menu.Areas.Admin.Controllers.AccountController
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class AccountIndexController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private const string PATH = "~/Areas/Admin/Views/Account/";

        public AccountIndexController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;

        }
        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users.ToListAsync();
            var model = new List<Account>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                model.Add(new Account { Id = user.Id, Email = user.Email, Role = roles.FirstOrDefault() ?? "User" });
            }
            return View("~/Areas/Admin/Views/Account/Index.cshtml", model);
        }
    }
}
