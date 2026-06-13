using System.ComponentModel.DataAnnotations;

namespace Tuan3.Models
{
    public class Order
    {
        public int Id { get; set; }

        public string? UserId { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        public string PhoneNumber { get; set; } = string.Empty;

        public string Province { get; set; } = string.Empty;

        public string District { get; set; } = string.Empty;

        public string Ward { get; set; } = string.Empty;

        public string AddressDetail { get; set; } = string.Empty;

        public string PaymentMethod { get; set; } = string.Empty;

        public decimal SubTotal { get; set; }

        public decimal ShippingFee { get; set; }

        public decimal Discount { get; set; }

        public decimal TotalAmount { get; set; }

        public string Status { get; set; } = "Đã xác nhận";

        public List<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    }
}