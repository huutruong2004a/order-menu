using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Order_Menu.Models;
using Order_Menu.Repositories.Interfaces.ICategoryRepository;

namespace Order_Menu.Areas.Admin.Controllers.CategoryController
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Manager)]

    public class DeleteCategoryController :Controller
    {
        private readonly ICategoryDeleteAsync _category;
        private readonly ICategoryGetByIdAsync _GetID;
        private const string PATH = "~/Areas/Admin/Views/Category/";

        public DeleteCategoryController(ICategoryDeleteAsync categoryAddAsync, ICategoryGetByIdAsync getID)
        {
            _category = categoryAddAsync ;
            _GetID = getID  ;
        }
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _GetID.GetByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(PATH + "Delete.cshtml", category);
        }

        [HttpPost, ActionName("DeleteConfirmed")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var category = await _GetID.GetByIdAsync(id);
            if (category != null)
            {
               await _category.DeleteAsync(id);
            }
            return RedirectToAction("Index", "category");
        }
    }
}
