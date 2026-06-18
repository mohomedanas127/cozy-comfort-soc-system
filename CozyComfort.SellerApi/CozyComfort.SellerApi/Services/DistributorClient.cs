using System.Net.Http.Json;

namespace CozyComfort.SellerApi.Services
{
    public class DistributorClient
    {
        private readonly HttpClient http;

        public DistributorClient(HttpClient http)
        {
            this.http = http;
        }

        public async Task<OrderResponse?> PlaceDistributorOrder(CreateDistributorOrderDTO body)
        {
            var response = await http.PostAsJsonAsync("api/Orders", body);

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<OrderResponse>();
        }
    }

    public class CreateDistributorOrderDTO
    {
        public int DistributorId { get; set; }
        public int SellerId { get; set; }
        public int BlanketId { get; set; }
        public int Qty { get; set; }
    }

    public class OrderResponse
    {
        public int OrderId { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime Eta { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
