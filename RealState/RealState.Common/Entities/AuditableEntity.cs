namespace RealState.Common.Entities;

public abstract class AuditableEntity
{
    public string? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }

    public string? ModifiedBy { get; set; }
    public DateTime? ModifiedAt { get; set; }

    /// <summary>
    /// Situación del registro: A = Active, I = Inactive
    /// </summary>
    public string Status { get; set; } = "A";
}