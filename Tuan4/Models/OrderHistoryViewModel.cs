namespace Tuan3.Models
{
    public class OrderHistoryViewModel
    {
        public List<Order> Orders { get; set; } = new List<Order>();

        public decimal TotalSpent { get; set; }

        public int RewardPoints { get; set; }

        public string MemberRank { get; set; } = string.Empty;
    }
}