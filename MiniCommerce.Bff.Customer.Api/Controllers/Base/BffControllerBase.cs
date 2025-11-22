using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MiniCommerce.Bff.Customer.Application.DTOs;

namespace MiniCommerce.Bff.Customer.Api.Controllers.Base
{

    [ApiController]
    public abstract class BffControllerBase : ControllerBase
    {
        protected IActionResult FromBffResponse<T>(BffResponse<T> response)
        {
            if (response.Success)
                return StatusCode(response.StatusCode, response.Data);

            return StatusCode(response.StatusCode, new
            {
                success = false,
                error = response.Error
            });
        }
    }
}
