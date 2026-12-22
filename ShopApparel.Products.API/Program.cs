
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using OpenTelemetry.Trace;
using ShopApparel.Products.API.Middleware;
using ShopApparel.Products.API.Telemetry;
using ShopApparel.Products.Application;
using ShopApparel.Products.Infrastructure;
using System.Text.Json;

namespace ShopApparel.Products.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            
            var builder = WebApplication.CreateBuilder(args);

            Startup startup = new Startup(builder.Configuration);
            startup.AddAzureMonitor(builder);
            startup.ConfigServices(builder.Services);
            builder.Services.AddOpenApi();

            startup.ConfigureWolverine(builder);

            var app = builder.Build();

            startup.ConfigureMiddleware(app);

            app.Run();
        }
    }
}
