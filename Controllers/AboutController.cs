using Microsoft.AspNetCore.Mvc;

namespace fruitable.Controllers
{
    public class AboutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}