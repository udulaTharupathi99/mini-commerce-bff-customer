using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using MiniCommerce.Bff.Customer.Application.DTOs;
using MiniCommerce.Bff.Customer.Application.Interfaces;
using MiniCommerce.Bff.Customer.Application.Settings;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MiniCommerce.Bff.Customer.Infrastructure.Cache
{
    public class ProductCacheService : IProductCacheService
    {
        private readonly IDatabase _redis;
        private const string ALL_PRODUCTS_KEY = "products:all";
        private const string PRODUCT_KEY_PREFIX = "products:";
        private readonly int _ttlMinutes;

        public ProductCacheService(IConnectionMultiplexer redis, IOptions<RedisSettings> settings)
        {
            _redis = redis.GetDatabase();
            _ttlMinutes = settings.Value.DefaultExpiryMinutes;
        }

        public async Task<IEnumerable<ProductDto>?> GetAllAsync()
        {
            var cached = await _redis.StringGetAsync(ALL_PRODUCTS_KEY);
            if (cached.IsNullOrEmpty) return null;

            return JsonSerializer.Deserialize<IEnumerable<ProductDto>>(cached!);
        }

        public async Task<ProductDto?> GetByIdAsync(string id)
        {
            var cached = await _redis.StringGetAsync($"{PRODUCT_KEY_PREFIX}{id}");
            if (cached.IsNullOrEmpty) return null;

            return JsonSerializer.Deserialize<ProductDto>(cached!);
        }

        public async Task SetAllAsync(IEnumerable<ProductDto> products)
        {
            await _redis.StringSetAsync(
                ALL_PRODUCTS_KEY,
                JsonSerializer.Serialize(products),
                TimeSpan.FromMinutes(_ttlMinutes)
            );

        }

        public async Task SetByIdAsync(ProductDto product)
        {
            await _redis.StringSetAsync(
                $"{PRODUCT_KEY_PREFIX}{product.Id}",
                JsonSerializer.Serialize(product),
                TimeSpan.FromMinutes(_ttlMinutes)
            );

        }
    }
}
