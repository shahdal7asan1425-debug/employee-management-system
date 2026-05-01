using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using websiteProject.Models;

namespace websiteProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "admin,owner")]
    public class DepartmentController : Controller
    {
        private readonly AppDbContext _Db;

        public DepartmentController(AppDbContext db)
        {
            _Db = db;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var model = await _Db.Departments
                .Where(d => d.IA_Active)
                .OrderBy(d => d.Department_Name)
                .ToListAsync();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Department model)
        {
            if (!ModelState.IsValid)
            {
                var departments = await _Db.Departments
                    .Where(d => d.IA_Active)
                    .OrderBy(d => d.Department_Name)
                    .ToListAsync();

                return View("Index", departments);
            }

            model.IA_Active = true;

            await _Db.Departments.AddAsync(model);
            await _Db.SaveChangesAsync();

            TempData["SuccessMessage"] = "Department added successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Department model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Invalid department data.";
                return RedirectToAction(nameof(Index));
            }

            var data = await _Db.Departments.FindAsync(model.Dep_Id);
            if (data == null)
            {
                return NotFound();
            }

            data.Department_Name = model.Department_Name;
            await _Db.SaveChangesAsync();

            TempData["SuccessMessage"] = "Department updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var data = await _Db.Departments.FindAsync(id);
            if (data == null)
            {
                return NotFound();
            }

            data.IA_Active = false;
            await _Db.SaveChangesAsync();

            TempData["SuccessMessage"] = "Department deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}