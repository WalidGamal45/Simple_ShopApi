using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using ShopApi.Data;
using ShopApi.Dtos;
using ShopApi.Models;

namespace ShopApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductController(AppDbContext context)
        {
            _context = context;
        }
        // get all records 
        [HttpGet]
        public IActionResult GetAll()
        {
            var pros = _context.Products.ToList();
            return Ok(pros);
        }
        // get record by id 
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var pro = _context.Products.Find(id);
            if (pro == null) { return NotFound(); }
            return Ok(pro);

        }
        [HttpPost]
        public IActionResult AddProduct(ProductDto product)
        {
            var pro = new Product()
            {
                Name = product.Name,
                Price = product.Price,
            };
            if (product != null)
            {
                _context.Products.Add(pro);
                _context.SaveChanges();
                return CreatedAtAction(nameof(GetById), new { id = pro.Id }, pro);

            }
            return BadRequest();
        }
        [HttpPut("{id}")]
        public IActionResult UpdateProduct(ProductDto product, int id)
        {
            var pro = _context.Products.FirstOrDefault(p => p.Id == id);
            if (pro == null) { return NotFound(); }
            ;
            pro.Name = product.Name;
            pro.Price = product.Price;
            _context.SaveChanges();
            return Ok("the record is Edit");

        }
        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            var pro = _context.Products.Find(id);
            if (pro == null) { return NotFound(); ; }
            _context.Products.Remove(pro);
            _context.SaveChanges();
            return Ok("the record is deleted");
        }
    }
}
