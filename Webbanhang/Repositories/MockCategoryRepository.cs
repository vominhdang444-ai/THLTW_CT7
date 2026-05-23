using Webbanhang.Models;

namespace Webbanhang.Repositories
{
    public class MockCategoryRepository : ICategoryRepository
    {
        private readonly List<Category> _categoryList;

        public MockCategoryRepository()
        {
            _categoryList = new List<Category>
            {
                new Category { Id = 1, Name = "Laptop" },
                new Category { Id = 2, Name = "PC / Máy tính bàn" },
                new Category { Id = 3, Name = "Điện thoại" },
                new Category { Id = 4, Name = "Màn hình" },
                new Category { Id = 5, Name = "Phụ kiện" },
                new Category { Id = 6, Name = "Linh kiện" },
                new Category { Id = 7, Name = "Âm thanh" },
                new Category { Id = 8, Name = "Thiết bị mạng" }
            };
        }

        public IEnumerable<Category> GetAllCategories()
        {
            return _categoryList;
        }
    }
}