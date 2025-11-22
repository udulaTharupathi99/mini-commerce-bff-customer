using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniCommerce.Bff.Customer.Application.DTOs
{
    public class PlaceOrderRequest
    {
        public string? CustomerId { get; set; }
        public List<OrderLine> Items { get; set; } = new();
    }
}
