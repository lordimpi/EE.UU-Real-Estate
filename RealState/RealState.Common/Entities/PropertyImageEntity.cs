namespace RealState.Common.Entities;

public class PropertyImageEntity : AuditableEntity
{
    public int IdPropertyImage { get; set; }

    public string File { get; set; } = string.Empty;
    public bool Enabled { get; set; }
    public int Order { get; set; } = 1;

    public int IdProperty { get; set; }
    public PropertyEntity Property { get; set; } = null!;
}
