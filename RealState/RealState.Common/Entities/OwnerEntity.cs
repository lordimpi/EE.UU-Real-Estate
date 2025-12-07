using Microsoft.AspNetCore.Identity;

namespace RealState.Common.Entities;

public class OwnerEntity : IdentityUser
{
    public string Name { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string? Photo { get; set; }
    public DateTime Birthday { get; set; }

    public string? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? ModifiedBy { get; set; }
    public DateTime? ModifiedAt { get; set; }
    public string Status { get; set; } = "A";

    public ICollection<PropertyEntity> Properties { get; set; } = [];
}