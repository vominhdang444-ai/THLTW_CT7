using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using Tuan3.Models;

namespace Tuan3.Controllers
{
    public class CartController : Controller
    {
        private const string CART_KEY = "MY_CART";
        private const string COUPON_KEY = "MY_COUPON";

        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var cart = GetCart();

            decimal subTotal = cart.Sum(x => x.Price * x.Quantity);
            decimal shippingFee = subTotal > 0 ? 30000 : 0;
            decimal discount = GetDiscount(subTotal);
            decimal grandTotal = subTotal + shippingFee - discount;

            var cartProductIds = cart.Select(x => x.ProductId).ToList();

            // Lấy sản phẩm từ database trước
            var allProducts = await _context.Products
                .OrderByDescending(p => p.Id)
                .Take(20)
                .ToListAsync();

            // Sau đó lọc bằng C# để tránh lỗi SQL "WITH"
            var suggestedProducts = allProducts
                .Where(p => !cartProductIds.Contains(p.Id))
                .Take(4)
                .ToList();

            var model = new CartPageViewModel
            {
                Items = cart,
                SubTotal = subTotal,
                ShippingFee = shippingFee,
                Discount = discount,
                GrandTotal = grandTotal,
                CouponCode = HttpContext.Session.GetString("MY_COUPON"),
                SuggestedProducts = suggestedProducts
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == productId);

            if (product == null)
            {
                return NotFound();
            }

            if (quantity < 1)
            {
                quantity = 1;
            }

            var cart = GetCart();

            var item = cart.FirstOrDefault(x => x.ProductId == productId);

            if (item == null)
            {
                cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name ?? "",
                    ImageUrl = product.ImageUrl,
                    Price = product.Price,
                    Quantity = quantity
                });
            }
            else
            {
                item.Quantity += quantity;
            }

            SaveCart(cart);

            TempData["Success"] = "Đã thêm sản phẩm vào giỏ hàng.";
            return RedirectToAction("Index", "Product");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BuyNow(int productId, int quantity = 1)
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == productId);

            if (product == null)
            {
                return NotFound();
            }

            if (quantity < 1)
            {
                quantity = 1;
            }

            var cart = GetCart();

            var item = cart.FirstOrDefault(x => x.ProductId == productId);

            if (item == null)
            {
                cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name ?? "",
                    ImageUrl = product.ImageUrl,
                    Price = product.Price,
                    Quantity = quantity
                });
            }
            else
            {
                item.Quantity += quantity;
            }

            SaveCart(cart);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Increase(int productId)
        {
            var cart = GetCart();

            var item = cart.FirstOrDefault(x => x.ProductId == productId);

            if (item != null)
            {
                item.Quantity++;
            }

            SaveCart(cart);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Decrease(int productId)
        {
            var cart = GetCart();

            var item = cart.FirstOrDefault(x => x.ProductId == productId);

            if (item != null)
            {
                item.Quantity--;

                if (item.Quantity <= 0)
                {
                    cart.Remove(item);
                }
            }

            SaveCart(cart);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int productId)
        {
            var cart = GetCart();

            var item = cart.FirstOrDefault(x => x.ProductId == productId);

            if (item != null)
            {
                cart.Remove(item);
            }

            SaveCart(cart);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ApplyCoupon(string couponCode)
        {
            if (string.IsNullOrWhiteSpace(couponCode))
            {
                TempData["Error"] = "Vui lòng nhập mã giảm giá.";
                return RedirectToAction(nameof(Index));
            }

            couponCode = couponCode.Trim().ToUpper();

            if (couponCode == "TECH10" || couponCode == "SALE50" || couponCode == "FREESHIP")
            {
                HttpContext.Session.SetString(COUPON_KEY, couponCode);
                TempData["Success"] = "Áp dụng mã giảm giá thành công.";
            }
            else
            {
                TempData["Error"] = "Mã giảm giá không hợp lệ.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveCoupon()
        {
            HttpContext.Session.Remove(COUPON_KEY);
            TempData["Success"] = "Đã xóa mã giảm giá.";
            return RedirectToAction(nameof(Index));
        }

        private decimal GetDiscount(decimal subTotal)
        {
            var couponCode = HttpContext.Session.GetString(COUPON_KEY);

            if (string.IsNullOrEmpty(couponCode))
            {
                return 0;
            }

            couponCode = couponCode.ToUpper();

            if (couponCode == "TECH10")
            {
                return subTotal * 0.1m;
            }

            if (couponCode == "SALE50")
            {
                return 50000;
            }

            if (couponCode == "FREESHIP")
            {
                return 30000;
            }

            return 0;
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