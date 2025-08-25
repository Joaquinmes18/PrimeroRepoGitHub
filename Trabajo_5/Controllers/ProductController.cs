using Microsoft.AspNetCore.Mvc;
namespace Trabajo_5.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private static readonly List<Product> products = new()
        {

            new Product { Id = 1, Name ="Pringles" },
            new Product { Id = 2, Name ="Coca cola" }
        };
        public ActionResult<Product> GetById(int Id) {
            var product = products.FirstOrDefault(p => p.Id == Id);
            return product is null ? NotFound() : product;
        }
        [HttpPost]
        public ActionResult<Product> Create([FromBody] Product product)
        {
            products.Add(product);
            return product;
        }
    }
}
