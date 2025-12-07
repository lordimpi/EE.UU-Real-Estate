using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace RealState.Common.DTOs.Properties;

public class CreatePropertyDTO
{
    [Required(ErrorMessage = "El nombre de la propiedad es obligatorio.")]
    [MaxLength(150, ErrorMessage = "Máximo 150 caracteres.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "La dirección es obligatoria.")]
    [MaxLength(200, ErrorMessage = "Máximo 200 caracteres.")]
    public string Address { get; set; } = string.Empty;

    [Required(ErrorMessage = "El precio es obligatorio.")]
    [Range(1, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0.")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "El código interno es obligatorio.")]
    [MaxLength(50, ErrorMessage = "Máximo 50 caracteres.")]
    public string CodeInternal { get; set; } = string.Empty;

    [Required(ErrorMessage = "El año es obligatorio.")]
    [Range(1900, 2100, ErrorMessage = "Año fuera de rango.")]
    public int Year { get; set; }

    [JsonIgnore]
    public string IdOwner { get; set; } = string.Empty;

    [MaxLength(500, ErrorMessage = "Máximo 500 caracteres.")]
    public string? Description { get; set; }

    [Range(1, 99999, ErrorMessage = "Área inválida.")]
    public double? Area { get; set; }

    [Range(0, 50, ErrorMessage = "Número inválido de habitaciones.")]
    public int? Rooms { get; set; }

    [Range(0, 50, ErrorMessage = "Número inválido de baños.")]
    public int? Bathrooms { get; set; }

    [JsonIgnore]
    public string CreateBy { get; set; } = string.Empty;
}