using System.ComponentModel.DataAnnotations;

namespace Tuan3.Models
{
    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn tỉnh/thành phố")]
        public string Province { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn quận/huyện")]
        public string District { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn phường/xã")]
        public string Ward { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ chi tiết")]
        public string AddressDetail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn phương thức thanh toán")]
        public string PaymentMethod { get; set; } = string.Empty;

        public string? EWalletProvider { get; set; }

        public string? CardHolderName { get; set; }

        public string? CardNumber { get; set; }

        public string? CardExpiry { get; set; }

        public string? CardCvv { get; set; }

        public List<CartItem> CartItems { get; set; } = new List<CartItem>();

        public decimal SubTotal { get; set; }

        public decimal ShippingFee { get; set; }

        public decimal Discount { get; set; }

        public decimal GrandTotal { get; set; }

        public string? CouponCode { get; set; }
    }
}