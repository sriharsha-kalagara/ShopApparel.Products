using ShopApparel.Products.Application.Interface;
using ShopApparel.Products.Domain.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopApparel.Products.Application.ProductsHandlers
{
    public class DeleteProductsHandler(IProductsRepository productsRepository)
    {
        public async Task<DeleteProductsResponse> Handle(DeleteProductsRequest deleteProductsRequest,CancellationToken cancellationToken=default)
        {
            try
            {
                var deleted = await productsRepository.DeleteProductAsync(deleteProductsRequest, cancellationToken);
                return new DeleteProductsResponse
                {
                    IsDeleted = deleted
                };
            }
            catch(Exception ex)
            {
                throw;
            }
        }
    }
}
