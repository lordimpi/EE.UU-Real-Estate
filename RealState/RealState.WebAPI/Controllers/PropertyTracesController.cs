using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealState.Bussiness.Services.Contracts;
using RealState.Common.DTOs.PropertyTrace;
using RealState.WebAPI.Models;

namespace RealState.WebAPI.Controllers;

[Route("api/v1/[controller]")]
[ApiController]
[Authorize]
public class PropertyTracesController : ControllerBase
{
    private readonly IPropertyTraceService _traceService;
    private readonly ILogger<PropertyTracesController> _logger;

    public PropertyTracesController(
        IPropertyTraceService traceService,
        ILogger<PropertyTracesController> logger)
    {
        _traceService = traceService;
        _logger = logger;
    }

    [HttpGet("{propertyId:int}")]
    public async Task<IActionResult> GetByPropertyId(int propertyId)
    {
        _logger.LogInformation("Obteniendo historial de la propiedad {PropertyId}", propertyId);

        var traces = await _traceService.GetByPropertyIdAsync(propertyId);

        if (!traces.Any())
        {
            return Ok(ApiResponse<string>.Fail("No hay historial para esta propiedad"));
        }

        return Ok(ApiResponse<IEnumerable<PropertyTraceDTO>>.Ok(
            traces,
            "Historial obtenido correctamente"
        ));
    }

    [HttpPost]
    public async Task<IActionResult> AddTrace([FromBody] AddTraceDTO dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<string>.Fail("Datos inválidos"));

        _logger.LogInformation("Agregando traza a propiedad {IdProperty}", dto.IdProperty);

        var success = await _traceService.AddTraceAsync(dto);

        if (!success)
        {
            _logger.LogError("Error al agregar traza {@Dto}", dto);
            return StatusCode(500, ApiResponse<string>.Fail("No se pudo agregar la traza"));
        }

        return Ok(ApiResponse<string>.Ok("Traza agregada correctamente"));
    }
}