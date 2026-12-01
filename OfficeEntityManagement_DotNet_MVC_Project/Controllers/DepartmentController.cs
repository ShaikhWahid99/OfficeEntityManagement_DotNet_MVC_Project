using Microsoft.AspNetCore.Mvc;
using OfficeEntityManagement_DotNet_MVC_Project.Models;
using OfficeEntityManagement_DotNet_MVC_Project.Services;

namespace OfficeEntityManagement_DotNet_MVC_Project.Controllers
{
    public class DepartmentController : Controller
    {
        public IActionResult Index()
        {
            List<Department> departments = new List<Department>();

            try
            {
                DepartmentService service = new DepartmentService();
                departments = service.FetchDepartments();
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Could not load department records: " + ex.Message;
            }

            return View(departments);
        }

        [HttpPost]
        public IActionResult AddDepartment(Department dept)
        {
            if (string.IsNullOrWhiteSpace(dept.DepartmentName))
            {
                TempData["ErrorMessage"] = "Department Name is required.";
                return RedirectToAction("Index");
            }

            try
            {
                DepartmentService service = new DepartmentService();
                bool isAdded = service.AddDepartment(dept);

                if (isAdded)
                    TempData["SuccessMessage"] = "Department added successfully!";
                else
                    TempData["ErrorMessage"] = "Failed to add department.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error saving department: " + ex.Message;
            }

            return RedirectToAction("Index");
        }
    }
}
