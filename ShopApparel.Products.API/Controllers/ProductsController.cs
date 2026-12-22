using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShopApparel.Products.Domain;
using ShopApparel.Products.Domain.Products;
using Wolverine;

namespace ShopApparel.Products.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController(IMessageBus messageBus) : ControllerBase
    {
        [HttpGet]
        [Route("products")]
        public async Task<ActionResult<GetProductsResponse>> GetProducts()
        {
            var result = await messageBus.InvokeAsync<GetProductsResponse>(new GetProductsRequest());
            if (result == null) return NoContent();
            return Ok(result);
        }
        [HttpGet]
        [Route("products/{id}")]
        public async Task<ActionResult<GetProductsResponse>> GetProduct(string id)
        {
            var request = new GetProductsRequest { Id = id };
            var result = await messageBus.InvokeAsync<GetProductsResponse>(request);
            if (result == null) return NoContent();
            return Ok(result);
        }

        [HttpPost]
        [Route("products")]
        public async Task<ActionResult<CreateProductResponse>> CreateProduct([FromBody] CreateProductRequest createProductRequest)
        {
            var result = await messageBus.InvokeAsync<CreateProductResponse>(createProductRequest);
            return CreatedAtAction(nameof(CreateProductRequest),result);
        }

        [HttpPut]
        [Route("products/{id}")]
        public async Task<ActionResult<Product>> UpdateProduct([FromBody] UpdateProductsRequest updateProductsRequest)
        {
            var updated = await messageBus.InvokeAsync<Product>(updateProductsRequest);

            if (updated == null)
                return NotFound();

            return Ok(updated);
        }

        [HttpDelete]
        [Route("products/{id}")]
        public async Task<ActionResult<DeleteProductsResponse>> DeleteProduct(DeleteProductsRequest deleteProductsRequest)
        {
            var deleted = await messageBus.InvokeAsync<DeleteProductsResponse>(deleteProductsRequest);


            return Ok(deleted); 
        }
    }
}
