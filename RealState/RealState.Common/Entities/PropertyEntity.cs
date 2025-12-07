namespace RealState.Common.Entities;

public class PropertyEntity : AuditableEntity
{
    public int IdProperty { get; set; }

    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string CodeInternal { get; set; } = string.Empty;
    public int Year { get; set; }

    public string? Description { get; set; }
    public double? Area { get; set; }
    public int? Rooms { get; set; }
    public int? Bathrooms { get; set; }

    public string IdOwner { get; set; } = string.Empty;
    public OwnerEntity Owner { get; set; } = null!;

    public ICollection<PropertyImageEntity> Images { get; set; } = [];
    public ICollection<PropertyTraceEntity> Traces { get; set; } = [];
}