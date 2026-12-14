
using ShopApparel.Products.Application;
using ShopApparel.Products.Infrastructure;
using ShopApparel.Products.Infrastructure.Persistence;
using ShopApparel.Products.API.Middleware;
using ShopApparel.Products.API.Telemetry;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.ApplicationInsights.Extensibility;
using OpenTelemetry.Trace;
using System.Text.Json;

namespace ShopApparel.Products.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            builder.Services.AddApplicationInsightsTelemetry(options =>
            {
                options.ConnectionString = builder.Configuration["ApplicationInsights:ConnectionString"]
                    ?? builder.Configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"];
            });
            builder.Services.AddSingleton<ITelemetryInitializer, ApplicationInsightsTelemetryInitializer>();
            builder.Services.AddProductsApplication();
            builder.Services.AddProductsInfrastructure(builder.Configuration);
            builder.Services.AddOpenTelemetry()
                .WithTracing(tracing =>
                {
                    tracing
                        .AddAspNetCoreInstrumentation()
                        .AddHttpClientInstrumentation()
                        .AddSqlClientInstrumentation()
                        .AddSource("ShopApparel.Products");

                    if (builder.Environment.IsDevelopment())
                    {
                        tracing.AddConsoleExporter();
                    }
                });
            builder.Services.AddHealthChecks()
                .AddDbContextCheck<ProductsDbContext>("products-database");
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            app.UseGlobalExceptionHandler();
            app.UseGlobalTracing();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapHealthChecks("/health", new HealthCheckOptions
            {
                ResponseWriter = async (context, report) =>
                {
                    context.Response.ContentType = "application/json";

                    var response = new
                    {
                        status = report.Status.ToString(),
                        checks = report.Entries.Select(entry => new
                        {
                            name = entry.Key,
                            status = entry.Value.Status.ToString(),
                            duration = entry.Value.Duration.TotalMilliseconds,
                            error = entry.Value.Exception?.Message
                        })
                    };

                    await context.Response.WriteAsync(JsonSerializer.Serialize(response));
                }
            });

            app.MapControllers();

            app.Run();
        }
    }
}
