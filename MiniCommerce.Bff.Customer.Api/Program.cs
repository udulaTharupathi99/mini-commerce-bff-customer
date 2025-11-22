using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MiniCommerce.Bff.Customer.Application.Interfaces;
using MiniCommerce.Bff.Customer.Application.Settings;
using MiniCommerce.Bff.Customer.Infrastructure;
using MiniCommerce.Bff.Customer.Infrastructure.Cache;
using MiniCommerce.Bff.Customer.Infrastructure.Clients;
using StackExchange.Redis;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;
var services = builder.Services;


// JWT AUTHENTICATION
var jwt = config.GetSection("JwtSettings");
var secret = jwt["Secret"];
var issuer = jwt["Issuer"];
var audience = jwt["Audience"];

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;   // BFF runs behind gateway, HTTP is fine
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = issuer,
            ValidAudience = audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret))
        };
    });


services.AddAuthorization();


// CONTROLLERS + SWAGGER
services.AddControllers();
services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});


// CORS
services.AddCors(opt =>
    opt.AddPolicy("AllowCustomerApp",
        b => b.WithOrigins(config["Cors:AllowedOrigins"]!)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials()
));

// Redis
//services.AddSingleton<ProductCacheService>();

// 1. Bind Redis settings
services.Configure<RedisSettings>(config.GetSection("Redis"));
var redisSettings = config.GetSection("Redis").Get<RedisSettings>();

// 2. Register Redis connection
services.AddSingleton<IConnectionMultiplexer>(sp =>
{
    return ConnectionMultiplexer.Connect(redisSettings!.ConnectionString);
});

// 3. Register cache service
services.AddScoped<IProductCacheService, ProductCacheService>();



// TOKEN FORWARDING HANDLER
services.AddHttpContextAccessor();
services.AddTransient<TokenForwardingHandler>();


// HTTP CLIENTS


// Inventory Service
services.AddHttpClient<IInventoryServiceClient, InventoryServiceClient>(client =>
{
    client.BaseAddress = new Uri(config["Services:InventoryService"]!);
})
.AddHttpMessageHandler<TokenForwardingHandler>();

// Order Service
services.AddHttpClient<IOrderServiceClient, OrderServiceClient>(client =>
{
    client.BaseAddress = new Uri(config["Services:OrderService"]!);
})
.AddHttpMessageHandler<TokenForwardingHandler>();



// BUILD + PIPELINE

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


// app.UseHttpsRedirection();

app.UseCors("AllowCustomerApp");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
