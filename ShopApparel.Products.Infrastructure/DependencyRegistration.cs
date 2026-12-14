using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ShopApparel.Products.Application.Abstractions;
using ShopApparel.Products.Infrastructure.Persistence;
using ShopApparel.Products.Infrastructure.Persistence.Repositories;

namespace ShopApparel.Products.Infrastructure;

public static class DependencyRegistration
{
    public static IServiceCollection AddProductsInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<ProductsDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("ProductsDatabase")));
        services.AddScoped<IProductRepository, ProductRepository>();

        return services;
    }
}