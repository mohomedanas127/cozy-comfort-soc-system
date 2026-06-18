namespace CozyComfort.SellerClient.Models
{
    public class CustomerOrderHistoryViewModel
    {
        public int Id { get; set; }
        public int SellerId { get; set; }
        public int BlanketId { get; set; }
        public int Qty { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime Eta { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? DistributorOrderId { get; set; }
    }
}
