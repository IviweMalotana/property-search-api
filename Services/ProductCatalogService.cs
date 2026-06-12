using Newtonsoft.Json;
using PropertySearchAPI.Models;

namespace PropertySearchAPI.Services
{
    public class ProductCatalogService
    {
        private readonly IWebHostEnvironment _env;
        private List<ProductCatalogItem>? _cache;
        private readonly object _lock = new();

        public ProductCatalogService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public List<ProductCatalogItem> GetAll()
        {
            if (_cache != null) return _cache;

            lock (_lock)
            {
                if (_cache != null) return _cache;

                var path = Path.Combine(_env.ContentRootPath, "Data", "products_catalog.json");

                if (!File.Exists(path))
                    return new List<ProductCatalogItem>();

                var json = File.ReadAllText(path);
                var raw = JsonConvert.DeserializeObject<List<RawProduct>>(json) ?? new();

                var imagesRoot = Path.Combine(_env.ContentRootPath, "Data", "Images");

                _cache = raw.Select(r =>
                {
                    var localPath = !string.IsNullOrEmpty(r.image_folder) && !string.IsNullOrEmpty(r.image_variant)
                        ? Path.Combine(imagesRoot, r.image_folder, $"{r.image_variant}.png")
                        : null;

                    return new ProductCatalogItem
                    {
                        Sku = r.sku ?? string.Empty,
                        Name = r.name ?? string.Empty,
                        Supplier = r.supplier ?? string.Empty,
                        SupplierItemNumber = r.supplier_item_number ?? string.Empty,
                        ProductType = r.product_type ?? string.Empty,
                        ShapeStyle = r.shape_style ?? string.Empty,
                        Size = r.size ?? string.Empty,
                        ColorVariant = r.color_variant ?? string.Empty,
                        BaseBodyColor = r.base_body_color ?? string.Empty,
                        BaseBodyFinish = r.base_body_finish ?? string.Empty,
                        LidCapColor = r.lid_cap_color ?? string.Empty,
                        LidCapFinish = r.lid_cap_finish ?? string.Empty,
                        LidCapMaterial = r.lid_cap_material ?? string.Empty,
                        ClosureType = r.closure_type ?? string.Empty,
                        BodyMaterial = r.body_material ?? string.Empty,
                        Accessories = r.accessories ?? string.Empty,
                        UnitPriceCny = r.unit_price_cny ?? string.Empty,
                        Moq = r.moq ?? string.Empty,
                        SourceUrl = r.source_url ?? string.Empty,
                        DateAdded = r.date_added ?? string.Empty,
                        ImageFilename = r.image_filename ?? string.Empty,
                        ImageFolder = r.image_folder ?? string.Empty,
                        ImageVariant = r.image_variant ?? string.Empty,
                        ImageWhiteUrl = r.image_white_url ?? string.Empty,
                        ImageTransparentUrl = r.image_transparent_url ?? string.Empty,
                        ImageLocalPath = localPath != null
                            ? Path.GetRelativePath(_env.ContentRootPath, localPath).Replace('\\', '/')
                            : string.Empty,
                        ImageAvailableLocally = localPath != null && File.Exists(localPath),
                    };
                }).ToList();

                return _cache;
            }
        }

        public ProductCatalogItem? GetBySku(string sku) =>
            GetAll().FirstOrDefault(p => string.Equals(p.Sku, sku, StringComparison.OrdinalIgnoreCase));

        public List<ProductCatalogItem> GetByFamily(string folder) =>
            GetAll().Where(p => string.Equals(p.ImageFolder, folder, StringComparison.OrdinalIgnoreCase)).ToList();

        public List<string> GetFamilies() =>
            GetAll()
                .Where(p => !string.IsNullOrEmpty(p.ImageFolder))
                .Select(p => p.ImageFolder)
                .Distinct()
                .OrderBy(x => x)
                .ToList();

        // Matches the JSON property names in products_catalog.json
        private class RawProduct
        {
            public string? sku { get; set; }
            public string? name { get; set; }
            public string? supplier { get; set; }
            public string? supplier_item_number { get; set; }
            public string? product_type { get; set; }
            public string? shape_style { get; set; }
            public string? size { get; set; }
            public string? color_variant { get; set; }
            public string? base_body_color { get; set; }
            public string? base_body_finish { get; set; }
            public string? lid_cap_color { get; set; }
            public string? lid_cap_finish { get; set; }
            public string? lid_cap_material { get; set; }
            public string? closure_type { get; set; }
            public string? body_material { get; set; }
            public string? accessories { get; set; }
            public string? unit_price_cny { get; set; }
            public string? moq { get; set; }
            public string? source_url { get; set; }
            public string? date_added { get; set; }
            public string? image_filename { get; set; }
            public string? image_folder { get; set; }
            public string? image_variant { get; set; }
            public string? image_white_url { get; set; }
            public string? image_transparent_url { get; set; }
            public string? image_local_path { get; set; }
        }
    }
}
