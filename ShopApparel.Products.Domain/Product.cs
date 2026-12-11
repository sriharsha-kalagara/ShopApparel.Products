namespace ShopApparel.Products.Domain
{
    public class Product
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public List<DigitalMedia> DigitalMedia { get; set; }

        public decimal Price { get; set; }

        public decimal? SalePrice { get; set; }

        public string Currency { get; set; }

        public int[] ColorCode { get; set; }

        public int[] SizeCode { get; set; }

        public string[] Tags { get; set; }

        public string[] Materials { get; set; }

        public string[] ProductDescription { get; set; }

    }
}
