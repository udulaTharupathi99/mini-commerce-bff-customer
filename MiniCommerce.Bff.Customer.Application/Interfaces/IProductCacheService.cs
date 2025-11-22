using MiniCommerce.Bff.Customer.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniCommerce.Bff.Customer.Application.Interfaces
{
    public interface IProductCacheService
    {
        Task<IEnumerable<ProductDto>?> GetAllAsync();
        Task<ProductDto?> GetByIdAsync(string id);

        Task SetAllAsync(IEnumerable<ProductDto> products);
        Task SetByIdAsync(ProductDto product);
    }
}
