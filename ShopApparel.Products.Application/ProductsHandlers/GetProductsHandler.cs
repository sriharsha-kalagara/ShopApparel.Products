using ShopApparel.Products.Application.Interface;
using ShopApparel.Products.Domain.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopApparel.Products.Application.ProductsHandlers
{
    public class GetProductsHandler(IProductsRepository productsRepository)
    {
        public async Task<GetProductsResponse> Handle(GetProductsRequest request,CancellationToken cancellationToken=default)
        {
            try
            {
                var result = await productsRepository.GetProducts(cancellationToken).ConfigureAwait(false);
                return new GetProductsResponse
                {
                    Products = result ?? new List<Product>()
                };
            }
            catch (Exception ex) {
                throw;
            }
        }
    }
}
