using ShopApparel.Products.Domain.Products;

namespace ShopApparel.Products.Application.Interface
{
    public interface IProductsRepository
    {
        Task<List<Product>?> GetProducts(CancellationToken cancellationToken = default);
        Task<Product?> InsertProducts(Product product, CancellationToken cancellationToken = default);
        Task<Product?> UpdateProducts(Product product, CancellationToken cancellationToken = default);
        Task<bool> DeleteProductAsync(Product product, CancellationToken cancellationToken = default);
    }
}
