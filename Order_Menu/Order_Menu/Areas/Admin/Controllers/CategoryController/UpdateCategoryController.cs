using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Order_Menu.Models;
using Order_Menu.Repositories.Interfaces.ICategoryRepository;

namespace Order_Menu.Areas.Admin.Controllers.CategoryController
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Manager)]
    public class UpdateCategoryController:Controller
    {
        private readonly ICategoryUpdateAsync _category;
        private readonly ICategoryGetByIdAsync _GetID;
        public UpdateCategoryController(ICategoryUpdateAsync categoryAddAsync, ICategoryGetByIdAsync getID)
        {
            _category = categoryAddAsync;
            _GetID = getID;
        }
        public async Task<IActionResult> Update(int id)
        {
            var category = await _GetID.GetByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            return View("~/Areas/Admin/Views/Category/Update.cshtml", category);
        }

        [HttpPost]
        public async Task<IActionResult> Update(int id, [Bind("Id, Name")] Category category)
        {
            if (id != category.Id)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                await _category.UpdateAsync(category);
                return RedirectToAction("Index", "Category");
            }
            return View("~/Views/Category/Update.cshtml",category);
        }
    }
}
