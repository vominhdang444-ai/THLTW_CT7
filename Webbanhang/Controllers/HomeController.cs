using Microsoft.AspNetCore.Mvc;

namespace Webbanhang.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Contact(string fullName, string email, string phone, string message)
        {
            TempData["SuccessMessage"] = "C?m ?n b?n ?ã liên h?! TechStore s? ph?n h?i trong th?i gian s?m nh?t.";

            return RedirectToAction("Contact");
        }
    }
}