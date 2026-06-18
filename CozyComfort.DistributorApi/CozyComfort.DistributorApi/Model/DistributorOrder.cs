namespace CozyComfort.DistributorApi.Model
{
    public class DistributorOrder
    {
        public int Id { get; set; }
        public int DistributorId { get; set; }
        public int SellerId { get; set; }
        public int BlanketId { get; set; }
        public int Qty { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime Eta { get; set; }
    }
}
