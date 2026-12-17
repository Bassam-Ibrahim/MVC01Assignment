using Microsoft.AspNetCore.Mvc;
using MVC01Assignment.Models;


namespace MVC01Assignment.Controllers

{
    //[Route("shop/Product")]
    public class ProductController : Controller
    {
        public IActionResult Search([FromQuery] Container con) {
            return Json(con);

        }
        public IActionResult Index()
        {
            return View();
        }
        public string GetString()
        {
            return "Hello";
        }
        public JsonResult GetProducts()
        {
            return Json(new[]
                {
                    new Product { Id = 1, name = "Product 1", Quantity = 10 },
                    new Product { Id = 2, name = "Product 2", Quantity = 20 },
                    new Product { Id = 3, name = "Product 3", Quantity = 30 }
                });
        }
        [HttpGet("byid/{id:int}")]
        public IActionResult GetProductById(int id) {

            if (id < 0) {

                return BadRequest();
            }
            if (id > 10)
            {

                return NotFound();

            }
            else {

                return Ok(new Product() { Id = 10, name = "Laptop", Quantity = 5 });
            }
        
        
        
        }
    }
}
