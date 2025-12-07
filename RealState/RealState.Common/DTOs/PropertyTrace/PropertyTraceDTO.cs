namespace RealState.Common.DTOs.PropertyTrace;

public class PropertyTraceDTO
{
    public int IdPropertyTrace { get; set; }
    public DateTime DateSale { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Value { get; set; }
    public decimal Tax { get; set; }
    public string? Notes { get; set; }
}