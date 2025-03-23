using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Order_Menu.Repositories.Implementations.CategoryRepository;

using Order_Menu.Repositories.Interfaces.ICategoryRepository;

namespace Order_Menu.Controllers.CategoryController
{
    public class IndexController: Controller
    {
        private readonly ICategoryGetAllAsync _category;
        public IndexController(ICategoryGetAllAsync categoryGetAllAsync)
        {
            _category = categoryGetAllAsync;
        }
        public async Task<IActionResult> Index()
        {
            var categories = await _category.GetAllAsync();
            return View("~/Views/Category/Index.cshtml",categories);
        }
    }
}
