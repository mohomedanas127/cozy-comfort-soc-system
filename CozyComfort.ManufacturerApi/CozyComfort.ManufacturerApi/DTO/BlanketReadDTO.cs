namespace CozyComfort.ManufacturerApi.DTO
{
    public class BlanketReadDTO
    {
        public int Id { get; set; }
        public string ModelName { get; set; } = string.Empty;
        public string Material { get; set; } = string.Empty;
        public string Size { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }
}
