using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;
using System.Text.Json.Serialization.Metadata;

namespace ShopApparel.Products.API.Middleware
{
    public static class OpenApiExtensions
    {
        public static void AddApiDocumentation(this IServiceCollection services, IList<string> openApiServers)
        {
            services.AddOpenApi("swagger", options =>
            {
                options.CreateSchemaReferenceId = CreateSchemaReferenceId;
                options.OpenApiVersion = Microsoft.OpenApi.OpenApiSpecVersion.OpenApi3_0;
                options.AddDocumentTransformer((document, _, _) =>
                {
                    if(openApiServers?.Count>0)
                    {
                        document.Servers = [..openApiServers.Select(s => new OpenApiServer { Url = s})];
                    }

                    document.Info = new OpenApiInfo()
                    {
                        Title = "Products.API",
                        Version = "1.0.0"
                    };
                    return Task.CompletedTask;
                });
            });
        }

        private static string? CreateSchemaReferenceId(JsonTypeInfo jsonTypeInfo)
        {
            var type = jsonTypeInfo.Type;
            if(!type.IsNested)
            {
                return OpenApiOptions.CreateDefaultSchemaReferenceId(jsonTypeInfo);
            }
            var names = new Stack<string>();

            for(var current = type; current is not null; current = current.DeclaringType)
            {
                var name = current.Name;
                var tickIndex = name.IndexOf('`', StringComparison.OrdinalIgnoreCase);
                names.Push(tickIndex >= 0 ? name[..tickIndex] : name);
            }
            return string.Join('.', names);
        }
    }
}
