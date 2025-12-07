using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.EntityFrameworkCore;
using RealState.Bussiness.Services.Contracts;
using RealState.Common.Configurations;
using RealState.Common.DTOs.Properties;
using RealState.Common.Entities;
using RealState.Common.IOptionPattern;
using RealState.Common.Utilities.Files.Azure;
using RealState.WebAPI.Models;

namespace RealState.WebAPI.Controllers;

[Route("api/v1/[controller]")]
[ApiController]
[Authorize]
public class PropertiesController : ControllerBase
{
    private readonly UserManager<OwnerEntity> _userManager;
    private readonly IPropertyService _propertyService;
    private readonly ILogger<PropertiesController> _logger;
    private readonly IAlmacenadorArchivosAzure _almacenadorArchivosAzure;
    private readonly IWebHostEnvironment _env;
    private readonly bool _isBlob;
    private readonly IOutputCacheStore _cacheStore;

    private const string CacheTagProperties = "properties";

    public PropertiesController(
        IPropertyService propertyService,
        ILogger<PropertiesController> logger,
        IAlmacenadorArchivosAzure almacenadorArchivosAzure,
        IGenericOptionsService<FileConfiguration> dbOptionsService,
        IWebHostEnvironment env,
        UserManager<OwnerEntity> userManager,
        IOutputCacheStore cacheStore)
    {
        _propertyService = propertyService;
        _logger = logger;
        _almacenadorArchivosAzure = almacenadorArchivosAzure;
        _isBlob = Convert.ToBoolean(dbOptionsService.GetSnapshotOptions().Blob);
        _env = env;
        _userManager = userManager;
        _cacheStore = cacheStore;
    }

    [HttpGet]
    [OutputCache(PolicyName = "medium", Tags = [CacheTagProperties])]
    public async Task<IActionResult> GetAll([FromQuery] PaginationRequest pagination)
    {
        _logger.LogInformation("Listando propiedades. Page {Page}, PageSize {PageSize}", pagination.Page, pagination.PageSize);

        var query = _propertyService.Query();

        var total = await query.CountAsync();

        var items = await query
            .OrderByDescending(x => x.IdProperty)
            .Skip((pagination.Page - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync();

        if (!_isBlob)
        {
            foreach (var property in items)
            {
                foreach (var img in property.Images)
                {
                    img.File = Path.Combine(
                        _env.ContentRootPath,
                        img.File.Replace("/", Path.DirectorySeparatorChar.ToString())
                    );
                }
            }
        }

        var metadata = new PaginationMetadata
        {
            Page = pagination.Page,
            PageSize = pagination.PageSize,
            TotalItems = total
        };

        return Ok(new ApiResponse<IEnumerable<PropertyDTO>>
        {
            Success = true,
            Data = items,
            Pagination = metadata
        });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        _logger.LogInformation("Obteniendo propiedad con ID {Id}", id);

        var result = await _propertyService.GetByIdAsync(id);

        if (result == null)
        {
            return NotFound(ApiResponse<string>.Fail("Propiedad no encontrada"));
        }

        if (_isBlob)
        {
            foreach (var img in result.Images)
            {
                var parts = img.File.Split('/');
                img.File = _almacenadorArchivosAzure
                    .GenerarSasLectura(parts[0], parts[1], TimeSpan.FromMinutes(10))
                    .ToString();
            }
        }

        return Ok(ApiResponse<PropertyDTO>.Ok(result, "Propiedad obtenida correctamente"));
    }

    [HttpGet("filter")]
    public async Task<IActionResult> Filter(
        [FromQuery] PaginationRequest pagination,
        [FromQuery] string? name,
        [FromQuery] string? address,
        [FromQuery] string? code,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        [FromQuery] int? year,
        [FromQuery] string? owner)
    {
        _logger.LogInformation("Aplicando filtros a propiedades...");

        var query = _propertyService.Query();

        if (!string.IsNullOrWhiteSpace(name))
            query = query.Where(x => x.Name.Contains(name));

        if (!string.IsNullOrWhiteSpace(address))
            query = query.Where(x => x.Address.Contains(address));

        if (!string.IsNullOrWhiteSpace(code))
            query = query.Where(x => x.CodeInternal.Contains(code));

        if (minPrice.HasValue)
            query = query.Where(x => x.Price >= minPrice);

        if (maxPrice.HasValue)
            query = query.Where(x => x.Price <= maxPrice);

        if (year.HasValue)
            query = query.Where(x => x.Year == year);

        if (!string.IsNullOrWhiteSpace(owner))
            query = query.Where(x => x.OwnerFullName.Contains(owner));

        var total = await query.CountAsync();

        var items = await query
            .OrderByDescending(x => x.IdProperty)
            .Skip((pagination.Page - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync();

        var metadata = new PaginationMetadata
        {
            Page = pagination.Page,
            PageSize = pagination.PageSize,
            TotalItems = total
        };

        return Ok(new ApiResponse<IEnumerable<PropertyDTO>>
        {
            Success = true,
            Data = items,
            Pagination = metadata
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePropertyDTO dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<string>.Fail("Datos inválidos"));

        var userId = _userManager.GetUserId(User);

        if (string.IsNullOrEmpty(userId))
            return Unauthorized(ApiResponse<string>.Fail("Usuario no autenticado"));

        dto.IdOwner = userId;

        var created = await _propertyService.CreateAsync(dto);

        if (!created)
            return BadRequest(ApiResponse<string>.Fail("No se pudo crear la propiedad"));

        await _cacheStore.EvictByTagAsync(CacheTagProperties, default);

        return Ok(ApiResponse<string>.Ok("Propiedad creada correctamente"));
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdatePropertyDTO dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<string>.Fail("Datos inválidos"));

        var updated = await _propertyService.UpdateAsync(dto);

        if (!updated)
            return NotFound(ApiResponse<string>.Fail("No se pudo actualizar la propiedad"));

        await _cacheStore.EvictByTagAsync(CacheTagProperties, default);

        return Ok(ApiResponse<string>.Ok("Propiedad actualizada correctamente"));
    }

    [HttpPut("change-price")]
    public async Task<IActionResult> ChangePrice([FromBody] ChangePriceDTO dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<string>.Fail("Datos inválidos"));

        var updated = await _propertyService.ChangePriceAsync(dto);

        if (!updated)
            return BadRequest(ApiResponse<string>.Fail("No se pudo cambiar el precio"));

        await _cacheStore.EvictByTagAsync(CacheTagProperties, default);

        return Ok(ApiResponse<string>.Ok("Precio actualizado correctamente"));
    }
}