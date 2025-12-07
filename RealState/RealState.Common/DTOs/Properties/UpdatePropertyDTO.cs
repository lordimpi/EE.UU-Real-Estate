using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace RealState.Common.DTOs.Properties;

public class UpdatePropertyDTO
{
    [Required(ErrorMessage = "El ID de la propiedad es obligatorio.")]
    public int IdProperty { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "La dirección es obligatoria.")]
    [MaxLength(200)]
    public string Address { get; set; } = string.Empty;

    [MaxLength(500, ErrorMessage = "Máximo 500 caracteres.")]
    public string? Description { get; set; }

    [Range(1, 99999, ErrorMessage = "Área inválida.")]
    public double? Area { get; set; }

    [Range(0, 50, ErrorMessage = "Número inválido de habitaciones.")]
    public int? Rooms { get; set; }

    [Range(0, 50, ErrorMessage = "Número inválido de baños.")]
    public int? Bathrooms { get; set; }

    [JsonIgnore]
    public string ModifyBy { get; set; } = string.Empty;
}
