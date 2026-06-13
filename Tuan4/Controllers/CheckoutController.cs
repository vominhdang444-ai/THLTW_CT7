using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using Tuan3.Models;

namespace Tuan3.Controllers
{
    [Authorize]
    public class CheckoutController : Controller
    {
        private const string CART_KEY = "MY_CART";
        private const string COUPON_KEY = "MY_COUPON";

        private readonly ApplicationDbContext _context;

        public CheckoutController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Checkout
        public IActionResult Index()
        {
            var cart = GetCart();

            if (!cart.Any())
            {
                TempData["Error"] = "Giỏ hàng của bạn đang trống.";
                return RedirectToAction("Index", "Cart");
            }

            var model = BuildCheckoutModel(cart);

            return View(model);
        }

        // POST: /Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(CheckoutViewModel model)
        {
            var cart = GetCart();

            if (!cart.Any())
            {
                TempData["Error"] = "Giỏ hàng của bạn đang trống.";
                return RedirectToAction("Index", "Cart");
            }

            var checkoutModel = BuildCheckoutModel(cart);

            model.CartItems = checkoutModel.CartItems;
            model.SubTotal = checkoutModel.SubTotal;
            model.ShippingFee = checkoutModel.ShippingFee;
            model.Discount = checkoutModel.Discount;
            model.GrandTotal = checkoutModel.GrandTotal;
            model.CouponCode = checkoutModel.CouponCode;

            if (model.PaymentMethod == "EWallet" && string.IsNullOrWhiteSpace(model.EWalletProvider))
            {
                ModelState.AddModelError("EWalletProvider", "Vui lòng chọn ví điện tử.");
            }

            if (model.PaymentMethod == "Card")
            {
                if (string.IsNullOrWhiteSpace(model.CardHolderName))
                {
                    ModelState.AddModelError("CardHolderName", "Vui lòng nhập tên chủ thẻ.");
                }

                if (string.IsNullOrWhiteSpace(model.CardNumber))
                {
                    ModelState.AddModelError("CardNumber", "Vui lòng nhập số thẻ.");
                }

                if (string.IsNullOrWhiteSpace(model.CardExpiry))
                {
                    ModelState.AddModelError("CardExpiry", "Vui lòng nhập ngày hết hạn.");
                }

                if (string.IsNullOrWhiteSpace(model.CardCvv))
                {
                    ModelState.AddModelError("CardCvv", "Vui lòng nhập mã CVV.");
                }
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.Now,

                FullName = model.FullName,
                PhoneNumber = model.PhoneNumber,
                Province = model.Province,
                District = model.District,
                Ward = model.Ward,
                AddressDetail = model.AddressDetail,

                PaymentMethod = GetPaymentMethodName(model),

                SubTotal = model.SubTotal,
                ShippingFee = model.ShippingFee,
                Discount = model.Discount,
                TotalAmount = model.GrandTotal,

                Status = "Đã xác nhận",

                OrderDetails = cart.Select(item => new OrderDetail
                {
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    ImageUrl = item.ImageUrl,
                    Price = item.Price,
                    Quantity = item.Quantity
                }).ToList()
            };

            _context.Orders.Add(order);
            _context.SaveChanges();

            HttpContext.Session.Remove(CART_KEY);
            HttpContext.Session.Remove(COUPON_KEY);

            TempData["Success"] = "Đặt hàng thành công!";

            return RedirectToAction("Success");
        }

        // GET: /Checkout/Success
        public IActionResult Success()
        {
            return View();
        }

        private CheckoutViewModel BuildCheckoutModel(List<CartItem> cart)
        {
            decimal subTotal = cart.Sum(x => x.Price * x.Quantity);
            decimal shippingFee = subTotal > 0 ? 30000 : 0;
            decimal discount = GetDiscount(subTotal);
            decimal grandTotal = subTotal + shippingFee - discount;

            return new CheckoutViewModel
            {
                CartItems = cart,
                SubTotal = subTotal,
                ShippingFee = shippingFee,
                Discount = discount,
                GrandTotal = grandTotal,
                CouponCode = HttpContext.Session.GetString(COUPON_KEY)
            };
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

        private string GetPaymentMethodName(CheckoutViewModel model)
        {
            if (model.PaymentMethod == "COD")
            {
                return "Thanh toán khi nhận hàng";
            }

            if (model.PaymentMethod == "BankTransfer")
            {
                return "Chuyển khoản ngân hàng";
            }

            if (model.PaymentMethod == "EWallet")
            {
                return $"Ví điện tử - {model.EWalletProvider}";
            }

            if (model.PaymentMethod == "Card")
            {
                return "Thẻ tín dụng / ghi nợ";
            }

            return model.PaymentMethod;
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
    }
}