using Microsoft.AspNetCore.Mvc;

namespace fruitables.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }
    }
}