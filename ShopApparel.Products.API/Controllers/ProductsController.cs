using Microsoft.AspNetCore.Mvc;
using ShopApparel.Products.Application.Products.Queries;

namespace ShopApparel.Products.API.Controllers;

[ApiController]
[Route("api/products")]
public sealed class ProductsController(GetProductsHandler getProductsHandler) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var products = await getProductsHandler.HandleAsync(new GetProductsQuery(), cancellationToken);
        return Ok(products);
    }
}