using ECOOMS.DATA;
using ECOOMS.Models;
using ECOOMS.Models.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using static NuGet.Packaging.PackagingConstants;

namespace ECOOMS.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class OrderController : Controller
    {
        private readonly OrderRepository _db;


        public OrderController(OrderRepository db) {
            _db = db;
        }

        public IActionResult Index()
        {
            return View();
        }

        public JsonResult GetCountries()
        {
            var Countries = _db.GetCountries().ToList();
            return Json(Countries);
        }

        public JsonResult GetStates(int CountryId)
        {
            var States = _db.GetStates(CountryId).ToList();
            return Json(States);
        }

        public JsonResult GetCities(int CountryId, int StateId)
        {
            var States = _db.GetCities(CountryId, StateId).ToList();
            return Json(States);
        }

        [Authorize(Roles = "user")]
        [HttpPost]
        public IActionResult PlaceOrder(Orders o)
        {
            o.OrderDate = DateTime.Now;
            if (ModelState.IsValid)
            {
                int OrderId = _db.CreateOrder(o);
                return Json(new { success = true, orderId = OrderId });
            }
            return Json(new { success = false, error = "something went wrong" });
        }

        [Authorize(Roles = "user")]
        [HttpGet]
        public IActionResult MyOrders()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            Console.WriteLine(userId);
            if (userId != null)
            {
                var orders = _db.GetUserOrders(Convert.ToInt32(userId)).FindAll(x => x.ApprovalStatus == "Pending");

                if (orders == null)
                {
                    throw new Exception("Error getting orders");
                }
                else
                {
                    return View(orders);
                }
            }
            return NotFound();
        }

        [Authorize(Roles = "user")]
        [HttpGet]
        public IActionResult OrderHistory()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null) return Unauthorized();

            var orders = _db.GetUserOrders(Convert.ToInt32(userId))
                            .FindAll(x => x.ApprovalStatus != "Pending");

            return orders == null ? NotFound() : View(orders);
        }

        [Authorize(Roles = "user")]
        [HttpGet]
        public IActionResult OrderConfirmation(int orderId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            int UserId = Convert.ToInt32(userId);
            var order = _db.GetOrderConfirmation(UserId, orderId);

            if (order == null) { 
            return NotFound();
        }

            return View( order);
        }

        [Authorize(Roles = "user")]
        [HttpPost]
        public bool UpdateUserOrder([FromBody] UserOrderUpdateDTO Order)
        {
            if (Order == null)
            {
                return false;
            }
            bool updated = _db.UpdateOrder(Order);

            if (updated)
            {
                return true;
            }
            else
            {
                Console.WriteLine("something went wrong, db order not updated");
                return false;

            }
        }

        [Authorize(Roles = "user")]
        [HttpPost]
        public bool DeleteUserOrder(int OrderId)
        {
            if (OrderId <= 0)
            {
                Console.WriteLine("Invalid OrderId provided for deletion.");
                return false;
            }

            bool Deleted = _db.DeleteOrder(OrderId);

            if (Deleted)
            {
                return true;
            }
            else
            {
                Console.WriteLine("something went wrong, db order not updated");
                return false;

            }
        }
    }
}
