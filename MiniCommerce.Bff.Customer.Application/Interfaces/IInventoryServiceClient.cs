using MiniCommerce.Bff.Customer.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniCommerce.Bff.Customer.Application.Interfaces
{
    public interface IInventoryServiceClient
    {
        Task<BffResponse<IEnumerable<ProductDto>>> GetProductsAsync();
        Task<BffResponse<ProductDto?>> GetProductByIdAsync(string id);
        
    }
}

