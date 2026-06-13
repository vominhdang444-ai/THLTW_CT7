using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tuan3.Areas.Admin.Models;
using Tuan3.Models;

namespace Tuan3.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class RevenueController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RevenueController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Admin/Revenue
        public async Task<IActionResult> Index()
        {
            var orders = await _context.Orders
                .Include(o => o.OrderDetails)
                .Where(o => o.Status != "Đã hủy")
                .ToListAsync();

            var totalRevenue = orders.Sum(o => o.TotalAmount);
            var totalOrders = orders.Count;
            var averageOrderValue = totalOrders > 0 ? totalRevenue / totalOrders : 0;

            var deliveredOrders = orders.Count(o => o.Status == "Đã giao");
            var conversionRate = totalOrders > 0
                ? Math.Round((double)deliveredOrders / totalOrders * 100, 2)
                : 0;

            var last7Days = Enumerable.Range(0, 7)
                .Select(i => DateTime.Today.AddDays(-6 + i))
                .ToList();

            var revenueLabels = last7Days
                .Select(d => d.ToString("dd/MM"))
                .ToList();

            var revenueData = last7Days
                .Select(d => orders
                    .Where(o => o.OrderDate.Date == d.Date)
                    .Sum(o => o.TotalAmount))
                .ToList();

            var topProducts = orders
                .SelectMany(o => o.OrderDetails)
                .GroupBy(d => d.ProductName)
                .Select(g => new TopSellingProductViewModel
                {
                    ProductName = g.Key,
                    QuantitySold = g.Sum(x => x.Quantity),
                    Revenue = g.Sum(x => x.Price * x.Quantity)
                })
                .OrderByDescending(x => x.QuantitySold)
                .Take(5)
                .ToList();

            var model = new RevenueDashboardViewModel
            {
                TotalRevenue = totalRevenue,
                TotalOrders = totalOrders,
                AverageOrderValue = averageOrderValue,
                ConversionRate = conversionRate,
                RevenueLabels = revenueLabels,
                RevenueData = revenueData,
                TopProducts = topProducts
            };

            return View(model);
        }
    }
}