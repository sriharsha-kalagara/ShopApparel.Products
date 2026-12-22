using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ShopApparel.Products.Application.Interface;
using ShopApparel.Products.Infrastructure.Cosmos;

namespace ShopApparel.Products.Infrastructure;

public static class DependencyRegistration
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddCosmos(configuration);
        services.AddScoped<IProductsRepository, ProductsRepository>();

        return services;
    }

    private static void AddCosmos(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<CosmosClient>(sp =>
        {
            var connectionString = "";
            return new CosmosClient(connectionString);
        });
    }
}