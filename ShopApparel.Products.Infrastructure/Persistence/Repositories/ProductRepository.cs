using Microsoft.EntityFrameworkCore;
using ShopApparel.Products.Application.Abstractions;
using ShopApparel.Products.Domain;
using ShopApparel.Products.Infrastructure.Persistence;

namespace ShopApparel.Products.Infrastructure.Persistence.Repositories;

public sealed class ProductRepository(ProductsDbContext dbContext) : IProductRepository
{
    public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Products.AsNoTracking().OrderBy(product => product.Name).ToListAsync(cancellationToken);

    public Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        dbContext.Products.AsNoTracking().FirstOrDefaultAsync(product => product.Id == id, cancellationToken);
}