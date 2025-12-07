using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace RealState.Common.DTOs.Properties;

public class ChangePriceDTO
{
    [Required(ErrorMessage = "El ID de la propiedad es obligatorio.")]
    public int IdProperty { get; set; }

    [Required(ErrorMessage = "El nuevo precio es obligatorio.")]
    [Range(1, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0.")]
    public decimal NewPrice { get; set; }

    [JsonIgnore]
    public string ModifyBy { get; set; } = string.Empty;
}