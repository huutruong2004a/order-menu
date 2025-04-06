using Microsoft.AspNetCore.Mvc;
using Order_Menu.Repositories.Interfaces.ICategoryRepository;
using Order_Menu.Models;
using Microsoft.AspNetCore.Authorization;

namespace Order_Menu.Areas.Admin.Controllers.CategoryController
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Manager)]
    
    public class AddCategoryController: Controller
    {

        private readonly ICategoryAddAsync _category;
        public AddCategoryController(ICategoryAddAsync categoryAddAsync)
        {
            _category = categoryAddAsync;
        }
        public IActionResult Add()
        {
            return View("~/Areas/Admin/Views/Category/Add.cshtml");
        }

        [HttpPost]
        public async Task<IActionResult> Add(Category category)
        {
            if (ModelState.IsValid)
            {
                await _category.AddAsync(category);
                return RedirectToAction("Index", "Category");
            }
            return View("~/Areas/Admin/Views/Category/Add.cshtml", category);
        }
    }
}
