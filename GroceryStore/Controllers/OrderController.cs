using GroceryStore.Data;
using GroceryStore.Models;
using GroceryStore.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace GroceryStore.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly AppDbContext _db;

        public OrderController(AppDbContext db)
        {
            _db = db;
        }

        private int GetUserId() =>
            int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        public async Task<IActionResult> Index()
        {
            var userId = GetUserId();
            var orders = await _db.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders);
        }

        public async Task<IActionResult> Details(int id)
        {
            var userId = GetUserId();
            var order = await _db.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

            if (order == null) return NotFound();
            return View(order);
        }

        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            var userId = GetUserId();
            var items = await _db.CartItems
                .Include(c => c.Product)
                .Where(c => c.UserId == userId)
                .ToListAsync();

            if (!items.Any())
                return RedirectToAction("Index", "Cart");

            return View(new CheckoutViewModel { Items = items });
        }

        [HttpPost]
        public async Task<IActionResult> Checkout(CheckoutViewModel model)
        {
            var userId = GetUserId();
            var items = await _db.CartItems
                .Include(c => c.Product)
                .Where(c => c.UserId == userId)
                .ToListAsync();

            if (!items.Any())
                return RedirectToAction("Index", "Cart");

            model.Items = items;

            if (!ModelState.IsValid)
                return View(model);

            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.Now,
                Status = "Новый",
                DeliveryAddress = model.DeliveryAddress,
                TotalAmount = items.Sum(i => i.Product!.Price * i.Quantity),
                OrderItems = items.Select(i => new OrderItem
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    Price = i.Product!.Price
                }).ToList()
            };

            // Уменьшаем остатки
            foreach (var item in items)
            {
                item.Product!.Stock -= item.Quantity;
                if (item.Product.Stock < 0) item.Product.Stock = 0;
            }

            _db.Orders.Add(order);
            _db.CartItems.RemoveRange(items);
            await _db.SaveChangesAsync();

            return RedirectToAction("Confirmed", new { id = order.Id });
        }

        public async Task<IActionResult> Confirmed(int id)
        {
            var userId = GetUserId();
            var order = await _db.Orders
                .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

            if (order == null) return NotFound();
            return View(order);
        }
    }
}