namespace CozyComfort.SellerApi.Model
{
    public class CustomerOrder
    {
        public int Id { get; set; }
        public int SellerId { get; set; }
        public int BlanketId { get; set; }
        public int Qty { get; set; }

        public string Status { get; set; } = "Pending";
        public DateTime Eta { get; set; } = DateTime.Now;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public int? DistributorOrderId { get; set; }
    }
}
