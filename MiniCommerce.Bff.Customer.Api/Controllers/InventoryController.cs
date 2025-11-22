using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MiniCommerce.Bff.Customer.Api.Controllers.Base;
using MiniCommerce.Bff.Customer.Application.Interfaces;

namespace MiniCommerce.Bff.Customer.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class InventoryController : BffControllerBase
    {
        private readonly IInventoryServiceClient _inventory;
        private readonly IProductCacheService _cache;

        public InventoryController(IInventoryServiceClient inventory, IProductCacheService cache)
        {
            _inventory = inventory;
            _cache = cache;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            // 1. Try Redis first
            var cached = await _cache.GetAllAsync();
            if (cached != null)
                return Ok(cached);

            // 2. Fallback to Inventory Service
            var resp = await _inventory.GetProductsAsync();
            if (!resp.Success)
                return FromBffResponse(resp);

            // 3. Save to Redis
            await _cache.SetAllAsync(resp.Data!);

            return Ok(resp.Data);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            // 1. Check Redis
            var cached = await _cache.GetByIdAsync(id);
            if (cached != null)
                return Ok(cached);

            // 2. Inventory Service
            var resp = await _inventory.GetProductByIdAsync(id);
            if (!resp.Success)
                return FromBffResponse(resp);

            if (resp.Data != null)
                await _cache.SetByIdAsync(resp.Data);

            return Ok(resp.Data);
        }
    }
}
