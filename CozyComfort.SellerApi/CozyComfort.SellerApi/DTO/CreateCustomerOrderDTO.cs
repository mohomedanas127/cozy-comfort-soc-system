namespace CozyComfort.SellerApi.DTO
{
    public class CreateCustomerOrderDTO
    {
        public int SellerId { get; set; }
        public int BlanketId { get; set; }
        public int Qty { get; set; }
        public int DistributorId { get; set; }
    }
}
