namespace AlfaChemMVC.Models
{
    public class ProductCategory
    {
        public string Slug { get; set; } = "";
        public string Name { get; set; } = "";
        public string Group { get; set; } = "";
        public string? Image { get; set; }
        public List<ProductItem> Items { get; set; } = new();
    }
}
