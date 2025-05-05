namespace TireWarehouse.DBTables
{
    public class ProductBuilder
    {
        private readonly Product _product;
        private Dictionary<string, string> CloudinaryIds { get; set; } = new();

        public ProductBuilder()
        {
            _product = new Product();
        }

        public ProductBuilder SetTitle(string? title)
        {
            _product.TitleTires = title;
            return this;
        }

        public ProductBuilder SetModel(string? model)
        {
            _product.ModelTires = model;
            return this;
        }

        public ProductBuilder SetPrice(decimal price)
        {
            _product.PriseUsedTires = price;
            return this;
        }

        public ProductBuilder SetSize(string width, string height, string diameter)
        {
            _product.WidthTires = width;
            _product.HeightTires = height;
            _product.DiametrTires = diameter;
            return this;
        }

        public ProductBuilder SetSerialNumber(string serialNumber)
        {
            _product.SerialNumber = serialNumber;
            return this;
        }

        public ProductBuilder SetDOT(string? dot)
        {
            _product.DOT = dot;
            return this;
        }

        public ProductBuilder SetResidualTreadDepth(string? depth)
        {
            _product.ResidualTreadDepth = depth;
            return this;
        }

        public ProductBuilder SetDescription(string? description)
        {
            _product.Description = description;
            return this;
        }

        public ProductBuilder SetImages(Dictionary<string, string> images)
        {
            _product.ImageTread = images.GetValueOrDefault("ButtonTread");
            _product.ImageSide = images.GetValueOrDefault("ButtonSide");
            _product.ImageDOT = images.GetValueOrDefault("ButtonDOT");
            _product.ImageSerialNumber = images.GetValueOrDefault("ButtonSerialNumber");
            _product.ImageRepair1 = images.GetValueOrDefault("ButtonRepeir1");
            _product.ImageRepair2 = images.GetValueOrDefault("ButtonRepeir2");
            _product.ImageRepair3 = images.GetValueOrDefault("ButtonRepeir3");
            return this;
        }

        public ProductBuilder SetIsSynced(bool isSynced)
        {
            _product.IsSynced = isSynced;
            return this;
        }

        public Product Build()
        {
            _product.LastUpdated = DateTime.UtcNow;
            _product.CloudinaryIds = CloudinaryIds;
            return _product;
        }

        public ProductBuilder SetCloudinaryIds(Dictionary<string, string> cloudinaryIds)
        {
            CloudinaryIds = cloudinaryIds;
            return this;
        }

    }
}
