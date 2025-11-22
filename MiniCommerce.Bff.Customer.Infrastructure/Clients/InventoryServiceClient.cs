using MiniCommerce.Bff.Customer.Application.DTOs;
using MiniCommerce.Bff.Customer.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace MiniCommerce.Bff.Customer.Infrastructure.Clients
{
    public class InventoryServiceClient : IInventoryServiceClient
    {
        private readonly HttpClient _http;

        public InventoryServiceClient(HttpClient http)
        {
            _http = http;
        }

        public async Task<BffResponse<IEnumerable<ProductDto>>> GetProductsAsync()
        {
            var response = await _http.GetAsync("api/Product");

            return await CreateBffResponse<IEnumerable<ProductDto>>(response);
        }

        public async Task<BffResponse<ProductDto?>> GetProductByIdAsync(string id)
        {
            var response = await _http.GetAsync($"api/Product/{id}");

            return await CreateBffResponse<ProductDto?>(response);
        }

        private static async Task<BffResponse<T>> CreateBffResponse<T>(HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<T>();

                return new BffResponse<T>
                {
                    StatusCode = (int)response.StatusCode,
                    Data = data
                };
            }

            var errorText = await response.Content.ReadAsStringAsync();

            return new BffResponse<T>
            {
                StatusCode = (int)response.StatusCode,
                Error = string.IsNullOrEmpty(errorText)
                        ? response.ReasonPhrase
                        : errorText
            };
        }
    }
}
