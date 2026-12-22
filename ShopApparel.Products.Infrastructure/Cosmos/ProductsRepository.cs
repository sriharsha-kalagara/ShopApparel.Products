using Microsoft.Azure.Cosmos;
using ShopApparel.Products.Application.Interface;
using ShopApparel.Products.Domain.Products;

namespace ShopApparel.Products.Infrastructure.Cosmos
{
    public class ProductsRepository(CosmosClient cosmosClient): IProductsRepository
    {
        // we have to handle this to get all products and with ProductID & CategoryId
        public async Task<List<Product>?> GetProducts(CancellationToken cancellationToken = default)
        {
            try
            {
                var container = cosmosClient.GetContainer("", "");
                QueryDefinition queryDefinition = new QueryDefinition("");
                var iterator = container.GetItemQueryIterator<Product>(queryDefinition);
                var results = new List<Product>();

                while(iterator.HasMoreResults)
                {
                    var response = await iterator.ReadNextAsync(cancellationToken);
                    results.AddRange(response.Resource);
                }
                return results.Any() ? results : new List<Product>();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<Product?> InsertProducts(Product product,CancellationToken cancellationToken = default)
        {
            try
            {
                var container = cosmosClient.GetContainer("", "");
                // Ensure product.id and product.category (partition key) are set
                var response = await container.CreateItemAsync(
                    item: product,
                    partitionKey: new PartitionKey(product.ProductId),cancellationToken:cancellationToken);

                return response;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<Product?> UpdateProducts(Product product, CancellationToken cancellationToken = default)
        {
            try
            {
                var container = cosmosClient.GetContainer("", "");

                ItemResponse<Product> response =
                    await container.UpsertItemAsync(product, new PartitionKey(product.ProductId), cancellationToken: cancellationToken);

                Product updatedProduct = response.Resource;

                return updatedProduct;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<bool> DeleteProductAsync(Product product,CancellationToken cancellationToken=default)
        {
            try
            {
                var container = cosmosClient.GetContainer("dbName", "containerName");

                var response = await container.DeleteItemAsync<Product>(
                    id: "",
                    partitionKey: new PartitionKey(product.ProductId),
                    cancellationToken: cancellationToken
                );

                return response.StatusCode == System.Net.HttpStatusCode.Accepted;
            }
            catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return false; 
            }

            catch(Exception ex)
            {
                throw ;
            }
        }
    }
}
