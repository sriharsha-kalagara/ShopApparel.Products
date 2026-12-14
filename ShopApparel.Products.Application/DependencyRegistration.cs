using Microsoft.Extensions.DependencyInjection;

namespace ShopApparel.Products.Application
{
    public static class DependencyRegistration
    {
        public static IServiceCollection AddProductsApplication(this IServiceCollection services)
        {
            services.AddScoped<Handlers.GetCategoriesHandler>();
            services.AddScoped<Products.Queries.GetProductsHandler>();
            return services;
        }
    }
}
