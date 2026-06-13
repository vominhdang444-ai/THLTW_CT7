namespace Tuan3.Areas.Admin.Models
{
    public class AdminOrderIndexViewModel
    {
        public List<Tuan3.Models.Order> Orders { get; set; } = new List<Tuan3.Models.Order>();

        public string? Status { get; set; }

        public string? Search { get; set; }

        public DateTime? FromDate { get; set; }

        public DateTime? ToDate { get; set; }

        public List<string> Statuses { get; set; } = new List<string>
        {
            "Đang xử lý",
            "Đã gửi hàng",
            "Đang vận chuyển",
            "Đã giao",
            "Đã hủy"
        };
    }

    public class RevenueDashboardViewModel
    {
        public decimal TotalRevenue { get; set; }

        public int TotalOrders { get; set; }

        public decimal AverageOrderValue { get; set; }

        public double ConversionRate { get; set; }

        public List<string> RevenueLabels { get; set; } = new List<string>();

        public List<decimal> RevenueData { get; set; } = new List<decimal>();

        public List<TopSellingProductViewModel> TopProducts { get; set; } = new List<TopSellingProductViewModel>();
    }

    public class TopSellingProductViewModel
    {
        public string ProductName { get; set; } = string.Empty;

        public int QuantitySold { get; set; }

        public decimal Revenue { get; set; }
    }
}