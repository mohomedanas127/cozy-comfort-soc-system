namespace CozyComfort.SellerClient.Models
{
    public class OrderResultViewModel
    {
        public int OrderId { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime Eta { get; set; }
        public int? DistributorOrderId { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
