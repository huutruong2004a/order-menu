using System.Text; // Add this line

// Other using directives
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Order_Menu.Models;

namespace Order_Menu.Areas.Admin.Controllers.AccountController
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class CreateAccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private const string PATH = "~/Areas/Admin/Views/Account/";

        public CreateAccountController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // Hiển thị form tạo tài khoản
        public async Task<IActionResult> Create()
        {
            var roles = await _roleManager.Roles.ToListAsync();
            ViewBag.Roles = new SelectList(roles, "Name", "Name");
            return View(PATH + "Create.cshtml", new Account());
        }

        [HttpPost]
        public async Task<IActionResult> Create(Account model)
        {

            // Kiểm tra ModelState trước
            if (!ModelState.IsValid)
            {
                var roles = await _roleManager.Roles.ToListAsync();
                ViewBag.Roles = new SelectList(roles, "Name", "Name");
                return View(PATH + "Create.cshtml", model);
            }

            var existingUser = await _userManager.FindByEmailAsync(model.Email);
            if (existingUser != null)
            {
                ModelState.AddModelError("", "Email này đã tồn tại!");
                var roles = await _roleManager.Roles.ToListAsync();
                ViewBag.Roles = new SelectList(roles, "Name", "Name");
                return View(PATH + "Create.cshtml", model);
            }

            var user = new ApplicationUser
            {
                Id = model.Id,
                Name = model.Name,
                UserName = model.Email,
                Email = model.Email
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                if (!string.IsNullOrEmpty(model.Role) && await _roleManager.RoleExistsAsync(model.Role))
                {
                    var roleResult = await _userManager.AddToRoleAsync(user, model.Role);
                    if (!roleResult.Succeeded)
                    {
                        ModelState.AddModelError("", "Lỗi khi gán quyền!");
                        var roles = await _roleManager.Roles.ToListAsync();
                        ViewBag.Roles = new SelectList(roles, "Name", "Name");
                        return View(PATH + "Create.cshtml", model);
                    }
                }

                TempData["SuccessMessage"] = "Tạo tài khoản thành công!";
                return RedirectToAction("Index", "Account");
            }
            else
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
                var roles = await _roleManager.Roles.ToListAsync();
                ViewBag.Roles = new SelectList(roles, "Name", "Name");
                return View(PATH + "Create.cshtml", model);
            }

        }
    }
}
