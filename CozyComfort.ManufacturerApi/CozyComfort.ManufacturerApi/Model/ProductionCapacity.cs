namespace CozyComfort.ManufacturerApi.Model
{
    public class ProductionCapacity
    {
        public int Id { get; set; }
        public int BlanketId { get; set; }
        public int DailyCapacity { get; set; } = 10;
        public int BaseLeadTimeDays { get; set; } = 2;
    }
}
