using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Newtonsoft.Json;
using ShopApparel.Products.API.Middleware;
using ShopApparel.Products.Application.Handlers;
using ShopApparel.Products.Infrastructure;
using Wolverine;

namespace ShopApparel.Products.API
{
    public class Startup(IConfigurationManager configuration)
    {
        private readonly IConfigurationManager configuration = configuration;
        public void ConfigServices(IServiceCollection services)
        {
            services.AddHealthChecks();
            services.AddInfrastructureServices(configuration);
            services.AddControllers();
        }

        public void ConfigureWolverine(WebApplicationBuilder webApplicationBuilder)
        {
            webApplicationBuilder.Host.UseWolverine(opts =>
            {
                opts.Discovery.IncludeAssembly(typeof(Program).Assembly);
                opts.Discovery.IncludeAssembly(typeof(GetProductsHandler).Assembly);
                opts.Discovery.IncludeAssembly(typeof(Infrastructure.DependencyRegistration).Assembly);
                opts.ServiceLocationPolicy = JasperFx.CodeGeneration.Model.ServiceLocationPolicy.AllowedButWarn;
            });
        }
        public void ConfigureMiddleware(WebApplication app)
        {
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

                    await context.Response.WriteAsync(JsonConvert.SerializeObject(response));
                }
            });

            app.MapControllers();
        }
    }
}
