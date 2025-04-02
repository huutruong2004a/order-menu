using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Order_Menu.Models;

namespace Order_Menu.Areas.Admin.Controllers.AccountController
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class DeleteAccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private const string PATH = "~/Areas/Admin/Views/Account/";
        public DeleteAccountController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }
        
        // Hiển thị trang xác nhận xóa
        [HttpGet]
        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            var model = new Account
            {
                Id = user.Id,
                Email = user.Email ?? string.Empty, // Nếu Email null, gán chuỗi rỗng để tránh lỗi
                Role = (await _userManager.GetRolesAsync(user)).FirstOrDefault() ?? "User"
            };


            return View(PATH+"Delete.cshtml",model);
        }

        // Xử lý xác nhận xóa
        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user != null)
            {
                // Lấy danh sách vai trò của user cần xóa
                var roles = await _userManager.GetRolesAsync(user);

                // Kiểm tra nếu tài khoản có quyền Admin thì không cho phép xoá
                if (roles.Contains("Admin"))
                {
                    ModelState.AddModelError("", "Không thể xóa tài khoản có quyền Admin!");
                    return RedirectToAction("Index", "Account"); // Hoặc quay lại trang danh sách tài khoản
                }

                // Nếu không phải Admin, thực hiện xóa
                var result = await _userManager.DeleteAsync(user);
                if (result.Succeeded)
                {
                    return RedirectToAction("Index", "Account");
                }

                // Xử lý lỗi nếu xóa không thành công
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
                return View("Delete", new Account { Id = id, Email = user?.Email ?? string.Empty });
            }

            return RedirectToAction("Index","Account");
        }
    }
}
