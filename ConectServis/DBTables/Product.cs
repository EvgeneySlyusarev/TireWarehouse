using SQLite;

public class Product
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string? TitleTires { get; set; }
    public string? ModelTires { get; set; }
    public decimal? PriseUsedTires { get; set; }
    public string? WidthTires { get; set; }
    public string? HeightTires { get; set; }
    public string? DiametrTires { get; set; }
    public string SerialNumber { get; set; } = string.Empty;
    public string? DOT { get; set; }
    public string? ResidualTreadDepth { get; set; }

    public string? ImageTread { get; set; }
    public string? ImageSide { get; set; }
    public string? ImageDOT { get; set; }
    public string? ImageSerialNumber { get; set; }
    public string? ImageRepair1 { get; set; }
    public string? ImageRepair2 { get; set; }
    public string? ImageRepair3 { get; set; }
    public string? Description { get; set; }

    public string UserId { get; set; }
    public string CompanyId { get; set; }

    public bool IsSynced { get; set; }
    public string? FirebaseKey { get; set; }
    public DateTime? LastUpdated { get; set; }

    public Product()
    {
        IsSynced = false;
    }
}
