using ECOOMS.DATA;
using ECOOMS.Models;
using ECOOMS.Models.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace ECOOMS.Areas.Admin.Controllers
{
    [Area("Admin")]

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

        [Authorize(Roles = "admin")]
        [HttpGet]
        public IActionResult GetOrders()
        {
            var orders = _db.GetOrders(); 
            return View(orders);
        }

        [HttpPost]
        public IActionResult ApproveOrReject(int OrderId, string status)
        {
            var result = _db.ApproveOrRejectOrder(OrderId, status);
            if (result)
                return Ok(new { success = true, message = "Order updated successfully" });

            return BadRequest(new { success = false, message = "Failed to update order" });
        }

        public IActionResult StatisticsPage()
        {
            return View();
        }

        [Authorize(Roles = "admin")]
        [HttpGet]
        public JsonResult GetStatisticsData()
        {
            var data = _db.GetStatics().ToList();
            return Json(data ?? new List<StaticsDTO>());
        }

    }
}
