namespace RealState.Common.Entities;

public class PropertyTraceEntity : AuditableEntity
{
    public int IdPropertyTrace { get; set; }

    public DateTime DateSale { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Value { get; set; }
    public decimal Tax { get; set; }
    public string? Notes { get; set; }

    public int IdProperty { get; set; }
    public PropertyEntity Property { get; set; } = null!;
}