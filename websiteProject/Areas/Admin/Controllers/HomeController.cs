using Extention_img;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using websiteProject.Models;

namespace websiteProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "admin,owner")]
    public class HomeController : Controller
    {
        private readonly AppDbContext _Db;
        private readonly img_Services _img_Service;

        public HomeController(AppDbContext db, img_Services imgServices)
        {
            _Db = db;
            _img_Service = imgServices;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? name, int? Dep_Id)
        {
            ViewBag.Dep = new SelectList(_Db.Departments, "Dep_Id", "Department_Name", Dep_Id);

            var query = _Db.Employees
                .Include(e => e.Department)
                .Include(e => e.Gender)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
            {
                query = query.Where(e => e.Full_Name.Contains(name));
            }

            if (Dep_Id.HasValue)
            {
                query = query.Where(e => e.Dep_Id == Dep_Id.Value);
            }

            var model = await query.ToListAsync();

            ViewBag.TotalEmployees = await _Db.Employees.CountAsync();
            ViewBag.ActiveEmployees = await _Db.Employees.CountAsync(e => e.Is_Active);
            ViewBag.InactiveEmployees = await _Db.Employees.CountAsync(e => !e.Is_Active);
            ViewBag.TotalDepartments = await _Db.Departments.CountAsync();

            return View(model);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Dep = new SelectList(_Db.Departments, "Dep_Id", "Department_Name");
            ViewBag.gender = new SelectList(_Db.gender, "Gender_ID", "Gender_Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Employee model, IFormFile? Image_Name)
        {
            if (ModelState.IsValid)
            {
                model.Image_Name = _img_Service.Upload_Image(Image_Name);
                _Db.Employees.Add(model);
                await _Db.SaveChangesAsync();
                TempData["SuccessMessage"] = "Employee added successfully.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Dep = new SelectList(_Db.Departments, "Dep_Id", "Department_Name", model.Dep_Id);
            ViewBag.gender = new SelectList(_Db.gender, "Gender_ID", "Gender_Name", model.Gender_Id);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var result = await _Db.Employees.FindAsync(id);
            if (result == null)
            {
                return NotFound();
            }

            ViewBag.Dep = new SelectList(_Db.Departments, "Dep_Id", "Department_Name", result.Dep_Id);
            ViewBag.gender = new SelectList(_Db.gender, "Gender_ID", "Gender_Name", result.Gender_Id);

            return View(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Employee model, IFormFile? Image_Name)
        {
            if (ModelState.IsValid)
            {
                var result = await _Db.Employees.FindAsync(model.Employee_ID);
                if (result == null)
                {
                    return NotFound();
                }

                result.Full_Name = model.Full_Name;
                result.Salary = model.Salary;
                result.Phone = model.Phone;
                result.Email = model.Email;
                result.HireDate = model.HireDate;
                result.Dep_Id = model.Dep_Id;
                result.Is_Active = model.Is_Active;
                result.Gender_Id = model.Gender_Id;
                result.info = model.info;

                if (Image_Name != null && Image_Name.Length > 0)
                {
                    if (!string.IsNullOrEmpty(result.Image_Name))
                    {
                        var oldPath = Path.Combine(_img_Service.DesktopPath, result.Image_Name);
                        if (System.IO.File.Exists(oldPath))
                        {
                            System.IO.File.Delete(oldPath);
                        }
                    }

                    result.Image_Name = _img_Service.Upload_Image(Image_Name);
                }

                _Db.Update(result);
                await _Db.SaveChangesAsync();
                TempData["SuccessMessage"] = "Employee updated successfully.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Dep = new SelectList(_Db.Departments, "Dep_Id", "Department_Name", model.Dep_Id);
            ViewBag.gender = new SelectList(_Db.gender, "Gender_ID", "Gender_Name", model.Gender_Id);

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _Db.Employees
                .Include(x => x.Department)
                .Include(e => e.Gender)
                .FirstOrDefaultAsync(x => x.Employee_ID == id);

            if (result == null)
            {
                return NotFound();
            }

            return View(result);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirm_Delete(int id)
        {
            var result = await _Db.Employees.FindAsync(id);
            if (result == null)
            {
                return NotFound();
            }

            _Db.Employees.Remove(result);
            await _Db.SaveChangesAsync();

            TempData["SuccessMessage"] = "Employee deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}