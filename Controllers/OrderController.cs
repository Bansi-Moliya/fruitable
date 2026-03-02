using fruitable.Models;
using Microsoft.AspNetCore.Mvc;


namespace YourProjectName.Controllers
{
    public class OrderController : Controller
    {
        public IActionResult Orders()
        {
            // Static Order List (Temporary)
            var orders = new List<Product>
            {
                new Product { Id = 1, Name = "Fresh Apple", Price = 120, Image = "/images/apple1.jpg" },
                new Product { Id = 2, Name = "Banana", Price = 80, Image = "/images/banana1.jpg" }
            };

            return View(orders);
        }
    }
}