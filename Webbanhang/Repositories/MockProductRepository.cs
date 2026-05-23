using Webbanhang.Models;

namespace Webbanhang.Repositories
{
    public class MockProductRepository : IProductRepository
    {
        private readonly List<Product> _productList;

        public MockProductRepository()
        {
            _productList = new List<Product>
            {
                new Product
                {
                    Id = 1,
                    Name = "Laptop Dell Inspiron 15",
                    Price = 15000000,
                    Description = "Laptop Dell dành cho học tập và làm việc văn phòng.",
                    CategoryId = 1,
                    ImageUrl = "/images/LaptopDell.jpg",
                    ImageUrls = new List<string>
                    {
                        "/images/LaptopDell-1.jpg",
                        "/images/LaptopDell-2.jpg",
                        "/images/LaptopDell-3.jpg"
                    }
                },
                new Product
                {
                    Id = 2,
                    Name = "Laptop Asus TUF Gaming",
                    Price = 22000000,
                    Description = "Laptop gaming hiệu năng cao, phù hợp chơi game và đồ họa.",
                    CategoryId = 1,
                    ImageUrl = "/images/LaptopAsusTUF.jpg",
                    ImageUrls = new List<string>
                    {
                        "/images/LaptopAsusTUF-1.jpg",
                        "/images/LaptopAsusTUF-2.jpg",
                        "/images/LaptopAsusTUF-3.jpg"
                    }
                },
                new Product
                {
                    Id = 3,
                    Name = "Laptop MacBook Air M2",
                    Price = 26000000,
                    Description = "MacBook mỏng nhẹ, pin lâu, phù hợp học tập và làm việc.",
                    CategoryId = 1,
                    ImageUrl = "/images/macbook-air.jpg",
                    ImageUrls = new List<string>
                    {
                        "/images/macbook-air-1.jpg",
                        "/images/macbook-air-2.jpg",
                        "/images/macbook-air-3.jpg"
                    }
                },
                new Product
                {
                    Id = 4,
                    Name = "Laptop Lenovo ThinkPad X1",
                    Price = 32000000,
                    Description = "Laptop doanh nhân bền bỉ, bàn phím tốt, hiệu năng ổn định.",
                    CategoryId = 1,
                    ImageUrl = "/images/thinkpad.jpg",
                    ImageUrls = new List<string>
                    {
                        "/images/thinkpad-1.jpg",
                        "/images/thinkpad-2.jpg",
                        "/images/thinkpad-3.jpg"
                    }
                },
                new Product
                {
                    Id = 5,
                    Name = "PC Gaming RTX 4060",
                    Price = 28000000,
                    Description = "Máy tính bàn gaming dùng card RTX 4060, chơi game mượt.",
                    CategoryId = 2,
                    ImageUrl = "/images/pc-gaming.jpg",
                    ImageUrls = new List<string>
                    {
                        "/images/pc-gaming-1.jpg",
                        "/images/pc-gaming-2.jpg",
                        "/images/pc-gaming-3.jpg"
                    }
                },
                new Product
                {
                    Id = 6,
                    Name = "PC Văn Phòng Core i5",
                    Price = 12000000,
                    Description = "Máy tính để bàn phù hợp làm việc, học tập và văn phòng.",
                    CategoryId = 2,
                    ImageUrl = "/images/pc-van-phong.jpg",
                    ImageUrls = new List<string>
                    {
                        "/images/pc-van-phong-1.jpg",
                        "/images/pc-van-phong-2.jpg",
                        "/images/pc-van-phong-3.jpg"
                    }
                },
                new Product
                {
                    Id = 7,
                    Name = "PC Đồ Họa Core i7",
                    Price = 35000000,
                    Description = "Máy tính cấu hình mạnh dành cho thiết kế và dựng video.",
                    CategoryId = 2,
                    ImageUrl = "/images/pc-do-hoa.jpg",
                    ImageUrls = new List<string>
                    {
                        "/images/pc-do-hoa-1.jpg",
                        "/images/pc-do-hoa-2.jpg",
                        "/images/pc-do-hoa-3.jpg"
                    }
                },
                new Product
                {
                    Id = 8,
                    Name = "Màn hình Samsung 24 inch",
                    Price = 3500000,
                    Description = "Màn hình 24 inch Full HD, phù hợp học tập và làm việc.",
                    CategoryId = 4,
                    ImageUrl = "/images/monitor-samsung.jpg",
                    ImageUrls = new List<string>
                    {
                        "/images/monitor-samsung-1.jpg",
                        "/images/monitor-samsung-2.jpg",
                        "/images/monitor-samsung-3.jpg"
                    }
                },
                new Product
                {
                    Id = 9,
                    Name = "Màn hình LG UltraGear 27 inch",
                    Price = 6500000,
                    Description = "Màn hình gaming 27 inch, tần số quét cao, hình ảnh sắc nét.",
                    CategoryId = 4,
                    ImageUrl = "/images/monitor-lg.jpg",
                    ImageUrls = new List<string>
                    {
                        "/images/monitor-lg-1.jpg",
                        "/images/monitor-lg-2.jpg",
                        "/images/monitor-lg-3.jpg"
                    }
                },
                new Product
                {
                    Id = 10,
                    Name = "iPhone 15",
                    Price = 22000000,
                    Description = "Điện thoại Apple thiết kế đẹp, hiệu năng mạnh, camera tốt.",
                    CategoryId = 3,
                    ImageUrl = "/images/iphone-15.jpg",
                    ImageUrls = new List<string>
                    {
                        "/images/iphone-15-1.jpg",
                        "/images/iphone-15-2.jpg",
                        "/images/iphone-15-3.jpg"
                    }
                },
                new Product
                {
                    Id = 11,
                    Name = "Samsung Galaxy S24",
                    Price = 21000000,
                    Description = "Điện thoại Samsung cao cấp, màn hình đẹp, hiệu năng mạnh.",
                    CategoryId = 3,
                    ImageUrl = "/images/samsung-s24.jpg",
                    ImageUrls = new List<string>
                    {
                        "/images/samsung-s24-1.jpg",
                        "/images/samsung-s24-2.jpg",
                        "/images/samsung-s24-3.jpg"
                    }
                },
                new Product
                {
                    Id = 12,
                    Name = "Xiaomi Redmi Note 13",
                    Price = 5500000,
                    Description = "Điện thoại giá tốt, pin lớn, phù hợp nhu cầu phổ thông.",
                    CategoryId = 3,
                    ImageUrl = "/images/xiaomi-note13.jpg",
                    ImageUrls = new List<string>
                    {
                        "/images/xiaomi-note13-1.jpg",
                        "/images/xiaomi-note13-2.jpg",
                        "/images/xiaomi-note13-3.jpg"
                    }
                },
                new Product
                {
                    Id = 13,
                    Name = "Bàn phím cơ Akko",
                    Price = 1800000,
                    Description = "Bàn phím cơ thiết kế đẹp, gõ êm, phù hợp làm việc và chơi game.",
                    CategoryId = 5,
                    ImageUrl = "/images/keyboard-akko.jpg",
                    ImageUrls = new List<string>
                    {
                        "/images/keyboard-akko-1.jpg",
                        "/images/keyboard-akko-2.jpg",
                        "/images/keyboard-akko-3.jpg"
                    }
                },
                new Product
                {
                    Id = 14,
                    Name = "Chuột Logitech G102",
                    Price = 450000,
                    Description = "Chuột gaming phổ biến, độ nhạy tốt, giá hợp lý.",
                    CategoryId = 5,
                    ImageUrl = "/images/mouse-logitech.jpg",
                    ImageUrls = new List<string>
                    {
                        "/images/mouse-logitech-1.jpg",
                        "/images/mouse-logitech-2.jpg",
                        "/images/mouse-logitech-3.jpg"
                    }
                },
                new Product
                {
                    Id = 15,
                    Name = "Tai nghe Sony WH-1000XM4",
                    Price = 5500000,
                    Description = "Tai nghe chống ồn tốt, âm thanh chất lượng cao.",
                    CategoryId = 7,
                    ImageUrl = "/images/headphone-sony.jpg",
                    ImageUrls = new List<string>
                    {
                        "/images/headphone-sony-1.jpg",
                        "/images/headphone-sony-2.jpg",
                        "/images/headphone-sony-3.jpg"
                    }
                },
                new Product
                {
                    Id = 16,
                    Name = "SSD Samsung 1TB",
                    Price = 2300000,
                    Description = "Ổ cứng SSD tốc độ cao, tăng tốc máy tính và laptop.",
                    CategoryId = 6,
                    ImageUrl = "/images/ssd-samsung.jpg",
                    ImageUrls = new List<string>
                    {
                        "/images/ssd-samsung-1.jpg",
                        "/images/ssd-samsung-2.jpg",
                        "/images/ssd-samsung-3.jpg"
                    }
                },
                new Product
                {
                    Id = 17,
                    Name = "RAM Kingston 16GB DDR4",
                    Price = 1200000,
                    Description = "RAM 16GB giúp máy chạy đa nhiệm mượt hơn.",
                    CategoryId = 6,
                    ImageUrl = "/images/ram-kingston.jpg",
                    ImageUrls = new List<string>
                    {
                        "/images/ram-kingston-1.jpg",
                        "/images/ram-kingston-2.jpg",
                        "/images/ram-kingston-3.jpg"
                    }
                },
                new Product
                {
                    Id = 18,
                    Name = "Router WiFi TP-Link Archer",
                    Price = 900000,
                    Description = "Router WiFi tốc độ cao, phù hợp gia đình và văn phòng nhỏ.",
                    CategoryId = 8,
                    ImageUrl = "/images/router-tplink.jpg",
                    ImageUrls = new List<string>
                    {
                        "/images/router-tplink-1.jpg",
                        "/images/router-tplink-2.jpg",
                        "/images/router-tplink-3.jpg"
                    }
                },
                new Product
                {
                    Id = 19,
                    Name = "Webcam Logitech C920",
                    Price = 1600000,
                    Description = "Webcam Full HD dùng cho học online, họp trực tuyến và livestream.",
                    CategoryId = 5,
                    ImageUrl = "/images/webcam-logitech.jpg",
                    ImageUrls = new List<string>
                    {
                        "/images/webcam-logitech-1.jpg",
                        "/images/webcam-logitech-2.jpg",
                        "/images/webcam-logitech-3.jpg"
                    }
                },
                new Product
                {
                    Id = 20,
                    Name = "Loa Bluetooth JBL Flip",
                    Price = 2500000,
                    Description = "Loa Bluetooth nhỏ gọn, âm thanh mạnh, pin sử dụng lâu.",
                    CategoryId = 7,
                    ImageUrl = "/images/speaker-jbl.jpg",
                    ImageUrls = new List<string>
                    {
                        "/images/speaker-jbl-1.jpg",
                        "/images/speaker-jbl-2.jpg",
                        "/images/speaker-jbl-3.jpg"
                    }
                }
            };
        }

        public IEnumerable<Product> GetAll()
        {
            return _productList;
        }

        public Product? GetById(int id)
        {
            return _productList.FirstOrDefault(p => p.Id == id);
        }

        public void Add(Product product)
        {
            product.Id = _productList.Any() ? _productList.Max(p => p.Id) + 1 : 1;

            if (product.ImageUrls == null)
            {
                product.ImageUrls = new List<string>();
            }

            _productList.Add(product);
        }

        public void Update(Product product)
        {
            var existingProduct = _productList.FirstOrDefault(p => p.Id == product.Id);

            if (existingProduct != null)
            {
                existingProduct.Name = product.Name;
                existingProduct.Price = product.Price;
                existingProduct.Description = product.Description;
                existingProduct.CategoryId = product.CategoryId;
                existingProduct.ImageUrl = product.ImageUrl;
                existingProduct.ImageUrls = product.ImageUrls;
            }
        }

        public void Delete(int id)
        {
            var product = _productList.FirstOrDefault(p => p.Id == id);

            if (product != null)
            {
                _productList.Remove(product);
            }
        }
    }
}