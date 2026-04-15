using System.Net.Http.Json;

namespace ProductosApi.Infrastructure.Services
{
    public interface IDiscountService
    {
        Task<decimal> GetDiscountAsync(int productId);
    }

    public class DiscountService : IDiscountService
    {
        private readonly HttpClient _httpClient;

        public DiscountService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<decimal> GetDiscountAsync(int productId)
        {
            // Simulación: llamar a un servicio externo
            // Aquí puedes reemplazar la URL por la real
            var response = await _httpClient.GetFromJsonAsync<DiscountResponse>(
                $"https://api.mockdiscounts.com/products/{productId}/discount");

            return response?.Discount ?? 0m;
        }

        private class DiscountResponse
        {
            public decimal Discount { get; set; }
        }
    }
}
