using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Order_Menu.Models;

namespace Order_Menu.Areas.Admin.Controllers.AccountController
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class AccountEditRoleController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private const string PATH = "~/Areas/Admin/Views/Account/";
        public AccountEditRoleController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }
        // Chỉnh sửa vai trò
        public async Task<IActionResult> EditRole(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            var roles = await _roleManager.Roles.Select(r => r.Name).ToListAsync();
            var userRoles = await _userManager.GetRolesAsync(user);

            ViewBag.Roles = roles;
            return View(PATH+"EditRole.cshtml",new Account { Id = user.Id, Email = user.Email, Role = userRoles.FirstOrDefault() ?? "User"});
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditRole(Account model)
        {

            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null) return NotFound();

            // Lấy danh sách role hiện tại của user
            var userRoles = await _userManager.GetRolesAsync(user);

            // Xóa tất cả role cũ và thêm role mới
            await _userManager.RemoveFromRolesAsync(user, userRoles);
            await _userManager.AddToRoleAsync(user, model.Role);

            // Đăng xuất người dùng nếu họ đang đăng nhập
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser != null && currentUser.Id == user.Id)
            {
                // Nếu Admin chỉnh sửa chính mình, đăng xuất ngay lập tức
                await HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);
                return RedirectToAction("Login", "Account", new { area = "Identity" });
            }
            else
            {
                // Đăng xuất người dùng bị chỉnh sửa (nếu họ đang đăng nhập)
                await _userManager.UpdateSecurityStampAsync(user); // Invalidates security stamp, buộc đăng xuất trên các thiết bị
            }

            return RedirectToAction("Index", "AccountIndex");
        }
    }
}
