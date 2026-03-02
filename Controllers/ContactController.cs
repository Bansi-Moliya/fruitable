using Microsoft.AspNetCore.Mvc;

namespace fruitable.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}