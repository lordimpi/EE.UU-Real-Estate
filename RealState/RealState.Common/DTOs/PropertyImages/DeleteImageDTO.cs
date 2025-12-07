using System.ComponentModel.DataAnnotations;

namespace RealState.Common.DTOs.PropertyImages;

public class DeleteImageDTO
{
    [Required(ErrorMessage = "Debe especificar el ID de la imagen.")]
    public int IdPropertyImage { get; set; }
}