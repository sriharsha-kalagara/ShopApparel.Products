using ShopApparel.Products.Application.Interface;
using ShopApparel.Products.Domain.Products;

namespace ShopApparel.Products.Application.ProductsHandlers
{
    public class CreateProductHandler(IProductsRepository productsRepository)
    {
        public async Task<Product> Handle(CreateProductRequest request,CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await productsRepository.InsertProducts(request);
                return response;
            }
            catch(Exception ex)
            {
                throw;
            }
        }
    }
}
