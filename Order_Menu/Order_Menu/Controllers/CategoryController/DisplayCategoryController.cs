using Microsoft.AspNetCore.Mvc;
using Order_Menu.Repositories.Interfaces.ICategoryRepository;

namespace Order_Menu.Controllers.CategoryController
{
    public class DisplayCategoryController : Controller
    {
        private readonly ICategoryGetByIdAsync _category;
        private const string PATH = "~/Views/Category/";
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
