using System;
using System.Collections.Generic;
using System.Text;

namespace ShopApparel.Products.Application.Commands
{
    public class AddCategoriesCommand
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public string SmallImageUrl { get; set; }

        public string LargeImageUrl { get; set; }

        public int DisplayOrder { get; set; }

        public bool IsActive { get; set; }

        public int[]? ParentCategoryId { get; set; }

        public int CountOfProducts { get; set; }
    }
}
