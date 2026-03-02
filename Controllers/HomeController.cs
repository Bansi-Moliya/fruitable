using Microsoft.AspNetCore.Mvc;

namespace fruitables.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}