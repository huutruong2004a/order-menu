using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Order_Menu.Models;
using Order_Menu.Repositories.Interfaces.ICategoryRepository;

namespace Order_Menu.Areas.Admin.Controllers.CategoryController
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Manager)]

    public class DisplayCategoryController : Controller
    {
        private readonly ICategoryGetByIdAsync _category;
        private const string PATH = "~/Areas/Admin/Views/Category/";
        public DisplayCategoryController(ICategoryGetByIdAsync categoryAddAsync)
        {
            _category = categoryAddAsync;
        }
        public async Task<IActionResult> Display(int id)
        {
            var category = await _category.GetByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(PATH+"Display.cshtml", category);
        }
    }
}
