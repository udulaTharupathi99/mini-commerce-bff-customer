using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniCommerce.Bff.Customer.Application.DTOs
{
    public class CheckoutSessionDto
    {
        public Guid SessionId { get; set; } = Guid.NewGuid();
        public Guid CustomerId { get; set; }
        public List<CartItemDto> Items { get; set; } = new();
        public decimal Total => Items.Sum(i => i.Price * i.Quantity);
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
