using Microsoft.AspNetCore.Mvc;

namespace websiteProject.Areas.Suplliers.Controllers
{
    [Area("Suplliers")]
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
