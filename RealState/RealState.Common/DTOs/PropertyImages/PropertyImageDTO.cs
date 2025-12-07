namespace RealState.Common.DTOs.PropertyImages;

public class PropertyImageDTO
{
    public int IdPropertyImage { get; set; }
    public string File { get; set; } = string.Empty;
    public bool Enabled { get; set; }
    public int Order { get; set; }
}