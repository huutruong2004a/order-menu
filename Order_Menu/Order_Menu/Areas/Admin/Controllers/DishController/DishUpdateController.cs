using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Order_Menu.Models;
using Order_Menu.Repositories.Interfaces.DishRepository;
using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Order_Menu.Data;
using Microsoft.AspNetCore.Authorization;

namespace Order_Menu.Areas.Admin.Controllers.DishController
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Manager)]
    public class DishUpdateController : Controller
    {
        private readonly IDishUpdate _dishUpdate;
        private readonly ApplicationDbContext _context;
        private readonly IDishGetByIdAsync _dishGetByIdAsync;

        public DishUpdateController(IDishUpdate dishUpdate, ApplicationDbContext context, IDishGetByIdAsync dishGetByIdAsync)
        {
            _dishUpdate = dishUpdate;
            _context = context;
            _dishGetByIdAsync = dishGetByIdAsync;
        }

        public async Task<IActionResult> Update(int id)
        {
            var dish = await _dishGetByIdAsync.GetByIdAsync(id);
            if (dish == null) return NotFound();

            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name");
            return View("~/Areas/Admin/Views/Dish/DishUpdate/Update.cshtml", dish);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(Dish dish, IFormFile imageFile)
        {
            var existingDish = await _dishGetByIdAsync.GetByIdAsync(dish.Id);
            if (existingDish == null) return NotFound();

            // Cập nhật ảnh nếu có, giữ nguyên nếu không có ảnh mới
            if (imageFile != null && imageFile.Length > 0)
            {
                string uploadsFolder = Path.Combine("wwwroot/images");
                Directory.CreateDirectory(uploadsFolder); // Đảm bảo thư mục tồn tại

                string fileName = Guid.NewGuid() + Path.GetExtension(imageFile.FileName);
                string filePath = Path.Combine(uploadsFolder, fileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(fileStream);
                }

                dish.ImageUrl = "/images/" + fileName;
            }
            else
            {
                dish.ImageUrl = existingDish.ImageUrl ?? "không có hình";
            }

            await _dishUpdate.UpdateAsync(dish);
            return RedirectToAction("Index", "DishIndex");
        }
    }
}
