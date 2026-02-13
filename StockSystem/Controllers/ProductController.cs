using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StockSystem.BDContaxt;
namespace StockSystem.Controllers
{
    [ApiController]
    [Route("[controller]/api")]
    public class ProductController : ControllerBase
    {
        AppDBContaxt _context;
        public ProductController(AppDBContaxt contaxt)
        {
            _context = contaxt;
        }
        [HttpGet]
        public IActionResult Get()
        {
            var products = _context.Products.ToList();
            return Ok(products);
        }
        [HttpGet("GetProducttById/{id}")]
        public IActionResult GetProducttById(Guid id)
        {
            var Baskets = _context.Products.Find(id);
            if (Baskets == null)
            {
                return NotFound();
            }
            return Ok(Baskets);
        }

        [HttpPost]
        public IActionResult Post([FromBody] ProductModel product)
        {
            product.ProductId = Guid.NewGuid();
            _context.Products.Add(product);
            _context.SaveChanges();
            return Ok(product);
        }
        [HttpPut]
        public IActionResult Put([FromBody] ProductModel product)
        {
            _context.Products.Update(product);
            _context.SaveChanges();
            return Ok(product);
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(Guid id)
        {
            var product = _context.Products.FirstOrDefault(p => p.ProductId == id);
            if (product == null)
            {
                return NotFound();
            }
            _context.Products.Remove(product);
            _context.SaveChanges();
            return Ok();
        }
        [HttpGet("GetBasketAll")]
        public IActionResult GetBasketAll()
        {
            var Baskets = _context.Basket.ToList();
            return Ok(Baskets);
        }
        [HttpGet("GetBasketByProductRelate/{id}")]
        public IActionResult GetBasketByProductRelate(string id)
        {
            var Baskets = _context.Basket.Where(e => e.ProductRelate == id);
            return Ok(Baskets);
        }
        [HttpGet("GetBasketById/{id}")]
        public IActionResult GetBasketById(Guid id)
        {
            var Baskets = _context.Basket.Where(e => e.ProductId == id);
            return Ok(Baskets);
        }
        [HttpPost("PostBasket")]
        public IActionResult PostBasket([FromBody] BasketModel product)
        {
            product.ProductId = Guid.NewGuid();
            _context.Basket.Add(product);
            _context.SaveChanges();
            return Ok(product);
        }
        [HttpPut("PutBasket")]
        public IActionResult PutBasket([FromBody] BasketModel product)
        {
            _context.Basket.Update(product);
            _context.SaveChanges();
            return Ok(product);
        }
        [HttpDelete("DeleteBasket/{id}")]
        public IActionResult DeleteBasket(Guid id)
        {
            var Basket = _context.Basket.FirstOrDefault(p => p.ProductId == id);
            if (Basket == null)
            {
                return NotFound();
            }
            _context.Basket.Remove(Basket);
            _context.SaveChanges();
            return Ok();
        }
    }
}
