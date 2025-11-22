using MiniCommerce.Bff.Customer.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniCommerce.Bff.Customer.Application.Interfaces
{
    public interface IOrderServiceClient
    {
        Task<OrderResponse> PlaceOrderAsync(PlaceOrderRequest request);
        Task<List<OrderDto>> GetOrdersAsync(string userId);
        Task<OrderDto> GetOrderByIdAsync(string userId, string orderId);
    }
}
