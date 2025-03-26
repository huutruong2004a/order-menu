using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Order_Menu.Models;

namespace Order_Menu.Areas.Admin.Controllers.AccountController
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class AccountCreateController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private const string PATH = "~/Areas/Admin/Views/Account/";
        public AccountCreateController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }
        // Hiển thị form tạo tài khoản
        public async Task<IActionResult> Create()
        {
            var roles = await Task.Run(() => _roleManager.Roles.ToList());
            ViewBag.Roles = new SelectList(roles, "Name", "Name"); // Gửi danh sách Role qua View
            return View(PATH+"Create.cshtml");
        }

        // Xử lý tạo tài khoản
        [HttpPost]
        public async Task<IActionResult> Create(Account model)
        {
            if (ModelState.IsValid)
            {
                // Kiểm tra email đã tồn tại chưa
                var existingUser = await _userManager.FindByEmailAsync(model.Email);
                if (existingUser != null)
                {
                    ModelState.AddModelError("", "Email này đã tồn tại!");
                    return View(model);
                }

                // Tạo user mới
                var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email
                };

                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    // Gán quyền cho user
                    if (!string.IsNullOrEmpty(model.Role) && await _roleManager.RoleExistsAsync(model.Role))
                    {
                        var roleResult = await _userManager.AddToRoleAsync(user, model.Role);
                        if (!roleResult.Succeeded)
                        {
                            ModelState.AddModelError("", "Lỗi khi gán quyền!");
                            return View(model);
                        }
                    }

                    // Chuyển hướng về danh sách tài khoản
                    return RedirectToAction("Index");
                }
                else
                {
                    // Hiển thị lỗi nếu có
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                }
            }

            // Nếu lỗi, load lại danh sách Role
            ViewBag.Roles = new SelectList(_roleManager.Roles, "Name", "Name");
            return View(PATH+"Create.cshtml",model);
        }
    }
}
