using OrderService.Domain;
using System.Text;
using System.Text.Json;

namespace OrderService.Services
{
    public class ProductClient
    {
        private readonly HttpClient _httpClient;

        public ProductClient(HttpClient httpClient)
        {
            _httpClient = httpClient;

        }

        public async Task<bool> ProductExists(Guid ProductId)
        {
            var res = await _httpClient.GetAsync($"/api/Product/{ProductId}");
            return res.IsSuccessStatusCode;
        }


        public async Task<bool> UpdateStock(Guid productId, int quantity)
        {
            
            var payload = new { stock = quantity };

            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            
            var response = await _httpClient.PatchAsync($"api/Product/{productId}", content);

            return response.IsSuccessStatusCode;
        }

    }
}
