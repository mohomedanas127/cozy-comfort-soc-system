namespace CozyComfort.DistributorApi.DTO
{
    public class OrderReadDTO
    {
        public int OrderId { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime Eta { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}