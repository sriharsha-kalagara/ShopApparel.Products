namespace ShopApparel.Products.Domain
{
    public class ParentCategories : SeoData
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public List<DigitalMedia> DigitalMedia { get; set; }

        public int DisplayOrder { get; set; }

        public bool IsActive { get; set; }

    }
}
