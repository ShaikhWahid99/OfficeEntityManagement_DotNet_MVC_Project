using Microsoft.AspNetCore.Mvc;
using OfficeEntityManagement_DotNet_MVC_Project.Models;
using OfficeEntityManagement_DotNet_MVC_Project.Services;

namespace OfficeEntityManagement_DotNet_MVC_Project.Controllers
{
    public class RoleController : Controller
    {
        public IActionResult Index()
        {
            List<Role> roles = new List<Role>();

            try
            {
                RoleService service = new RoleService();
                roles = service.FetchRoles();
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Could not load role records: " + ex.Message;
            }

            return View(roles);
        }

        [HttpPost]
        public IActionResult AddRole(Role role)
        {
            if (string.IsNullOrWhiteSpace(role.RoleName))
            {
                TempData["ErrorMessage"] = "Role Name is required.";
                return RedirectToAction("Index");
            }

            try
            {
                RoleService service = new RoleService();
                bool isAdded = service.AddRole(role);

                if (isAdded)
                    TempData["SuccessMessage"] = "Role added successfully!";
                else
                    TempData["ErrorMessage"] = "Failed to add role.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error saving role: " + ex.Message;
            }

            return RedirectToAction("Index");
        }
    }
}
