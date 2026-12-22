using System;
using System.Collections.Generic;
using System.Text;

namespace ShopApparel.Products.Domain.Inventory
{
    public class Inventory
    {
        public Guid Id { get; set; }
        public long ProductId { get; set; }
        public int TotalQuantity { get; set; }
        public int ReservedQuantity { get; set; }
        public int ReorderLevel { get; set; }
        public int AvailableQuantity => TotalQuantity - ReservedQuantity;
    }
}
