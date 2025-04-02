using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Order_Menu.Models;
using Order_Menu.Repositories.Interfaces.ICategoryRepository;
using Order_Menu.Repositories.Interfaces.TableRepository;
using System.IO;

namespace Order_Menu.Areas.Admin.Controllers.TableController
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class DeleteTableController : Controller
    {
        private readonly IDeleteAsyncTable _delete;
        private readonly IGetByIdAsyncTable _GetID;
        private const string PATH = "~/Areas/Admin/Views/Table/";

        public DeleteTableController(IDeleteAsyncTable deleteAsync, IGetByIdAsyncTable getID)
        {
            _delete = deleteAsync;
            _GetID = getID;
        }
        public async Task<IActionResult> Delete(int id)
        {
            var table = await _GetID.GetByIdAsync(id);
            if (table == null)
            {
                return NotFound();
            }
            return View(PATH + "Delete.cshtml", table);
        }

        [HttpPost, ActionName("DeleteConfirmed")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var table = await _GetID.GetByIdAsync(id);
            if (table != null)
            {
                await _delete.DeleteAsync(id);
            }
            return RedirectToAction("Index", "Table");
        }
    }
}
