using Microsoft.AspNetCore.Mvc;
using MyFirstASP.NET_App.Models;

namespace MyFirstASP.NET_App.Controllers
{
    public class ProductController : Controller
    {
        private readonly ILogger<ProductController> _logger;

        public ProductController(ILogger<ProductController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            _logger.LogInformation("Home Index action called.");

            var products = new List<Product>
            {
                new Product { Id = 1, Name = "Laptop", Price = 1200.50m },
                new Product { Id = 2, Name = "Phone", Price = 799.99m },
                new Product { Id = 3, Name = "Headphones", Price = 199.99m }
            };

            _logger.LogInformation("Loaded {Count} products", products.Count);

            return View(products);
        }
    }
}
