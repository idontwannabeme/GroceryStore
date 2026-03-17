using GroceryStore.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GroceryStore.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;

        public HomeController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.Categories = await _db.Categories.ToListAsync();
            ViewBag.DiscountProducts = await _db.Products
                .Include(p => p.Category)
                .Where(p => p.OldPrice != null)
                .Take(8)
                .ToListAsync();
            return View();
        }
    }
}