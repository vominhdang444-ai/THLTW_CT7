using Microsoft.AspNetCore.Mvc;
using Webbanhang.Extensions;
using Webbanhang.Models;

namespace Webbanhang.ViewComponents
{
    public class CartSummaryViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart");

            int count = 0;

            if (cart != null)
            {
                count = cart.Sum(item => item.Quantity);
            }

            return View(count);
        }
    }
}