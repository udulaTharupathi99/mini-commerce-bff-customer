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
    public class OrderServiceClient : IOrderServiceClient
    {
        private readonly HttpClient _http;
        public OrderServiceClient(HttpClient http) => _http = http;

        public async Task<OrderResponse> PlaceOrderAsync(PlaceOrderRequest req)
        {
            var res = await _http.PostAsJsonAsync("api/order", req);
            res.EnsureSuccessStatusCode();
            return await res.Content.ReadFromJsonAsync<OrderResponse>() ?? new OrderResponse();
        }

        //public async Task<List<OrderResponse>> GetOrdersAsync(string userId)
        //{
        //    return await _http.GetFromJsonAsync<List<OrderResponse>>(
        //        $"/api/Orders/user/{userId}"
        //    ) ?? new();
        //}

        //public async Task<OrderResponse?> GetOrderByIdAsync(Guid id, string userId)
        //{
        //    return await _http.GetFromJsonAsync<OrderResponse>(
        //        $"/api/Orders/{id}?userId={userId}"
        //    );
        //}

        public async Task<List<OrderDto>> GetOrdersAsync(string userId)
        {
            return await _http.GetFromJsonAsync<List<OrderDto>>(
                $"/api/order/customer/{userId}"
            ) ?? new();
        }

        public async Task<OrderDto> GetOrderByIdAsync(string userId, string orderId)
        {
            return await _http.GetFromJsonAsync<OrderDto>(
                $"/api/order/{orderId}/customer/{userId}"
            );
        }
    }
}
