using Microsoft.AspNetCore.Mvc;
using CoffeeCompany.Models;

namespace CoffeeCompany.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Products()
        {
            var products = new List<Product>
            {
                new Product { Id = 1, Name = "Ethiopian Yirgacheffe", Price = 18.99m, Description = "Floral and citrus notes with a smooth finish", ImageUrl = "/images/ethiopian.jpg" },
                new Product { Id = 2, Name = "Colombian Supremo", Price = 16.99m, Description = "Rich, full-bodied with caramel sweetness", ImageUrl = "/images/colombian.jpg" },
                new Product { Id = 3, Name = "Sumatra Mandheling", Price = 17.99m, Description = "Earthy and bold with low acidity", ImageUrl = "/images/sumatra.jpg" },
                new Product { Id = 4, Name = "Guatemala Antigua", Price = 19.99m, Description = "Chocolate and spice with bright acidity", ImageUrl = "/images/guatemala.jpg" }
            };
            return View(products);
        }

        public IActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Contact(ContactForm form)
        {
            // Front-end only - no actual processing
            ViewBag.Message = "Thank you for your message! We'll get back to you soon.";
            return View();
        }
    }
}