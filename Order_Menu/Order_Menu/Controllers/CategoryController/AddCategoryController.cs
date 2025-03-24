using Microsoft.AspNetCore.Mvc;
using Order_Menu.Repositories.Interfaces.ICategoryRepository;
using Order_Menu.Models;

namespace Order_Menu.Controllers.CategoryController
{
    public class AddCategoryController: Controller
    {
        private readonly ICategoryAddAsync _category;
        public AddCategoryController(ICategoryAddAsync categoryAddAsync)
        {
            _category = categoryAddAsync;
        }
        public IActionResult Add()
        {
            return View("~/Views/Category/Add.cshtml");
        }

        [HttpPost]
        public async Task<IActionResult> Add(Category category)
        {
            if (ModelState.IsValid)
            {
                await _category.AddAsync(category);
                return RedirectToAction("Index", "Category");
            }
            return View("~/Views/Category/Add.cshtml", category);
        }
    }
}
