using ShopApparel.Products.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopApparel.Products.Domain.Products
{
    public class Product
    {
        public Guid Id { get; set; }
        public string CategoryId { get; set; }
        public long ProductId { get; set; }
        public string? DesignId { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Gender { get; set; }
        public string? Color { get; set; }
        public string? Size { get; set; }
        public decimal? Price { get; set; }
        public string? SKU { get; set; }
        public ProductStatus productStatus { get; set; } = ProductStatus.Inactive;
        public IReadOnlyList<ProductImage>? Images { get; set; }
        public DateTime? CreatedAt{ get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
