using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using websiteProject.Models;

namespace websiteProject.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _Db;

        public HomeController(AppDbContext Db)
        {
            _Db = Db;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var employees = await _Db.Employees
                .Include(e => e.Department)
                .ToListAsync();

            ViewBag.TotalEmployees = employees.Count;
            ViewBag.TotalDepartments = await _Db.Departments.CountAsync();
            ViewBag.ActiveEmployees = employees.Count(e => e.Is_Active);
            ViewBag.InactiveEmployees = employees.Count(e => !e.Is_Active);

            return View(employees);
        }

        [HttpGet]
        public IActionResult About()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Contact()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        [HttpGet]
       
        public IActionResult NotFoundPage()
        {
            return View("NotFound");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}