using Microsoft.AspNetCore.Mvc;

namespace fruitables.Controllers
{
    public class ShopController : Controller
    {
        private static List<dynamic> products = new List<dynamic>
    {
        new { Id = 1, Image = "/images/apple1.jpg", Name="Fresh Apple", Price=120 },
        new { Id = 2, Image = "/images/banana1.jpg", Name="Banana", Price=60 },
        new { Id = 3, Image = "/images/mango1.jpg", Name="Mango", Price=150 },
        new { Id = 4, Image = "/images/orange1.jpg", Name="Orange", Price=80 },
        new { Id = 5, Image = "/images/pineapple1.jpg", Name="Pineapple", Price=90 },
        new { Id = 6, Image = "/images/strawberry1.jpg", Name="Strawberry", Price=200 }
    };

        public IActionResult Index()
        {
            return View(products);
        }

        public IActionResult Details(int id)
        {
            var product = products.FirstOrDefault(x => x.Id == id);
            return View(product);
        }
    }
}