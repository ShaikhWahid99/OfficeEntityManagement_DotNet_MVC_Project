using Microsoft.AspNetCore.Mvc;
using OfficeEntityManagement_DotNet_MVC_Project.Models;
using OfficeEntityManagement_DotNet_MVC_Project.Services;

namespace OfficeEntityManagement_DotNet_MVC_Project.Controllers
{
    public class DesignationController : Controller
    {
        public IActionResult Index()
        {
            List<Designation> designations = new List<Designation>();

            try
            {
                DesignationService service = new DesignationService();
                designations = service.FetchDesignations();
                ViewBag.Departments = service.FetchDepartments();
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Could not load designation records: " + ex.Message;
                ViewBag.Departments = new List<Department>();
            }

            return View(designations);
        }

        [HttpPost]
        public IActionResult AddDesignation(Designation desig)
        {
            if (string.IsNullOrWhiteSpace(desig.DesignationName))
            {
                TempData["ErrorMessage"] = "Designation Name is required.";
                return RedirectToAction("Index");
            }

            try
            {
                DesignationService service = new DesignationService();
                bool isAdded = service.AddDesignation(desig);

                if (isAdded)
                    TempData["SuccessMessage"] = "Designation added successfully!";
                else
                    TempData["ErrorMessage"] = "Failed to add designation.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error saving designation: " + ex.Message;
            }

            return RedirectToAction("Index");
        }
    }
}
