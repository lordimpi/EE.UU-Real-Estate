using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealState.Bussiness.Services.Contracts;
using RealState.Common.DTOs.PropertyImages;
using RealState.WebAPI.Models;

namespace RealState.WebAPI.Controllers;

[Route("api/v1/[controller]")]
[ApiController]
[Authorize]
public class PropertyImagesController : ControllerBase
{
    private readonly IPropertyImageService _imageService;
    private readonly ILogger<PropertyImagesController> _logger;

    public PropertyImagesController(
        IPropertyImageService imageService,
        ILogger<PropertyImagesController> logger)
    {
        _imageService = imageService;
        _logger = logger;
    }

    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> AddImage([FromForm] AddImageDTO dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<string>.Fail("Datos inválidos"));

        _logger.LogInformation("Agregando imagen a propiedad {PropertyId}", dto.IdProperty);

        var success = await _imageService.AddImageAsync(dto);

        if (!success)
        {
            _logger.LogError("Error al agregar imagen {@Dto}", dto);
            return StatusCode(500, ApiResponse<string>.Fail("No se pudo agregar la imagen"));
        }

        return Ok(ApiResponse<string>.Ok("Imagen agregada correctamente"));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteImage(int id)
    {
        _logger.LogInformation("Eliminando imagen con ID {ImageId}", id);

        var success = await _imageService.DeleteAsync(id);

        if (!success)
        {
            _logger.LogError("Error al eliminar imagen ID {ImageId}", id);
            return StatusCode(500, ApiResponse<string>.Fail("No se pudo eliminar la imagen"));
        }

        return Ok(ApiResponse<string>.Ok("Imagen eliminada correctamente"));
    }
}