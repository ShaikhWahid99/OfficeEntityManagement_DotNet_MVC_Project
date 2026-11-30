using Microsoft.AspNetCore.Mvc;
using OfficeEntityManagement_DotNet_MVC_Project.Models;
using OfficeEntityManagement_DotNet_MVC_Project.Services;

namespace OfficeEntityManagement_DotNet_MVC_Project.Controllers
{
    public class EmployeeController : Controller
    {
        public IActionResult Index()
        {
            List<Employee> employees = new List<Employee>();

            try
            {
                EmployeeService service = new EmployeeService();
                employees = service.FetchEmployees();
                PopulateDropdowns(service);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Could not load employee records: " + ex.Message;
                SetEmptyDropdowns();
            }

            return View(employees);
        }

        [HttpPost]
        public IActionResult AddEmployee(Employee emp)
        {
            if (string.IsNullOrWhiteSpace(emp.Name))
            {
                TempData["ErrorMessage"] = "Employee Name is required.";
                return RedirectToAction("Index");
            }

            try
            {
                EmployeeService service = new EmployeeService();
                bool isAdded = service.AddEmployee(emp);

                if (isAdded)
                {
                    TempData["SuccessMessage"] = "Employee added successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to add employee.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error saving employee: " + ex.Message;
            }

            return RedirectToAction("Index");
        }

        private void PopulateDropdowns(EmployeeService service)
        {
            ViewBag.Managers = service.FetchManagers();
            ViewBag.Roles = service.FetchRoles();
            ViewBag.Departments = service.FetchDepartments();
            ViewBag.Designations = service.FetchDesignations();
        }

        private void SetEmptyDropdowns()
        {
            ViewBag.Managers = new List<Manager>();
            ViewBag.Roles = new List<Role>();
            ViewBag.Departments = new List<Department>();
            ViewBag.Designations = new List<Designation>();
        }
    }
}
