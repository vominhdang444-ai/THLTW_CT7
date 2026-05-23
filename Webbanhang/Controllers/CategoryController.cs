using Microsoft.AspNetCore.Mvc;
using Webbanhang.Repositories;

namespace Webbanhang.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IProductRepository _productRepository;

        public CategoryController(
            ICategoryRepository categoryRepository,
            IProductRepository productRepository)
        {
            _categoryRepository = categoryRepository;
            _productRepository = productRepository;
        }

        public IActionResult Index()
        {
            var categories = _categoryRepository.GetAllCategories();
            var products = _productRepository.GetAll();

            var productCounts = categories.ToDictionary(
                c => c.Id,
                c => products.Count(p => p.CategoryId == c.Id)
            );

            ViewBag.ProductCounts = productCounts;

            return View(categories);
        }
    }
}