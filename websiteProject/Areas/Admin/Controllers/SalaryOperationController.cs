using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using websiteProject.Models;

namespace websiteProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "admin")]

    public class SalaryOperationController : Controller
    {

        private readonly AppDbContext _db;

        public SalaryOperationController(AppDbContext db)
        {
            _db = db;

        }

        private void LoadEmployee()
        {
            ViewBag.Employees = new SelectList(
                _db.Employees.Where(e => e.Is_Active == true),
                "Employee_ID",
                "Full_Name"
            );
        }
        [HttpGet]
        public IActionResult Create()
        {
            LoadEmployee();
            return View(new EmployeeSalaryOperationVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Preview(EmployeeSalaryOperationVM VM)
        {
            if (VM.Employee_ID <= 0)
            {
                ModelState.AddModelError("Employee_ID", "Please Select Employee");
                LoadEmployee();
                return View("Create", VM);
            }

            var emp = _db.Employees
                         .FirstOrDefault(e => e.Employee_ID == VM.Employee_ID);

            if (emp == null)
            {
                ModelState.AddModelError("", "The Employee was not Found");
                LoadEmployee();
                return View("Create", VM);
            }

            VM.Employee_Name = emp.Full_Name;
            VM.Current_Salary = emp.Salary ?? 0;

            // مهم جداً عشان يرجع يحدد الموظف المختار
            ModelState.Clear();

            LoadEmployee();
            return View("Create", VM);
        }

        [HttpPost]
        public IActionResult Confirm(EmployeeSalaryOperationVM VM)
        {
             if (VM.Employee_ID <= 0)
            {
                return RedirectToAction("index", "home");
            }
            var emp = _db.Employees
                       .FirstOrDefault(e => e.Employee_ID == VM.Employee_ID);

            if (emp == null)
            {
                return RedirectToAction("index", "home");

            }
            emp.Salary=VM.FinalSalary;
            _db.SaveChanges ();
            return RedirectToAction("index", "home");

        }
    }
}
