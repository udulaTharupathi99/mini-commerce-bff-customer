using MiniCommerce.Bff.Customer.Application.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniCommerce.Bff.Customer.Application.DTOs
{
    public class OrderResponse 
    { 
        public Guid OrderId { get; set; } 
        public OrderStatus Status { get; set; }  
    }

}
