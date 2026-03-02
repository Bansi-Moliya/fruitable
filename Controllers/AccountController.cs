using Microsoft.AspNetCore.Mvc;
using fruitables.Models;

namespace fruitables.Controllers
{
    public class AccountController : Controller
    {
        // ================= LOGIN =================

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(LoginModel model)
        {
            if (ModelState.IsValid)
            {
                // Admin Login
                if (model.Email == "admin@gmail.com" && model.Password == "123456")
                {
                    return RedirectToAction("Dashboard", "Admin");
                }

                // Normal User Login
                if (model.Email == "user@gmail.com" && model.Password == "123456")
                {
                    return RedirectToAction("Index", "Home");
                }

                ModelState.AddModelError("", "Invalid Email or Password");
            }

            return View(model);
        }
    }
}