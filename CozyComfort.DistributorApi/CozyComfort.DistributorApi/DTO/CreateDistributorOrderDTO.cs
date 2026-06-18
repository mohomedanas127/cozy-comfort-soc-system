namespace CozyComfort.DistributorApi.DTO
{
    public class CreateDistributorOrderDTO
    {
        public int DistributorId { get; set; }
        public int SellerId { get; set; }
        public int BlanketId { get; set; }
        public int Qty { get; set; }
    }
}
