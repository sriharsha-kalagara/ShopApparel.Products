using ShopApparel.Products.Application.Interface;
using ShopApparel.Products.Domain.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopApparel.Products.Application.Handlers
{
    public class CreateProductHandler(IProductsRepository productsRepository)
    {
        public async Task<Product> Handle(CreateProductRequest request,CancellationToken cancellationToken = default)
        { 
            var response = await productsRepository.InsertProducts(request);
            return response;
        }
    }
}
