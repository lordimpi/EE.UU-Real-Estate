using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
namespace RealState.Common.DTOs.PropertyImages;

public class AddImageDTO
{
    [Required(ErrorMessage = "El ID de la propiedad es obligatorio.")]
    public int IdProperty { get; set; }

    [Required(ErrorMessage = "Debe adjuntar una imagen.")]
    public IFormFile File { get; set; } = null!;

    [Range(1, 50, ErrorMessage = "El orden debe estar entre 1 y 50.")]
    public int Order { get; set; } = 1;

    [JsonIgnore]
    public string CreatedBy { get; set; } = string.Empty;
}