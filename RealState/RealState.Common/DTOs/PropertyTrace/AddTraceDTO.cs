using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace RealState.Common.DTOs.PropertyTrace;

public class AddTraceDTO
{
    [Required(ErrorMessage = "El ID de la propiedad es obligatorio.")]
    public int IdProperty { get; set; }

    [Required(ErrorMessage = "El nombre del movimiento es obligatorio.")]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Debe especificar un valor.")]
    [Range(1, double.MaxValue, ErrorMessage = "El valor debe ser mayor a 0.")]
    public decimal Value { get; set; }

    [Required(ErrorMessage = "Debe especificar un impuesto.")]
    [Range(0, double.MaxValue, ErrorMessage = "El impuesto no puede ser negativo.")]
    public decimal Tax { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    [JsonIgnore]
    public string CreatedBy { get; set; } = string.Empty;
}
