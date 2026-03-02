using Microsoft.AspNetCore.Mvc;

namespace fruitables.Controllers
{
    public class CartController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}