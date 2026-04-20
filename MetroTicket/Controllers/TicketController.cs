using Microsoft.AspNetCore.Mvc;
using MetroTicket.Models;
using System;
using System.Linq;

namespace MetroTicket.Controllers
{
    public class TicketController : Controller
    {
        [HttpGet]
        public IActionResult Welcome()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Index()
        {
            var stations = MockDatabase.Stations;
            return View(stations);
        }
        [HttpPost]
        public IActionResult Checkout(int stationId, int qty)
        {
            var station = MockDatabase.Stations.FirstOrDefault(s => s.Id == stationId);
            if (station == null || qty <= 0) return RedirectToAction("Index");

            double total = station.BaseFare * qty;
            var order = new TicketOrder
            {
                OrderID = Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper(),
                DestinationName = station.Name,
                Quantity = qty,
                TotalAmount = total,
                Status = "Pending"
            };
            MockDatabase.Orders.Add(order);
            return View(order);
        }
        [HttpPost]
        public IActionResult GenerateQR(string orderId)
        {
            var order = MockDatabase.Orders.FirstOrDefault(o => o.OrderID == orderId);
            if (order == null) return NotFound();
            order.QRCodeUrl = $"https://api.qrserver.com/v1/create-qr-code/?size=200x200&data=MOMO_{order.OrderID}_{order.TotalAmount}";
            return View("QRCode", order);
        }
        [HttpPost]
        public IActionResult PaymentWebhook(string orderId, string paymentStatus)
        {
            var order = MockDatabase.Orders.FirstOrDefault(o => o.OrderID == orderId);
            if (order == null) return Json(new { error = "Order not found" });

            if (paymentStatus == "Success")
            {
                order.Status = "Success";
                Console.WriteLine($"[PRINTER] Printing {order.Quantity} tickets to {order.DestinationName}...");
                return RedirectToAction("Success", new { id = orderId });
            }
            else
            {
                order.Status = "Failed";
                return RedirectToAction("Failed", new { id = orderId });
            }
        }
        [HttpPost]
        public IActionResult CreditCard(string orderId)
        {
            var order = MockDatabase.Orders.FirstOrDefault(o => o.OrderID == orderId);
            if (order == null) return NotFound();

            var model = new CreditCardViewModel
            {
                OrderID = order.OrderID,
                TotalAmount = order.TotalAmount
            };

            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> ProcessCreditCard(CreditCardViewModel model)
        {
            var order = MockDatabase.Orders.FirstOrDefault(o => o.OrderID == model.OrderID);
            if (order == null) return NotFound();
            await Task.Delay(2000);

            string cardPrefix = string.IsNullOrEmpty(model.AccountNumber) ? "" : model.AccountNumber.Substring(0, Math.Min(4, model.AccountNumber.Length));

            if (cardPrefix == "9999")
            {
                order.Status = "Success";
                Console.WriteLine($"[BANK API] Card approved for Order {order.OrderID}");
                return RedirectToAction("Success", new { id = order.OrderID });
            }
            else
            {
                order.Status = "Failed";
                Console.WriteLine($"[BANK API] Card declined for Order {order.OrderID}");
                return RedirectToAction("Failed", new { id = order.OrderID });
            }
        }
        [HttpGet]
        public IActionResult ReturnToCheckout(string orderId)
        {
            var order = MockDatabase.Orders.FirstOrDefault(o => o.OrderID == orderId);
            if (order == null) return RedirectToAction("Index");
            return View("Checkout", order);
        }
        public IActionResult Success(string id)
        {
            var order = MockDatabase.Orders.FirstOrDefault(o => o.OrderID == id);
            return View(order);
        }
        public IActionResult Failed(string id)
        {
            var order = MockDatabase.Orders.FirstOrDefault(o => o.OrderID == id);
            return View(order);
        }
    }
}
