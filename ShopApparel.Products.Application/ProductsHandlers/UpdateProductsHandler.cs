using ShopApparel.Products.Application.Interface;
using ShopApparel.Products.Domain.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopApparel.Products.Application.ProductsHandlers
{
    public class UpdateProductsHandler(IProductsRepository productsRepository)
    {
        public async Task<Product> Handle(UpdateProductsRequest updateProductsRequest,CancellationToken cancellationToken=default)
        {
            try
            {
                return await productsRepository.UpdateProducts(updateProductsRequest, cancellationToken);
            }
            catch(Exception ex)
            {
                throw;
            }
        }
    }
}
