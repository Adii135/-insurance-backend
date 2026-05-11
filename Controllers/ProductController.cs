using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using InsurancePOC.API.Models;

namespace InsurancePOC.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProductController : ControllerBase
    {
        private static List<Product> products = new List<Product>
        {
            new Product { Id = 1, Name = "Health Insurance" },
            new Product { Id = 2, Name = "Auto Insurance" }
        };

        [HttpGet]
        public IActionResult GetProducts() => Ok(products);

        [HttpPost]
        public IActionResult AddProduct(Product product)
        {
            product.Id = products.Count + 1;
            products.Add(product);
            return Ok(product);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            var p = products.FirstOrDefault(x => x.Id == id);
            if (p == null) return NotFound();

            products.Remove(p);
            return Ok();
        }
    }
}