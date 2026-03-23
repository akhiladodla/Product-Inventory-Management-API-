using Microsoft.AspNetCore.Mvc;
using ProductInventoryApi.Data;
using ProductInventoryApi.Models;

namespace ProductInventoryApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.Products.ToList());
        }
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null)
                return NotFound();

            return Ok(product);
        }
        [HttpPost]
        public IActionResult Add(Product product)
        {
            _context.Products.Add(product);
            _context.SaveChanges();

            return Ok(product);
        }
        [HttpPut("{id}")]
        public IActionResult Update(int id, Product updated)
        {
            var product = _context.Products.Find(id);
            if (product == null)
                return NotFound();

            product.Name = updated.Name;
            product.Category = updated.Category;
            product.Price = updated.Price;
            product.StockQuantity = updated.StockQuantity;

            _context.SaveChanges();

            return Ok(product);
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null)
                return NotFound();

            _context.Products.Remove(product);
            _context.SaveChanges();

            return Ok("Deleted");
        }
        [HttpGet("category/{category}")]
        public IActionResult GetByCategory(string category)
        {
            var products = _context.Products
                .Where(p => p.Category == category)
                .ToList();

            return Ok(products);
        }
        [HttpGet("sort")]
        public IActionResult SortByPrice(string order = "asc")
        {
            var products = order.ToLower() == "desc"
                ? _context.Products.OrderByDescending(p => p.Price).ToList()
                : _context.Products.OrderBy(p => p.Price).ToList();

            return Ok(products);
        }
        [HttpGet("outofstock")]
        public IActionResult GetOutOfStock()
        {
            var products = _context.Products
                .Where(p => p.StockQuantity == 0)
                .ToList();

            return Ok(products);
        }
    }
}
