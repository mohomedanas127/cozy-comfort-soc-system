namespace CozyComfort.DistributorApi.Model
{
    public class DistributorStock
    {
        public int Id { get; set; }
        public int DistributorId { get; set; }
        public int BlanketId { get; set; }
        public int Quantity { get; set; }
    }
}
