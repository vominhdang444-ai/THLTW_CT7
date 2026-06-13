using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.Json;
using Tuan3.Models;

namespace Tuan3.Controllers
{
    [Authorize]
    public class OrdersController : Controller
    {
        private const string CART_KEY = "MY_CART";

        private readonly ApplicationDbContext _context;

        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> History()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var orders = await _context.Orders
                .Include(o => o.OrderDetails)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            decimal totalSpent = orders.Sum(o => o.TotalAmount);
            int rewardPoints = (int)(totalSpent / 10000);

            string rank = "Hạng Thành viên Đồng";

            if (totalSpent >= 10000000)
            {
                rank = "Hạng Thành viên Kim Cương";
            }
            else if (totalSpent >= 5000000)
            {
                rank = "Hạng Thành viên Vàng";
            }
            else if (totalSpent >= 2000000)
            {
                rank = "Hạng Thành viên Bạc";
            }

            var model = new OrderHistoryViewModel
            {
                Orders = orders,
                TotalSpent = totalSpent,
                RewardPoints = rewardPoints,
                MemberRank = rank
            };

            return View(model);
        }

        public async Task<IActionResult> Details(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReOrder(int orderId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);

            if (order == null)
            {
                return NotFound();
            }

            var cart = GetCart();

            foreach (var detail in order.OrderDetails)
            {
                var existingItem = cart.FirstOrDefault(c => c.ProductId == detail.ProductId);

                if (existingItem == null)
                {
                    cart.Add(new CartItem
                    {
                        ProductId = detail.ProductId,
                        ProductName = detail.ProductName,
                        ImageUrl = detail.ImageUrl,
                        Price = detail.Price,
                        Quantity = detail.Quantity
                    });
                }
                else
                {
                    existingItem.Quantity += detail.Quantity;
                }
            }

            SaveCart(cart);

            TempData["Success"] = "Đã thêm lại các sản phẩm trong đơn hàng vào giỏ hàng.";

            return RedirectToAction("Index", "Cart");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReOrderItem(int orderDetailId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var detail = await _context.OrderDetails
                .Include(d => d.Order)
                .FirstOrDefaultAsync(d => d.Id == orderDetailId && d.Order!.UserId == userId);

            if (detail == null)
            {
                return NotFound();
            }

            var cart = GetCart();

            var existingItem = cart.FirstOrDefault(c => c.ProductId == detail.ProductId);

            if (existingItem == null)
            {
                cart.Add(new CartItem
                {
                    ProductId = detail.ProductId,
                    ProductName = detail.ProductName,
                    ImageUrl = detail.ImageUrl,
                    Price = detail.Price,
                    Quantity = 1
                });
            }
            else
            {
                existingItem.Quantity += 1;
            }

            SaveCart(cart);

            TempData["Success"] = "Đã thêm sản phẩm vào giỏ hàng.";

            return RedirectToAction("Index", "Cart");
        }

        private List<CartItem> GetCart()
        {
            var cartJson = HttpContext.Session.GetString(CART_KEY);

            if (string.IsNullOrEmpty(cartJson))
            {
                return new List<CartItem>();
            }

            return JsonSerializer.Deserialize<List<CartItem>>(cartJson) ?? new List<CartItem>();
        }

        private void SaveCart(List<CartItem> cart)
        {
            var cartJson = JsonSerializer.Serialize(cart);
            HttpContext.Session.SetString(CART_KEY, cartJson);
        }
    }
}