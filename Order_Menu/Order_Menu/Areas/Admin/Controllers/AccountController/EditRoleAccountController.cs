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
    public class EditRoleAccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private const string PATH = "~/Areas/Admin/Views/Account/";
        public EditRoleAccountController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }
        // Chỉnh sửa vai trò
        public async Task<IActionResult> EditRole(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            var userRoles = await _userManager.GetRolesAsync(user);
            if (userRoles.Contains("Admin"))
            {
                TempData["ErrorMessage"] = "Bạn không thể thay đổi thông tin của tài khoản Admin.";
                return RedirectToAction("Index", "Account", new { area = "Admin" });
            }

            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser != null && currentUser.Id == id && await _userManager.IsInRoleAsync(currentUser, "Admin"))
            {
                TempData["ErrorMessage"] = "Bạn không thể thay đổi vai trò của chính mình.";
                return RedirectToAction("Index"); // Hoặc trả về thông báo lỗi nếu muốn
            }

            var roles = await _roleManager.Roles.Select(r => r.Name).ToListAsync();

            var model = new Account
            {
                Id = user.Id,
                Email = user.Email ??"",
                Name = user.Name ?? "", // Adjust based on your implementation
                Role = userRoles.FirstOrDefault() ?? "User"
            };

            ViewBag.Roles = roles;
            return View(PATH + "EditRole.cshtml", new Account
            {
                Id = user.Id,
                Email = user.Email ?? string.Empty,
                Role = userRoles.FirstOrDefault() ?? "User"
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditRole(Account model)
        {
            /*if (!ModelState.IsValid)
            {
                ViewBag.Roles = await _roleManager.Roles.Select(r => r.Name).ToListAsync();
                return View(PATH + "EditRole.cshtml",model);
            }

            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null) return NotFound();

            // Kiểm tra nếu user có role Admin
            var userRoles = await _userManager.GetRolesAsync(user);
            if (userRoles.Contains("Admin"))
            {
                TempData["ErrorMessage"] = "Bạn không thể thay đổi thông tin của tài khoản Admin.";
                return RedirectToAction("Index", "Account", new { area = "Admin" });
            }

            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser != null && currentUser.Id == model.Id)
            {
                TempData["ErrorMessage"] = "Bạn không thể thay đổi thông tin của chính mình.";
                return RedirectToAction(PATH+"Index.cshtml");
            }

            // Update FullName (assuming IdentityUser has this property)
            user.Name = model.Name; 

            // Update Password if provided
            if (!string.IsNullOrEmpty(model.Password))
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var result = await _userManager.ResetPasswordAsync(user, token, model.Password);
                if (!result.Succeeded)
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                    ViewBag.Roles = await _roleManager.Roles.Select(r => r.Name).ToListAsync();
                    return View(PATH + "EditRole.cshtml",model);
                }
            }

            // Update Role
            *//*var userRoles = await _userManager.GetRolesAsync(user);*//*
            await _userManager.RemoveFromRolesAsync(user, userRoles);
            await _userManager.AddToRoleAsync(user, model.Role);

            // Update the user in the database (for FullName)
            await _userManager.UpdateAsync(user);

            // Invalidate security stamp to force logout on other devices
            await _userManager.UpdateSecurityStampAsync(user);

            TempData["SuccessMessage"] = "Cập nhật thông tin tài khoản thành công!";

            return RedirectToAction("Index", "Account");*/
            // Xác thực tùy chỉnh: Nếu Mật khẩu được cung cấp, Xác nhận mật khẩu phải khớp
            if (!string.IsNullOrEmpty(model.Password) && model.Password != model.ConfirmPassword)
            {
                ModelState.AddModelError("ConfirmPassword", "Trường Xác nhận mật khẩu phải khớp với Mật khẩu.");
            }

            // Xóa xác thực ModelState cho Tên người dùng, Mật khẩu và Xác nhận mật khẩu để biến chúng thành tùy chọn
            ModelState.Remove("Name");
            ModelState.Remove("Password");
            ModelState.Remove("ConfirmPassword");

            if (!ModelState.IsValid)
            {
                ViewBag.Roles = await _roleManager.Roles.Select(r => r.Name).ToListAsync();
                return View(PATH + "EditRole.cshtml", model);
            }

            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null) return NotFound();

            // Kiểm tra nếu người dùng có vai trò Admin
            var userRoles = await _userManager.GetRolesAsync(user);
            if (userRoles.Contains("Admin"))
            {
                TempData["ErrorMessage"] = "Bạn không thể thay đổi thông tin của tài khoản Admin.";
                return RedirectToAction("Index", "Account", new { area = "Admin" });
            }

            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser != null && currentUser.Id == model.Id)
            {
                TempData["ErrorMessage"] = "Bạn không thể thay đổi thông tin của chính mình.";
                return RedirectToAction(PATH + "Index.cshtml");
            }

            // Cập nhật Tên người dùng nếu được cung cấp
            if (!string.IsNullOrEmpty(model.Name))
            {
                user.Name = model.Name;
            }

            // Cập nhật Mật khẩu nếu được cung cấp
            if (!string.IsNullOrEmpty(model.Password))
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var result = await _userManager.ResetPasswordAsync(user, token, model.Password);
                if (!result.Succeeded)
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                    ViewBag.Roles = await _roleManager.Roles.Select(r => r.Name).ToListAsync();
                    return View(PATH + "EditRole.cshtml", model);
                }
            }

            // Cập nhật Vai trò
            await _userManager.RemoveFromRolesAsync(user, userRoles);
            await _userManager.AddToRoleAsync(user, model.Role);

            // Cập nhật người dùng trong cơ sở dữ liệu (cho Tên người dùng)
            await _userManager.UpdateAsync(user);

            // Vô hiệu hóa dấu bảo mật để buộc đăng xuất trên các thiết bị khác
            await _userManager.UpdateSecurityStampAsync(user);

            TempData["SuccessMessage"] = "Cập nhật thông tin tài khoản thành công!";

            return RedirectToAction("Index", "Account");
        }
    }
}
