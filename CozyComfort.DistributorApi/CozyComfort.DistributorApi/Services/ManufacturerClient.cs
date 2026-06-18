using System.Net.Http.Json;

namespace CozyComfort.DistributorApi.Services
{
    public class ManufacturerClient
    {
        private readonly HttpClient http;
        public ManufacturerClient(HttpClient http) { this.http = http; }

        public async Task<int> GetLeadTime(int blanketId, int qty)
        {
            try
            {
                return await http.GetFromJsonAsync<int>($"api/LeadTime/{blanketId}?qty={qty}");
            }
            catch
            {
                return 3;
            }
        }
    }
}
