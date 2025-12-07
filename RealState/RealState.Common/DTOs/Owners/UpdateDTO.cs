using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace RealState.Common.DTOs.Owners;

public class UpdateDTO
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MaxLength(150, ErrorMessage = "El nombre no puede superar los 150 caracteres.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "El apellido es obligatorio.")]
    [MaxLength(150, ErrorMessage = "El apellido no puede superar los 150 caracteres.")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "La dirección es obligatoria.")]
    [MaxLength(200, ErrorMessage = "La dirección no puede superar los 200 caracteres.")]
    public string Address { get; set; } = string.Empty;

    public DateTime Birthday { get; set; }

    public IFormFile? Photo { get; set; }
}
