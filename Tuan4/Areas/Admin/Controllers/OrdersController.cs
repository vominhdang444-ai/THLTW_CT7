using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text;
using Tuan3.Areas.Admin.Models;
using Tuan3.Models;

namespace Tuan3.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;

        private readonly List<string> _statuses = new List<string>
        {
            "Đang xử lý",
            "Đã gửi hàng",
            "Đang vận chuyển",
            "Đã giao",
            "Đã hủy"
        };

        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Admin/Orders
        public async Task<IActionResult> Index(string? status, string? search, DateTime? fromDate, DateTime? toDate)
        {
            var query = _context.Orders
                .Include(o => o.OrderDetails)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(o => o.Status == status);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(o =>
                    o.FullName.Contains(search) ||
                    o.PhoneNumber.Contains(search) ||
                    o.Id.ToString().Contains(search));
            }

            if (fromDate.HasValue)
            {
                query = query.Where(o => o.OrderDate.Date >= fromDate.Value.Date);
            }

            if (toDate.HasValue)
            {
                query = query.Where(o => o.OrderDate.Date <= toDate.Value.Date);
            }

            var orders = await query
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            var model = new AdminOrderIndexViewModel
            {
                Orders = orders,
                Status = status,
                Search = search,
                FromDate = fromDate,
                ToDate = toDate,
                Statuses = _statuses
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var order = await _context.Orders.FindAsync(id);

            if (order == null)
            {
                return NotFound();
            }

            if (!_statuses.Contains(status))
            {
                TempData["Error"] = "Trạng thái không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            order.Status = status;
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Đã cập nhật trạng thái đơn hàng #{order.Id}.";

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> ExportCsv(string? status, string? search, DateTime? fromDate, DateTime? toDate)
        {
            var query = _context.Orders.AsQueryable();

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(o => o.Status == status);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(o =>
                    o.FullName.Contains(search) ||
                    o.PhoneNumber.Contains(search) ||
                    o.Id.ToString().Contains(search));
            }

            if (fromDate.HasValue)
            {
                query = query.Where(o => o.OrderDate.Date >= fromDate.Value.Date);
            }

            if (toDate.HasValue)
            {
                query = query.Where(o => o.OrderDate.Date <= toDate.Value.Date);
            }

            var orders = await query
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            var csv = new StringBuilder();

            csv.AppendLine("MaDonHang,NgayDat,KhachHang,SoDienThoai,TrangThai,TongTien");

            foreach (var order in orders)
            {
                csv.AppendLine($"{order.Id},{order.OrderDate:dd/MM/yyyy HH:mm},\"{order.FullName}\",\"{order.PhoneNumber}\",\"{order.Status}\",{order.TotalAmount}");
            }

            var bytes = Encoding.UTF8.GetPreamble()
                .Concat(Encoding.UTF8.GetBytes(csv.ToString()))
                .ToArray();

            return File(bytes, "text/csv", "orders.csv");
        }
    }
}