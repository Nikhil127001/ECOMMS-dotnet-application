using ECOOMS.DATA;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECOOMS.Areas.Customer.Controllers
{
    [AllowAnonymous]
    [Area("Customer")]
    public class ProductController : Controller
    {
        private readonly ProductRepository _db;

        public ProductController(ProductRepository db)
        {
            _db = db;
        }

        public IActionResult GetProducts()
        {
            var products = _db.GetProducts();
            return View(products);
        }

        [HttpGet]
        public IActionResult ProductDetails(int? id )
        {
            var product  = _db.GetProductById(id);
            return View(product);
        }

        public IActionResult OrderDetails(int id)
        {
            var product = _db.GetProductById(id);

            if (product == null)
                return NotFound();

            return View(product);
        }
    }
}
