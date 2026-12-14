using ShopApparel.Products.Application.Abstractions;
using ShopApparel.Products.Domain;

namespace ShopApparel.Products.Application.Products.Queries;

public sealed class GetProductsHandler(IProductRepository productRepository)
{
    public Task<IReadOnlyList<Product>> HandleAsync(
        GetProductsQuery _,
        CancellationToken cancellationToken = default) =>
        productRepository.GetAllAsync(cancellationToken);
}