namespace Tuan3.Models
{
    public class CartPageViewModel
    {
        public List<CartItem> Items { get; set; } = new List<CartItem>();

        public decimal SubTotal { get; set; }

        public decimal ShippingFee { get; set; }

        public decimal Discount { get; set; }

        public decimal GrandTotal { get; set; }

        public string? CouponCode { get; set; }

        public List<Product> SuggestedProducts { get; set; } = new List<Product>();
    }
}
