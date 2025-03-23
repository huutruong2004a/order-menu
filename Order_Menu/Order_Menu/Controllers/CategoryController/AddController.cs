using Microsoft.AspNetCore.Mvc;
using Order_Menu.Repositories.Interfaces.ICategoryRepository;
using Order_Menu.Models;

namespace Order_Menu.Controllers.CategoryController
{
    public class AddController: Controller
    {
        private readonly ICategoryAddAsync _category;
        public AddController(ICategoryAddAsync categoryAddAsync)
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
                return RedirectToAction(nameof(Index));
            }
            return View("~/Views/Category/Add.cshtml", category);
        }
    }
}
