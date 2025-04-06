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
    public class DishAddController : Controller
    {
        private readonly IDishAdd _dishAdd;
        private readonly ApplicationDbContext _context;

        public DishAddController(IDishAdd dishAdd, ApplicationDbContext context)
        {
            _dishAdd = dishAdd;
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }      

        public IActionResult Add()
        {
            var categories = _context.Categories.ToList(); 
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
            return View("~/Areas/Admin/Views/Dish/DishAdd/Add.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(Dish dish, IFormFile imageFile)
        {
            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
                    var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(imageFile.FileName);
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(fileStream);
                    }

                    dish.ImageUrl = "/images/" + uniqueFileName;
                }

                await _dishAdd.AddAsync(dish);

                return RedirectToAction("Index", "DishIndex");
            }

            return View(dish);
        }
    }
}
