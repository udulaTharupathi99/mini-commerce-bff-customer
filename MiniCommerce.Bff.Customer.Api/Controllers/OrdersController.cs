using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MiniCommerce.Bff.Customer.Application.DTOs;
using MiniCommerce.Bff.Customer.Application.Interfaces;
using MiniCommerce.Bff.Customer.Infrastructure.Clients;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace MiniCommerce.Bff.Customer.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderServiceClient _orderClient;
        public OrdersController(IOrderServiceClient orderClient) => _orderClient = orderClient;

        [HttpPost]
        public async Task<IActionResult> PlaceOrder([FromBody] PlaceOrderRequest dto)
        {
            var sub = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(sub) || !Guid.TryParse(sub, out var userId))
                return Unauthorized();

            dto.CustomerId = sub;
            var order = await _orderClient.PlaceOrderAsync(dto);
            return Ok(order);
        }

        [HttpGet]
        public async Task<IActionResult> GetOrders()
        {
            var sub = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(sub) || !Guid.TryParse(sub, out var userId))
                return Unauthorized();

            var user = sub;
            var orders = await _orderClient.GetOrdersAsync(user);
            return Ok(orders);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrder(string id)
        {
            var sub = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(sub) || !Guid.TryParse(sub, out var userId))
                return Unauthorized();

            var user = sub;
            var order = await _orderClient.GetOrderByIdAsync(user, id);
            return Ok(order);
        }
    }
}
