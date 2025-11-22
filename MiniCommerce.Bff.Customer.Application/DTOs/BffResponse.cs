using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniCommerce.Bff.Customer.Application.DTOs
{
    public class BffResponse<T>
    {
        public int StatusCode { get; set; }
        public bool Success => StatusCode >= 200 && StatusCode < 300;
        public T? Data { get; set; }
        public string? Error { get; set; }
    }
}
