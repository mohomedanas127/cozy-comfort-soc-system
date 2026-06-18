namespace CozyComfort.SellerClient.Models
{
    public class CreateOrderViewModel
    {
        public int SellerId { get; set; } = 101;
        public int DistributorId { get; set; } = 1;
        public int BlanketId { get; set; }
        public int Qty { get; set; } = 1;
    }
}
