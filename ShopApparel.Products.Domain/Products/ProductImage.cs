using System;
using System.Collections.Generic;
using System.Text;

namespace ShopApparel.Products.Domain.Products
{
    public class ProductImage
    {
        public Guid? Id { get; set; }
        public byte[]? Image { get; set; }
        public string? ImageUrl { get; set; }
        public string? ContentType { get; set; }
        public int? Order { get; set; }
    }
}
