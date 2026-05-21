using Microsoft.AspNetCore.Mvc;

namespace Lab_07.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
