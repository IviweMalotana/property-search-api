namespace PropertySearchAPI.Models
{
    public class ProductCatalogItem
    {
        public string Sku { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Supplier { get; set; } = string.Empty;
        public string SupplierItemNumber { get; set; } = string.Empty;
        public string ProductType { get; set; } = string.Empty;
        public string ShapeStyle { get; set; } = string.Empty;
        public string Size { get; set; } = string.Empty;
        public string ColorVariant { get; set; } = string.Empty;
        public string BaseBodyColor { get; set; } = string.Empty;
        public string BaseBodyFinish { get; set; } = string.Empty;
        public string LidCapColor { get; set; } = string.Empty;
        public string LidCapFinish { get; set; } = string.Empty;
        public string LidCapMaterial { get; set; } = string.Empty;
        public string ClosureType { get; set; } = string.Empty;
        public string BodyMaterial { get; set; } = string.Empty;
        public string Accessories { get; set; } = string.Empty;
        public string UnitPriceCny { get; set; } = string.Empty;
        public string Moq { get; set; } = string.Empty;
        public string SourceUrl { get; set; } = string.Empty;
        public string DateAdded { get; set; } = string.Empty;
        public string ImageFilename { get; set; } = string.Empty;
        public string ImageFolder { get; set; } = string.Empty;
        public string ImageVariant { get; set; } = string.Empty;
        public string ImageWhiteUrl { get; set; } = string.Empty;
        public string ImageTransparentUrl { get; set; } = string.Empty;
        public string ImageLocalPath { get; set; } = string.Empty;
        public bool ImageAvailableLocally { get; set; }
    }
}
