using RealState.Common.DTOs.PropertyImages;
using RealState.Common.DTOs.PropertyTrace;

namespace RealState.Common.DTOs.Properties;

public class PropertyDTO
{
    public int IdProperty { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string CodeInternal { get; set; } = string.Empty;
    public int Year { get; set; }

    public string OwnerFullName { get; set; } = string.Empty;

    public IEnumerable<PropertyImageDTO> Images { get; set; } = [];
    public IEnumerable<PropertyTraceDTO> Traces { get; set; } = [];
}
