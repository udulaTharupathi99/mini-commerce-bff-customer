using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniCommerce.Bff.Customer.Application.Settings
{
    public class RedisSettings
    {
        public string ConnectionString { get; set; } = string.Empty;
        public int DefaultExpiryMinutes { get; set; } = 30;
    }
}
