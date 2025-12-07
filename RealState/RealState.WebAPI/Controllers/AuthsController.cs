using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealState.Bussiness.Services.Auth;
using RealState.Common.Configurations;
using RealState.Common.DTOs.Auths;
using RealState.Common.DTOs.Owners;
using RealState.Common.Entities;
using RealState.Common.IOptionPattern;
using RealState.Common.Utilities.Files.Azure;
using RealState.Common.Utilities.Files.Local;
using RealState.DataAccess.Data;
using RealState.WebAPI.Models;

namespace RealState.WebAPI.Controllers;

[Route("api/v1/[controller]")]
[ApiController]
public class AuthsController : ControllerBase
{
    private readonly UserManager<OwnerEntity> _userManager;
    private readonly ITokenService _tokenService;
    private readonly AppDbContext _context;
    private readonly ILogger<AuthsController> _logger;
    private readonly IAlmacenadorArchivosLocal _almacenadorArchivosLocal;
    private readonly IAlmacenadorArchivosAzure _almacenadorArchivosAzure;
    private readonly string _contenedor = "owners";
    private readonly bool _isBlob;

    public AuthsController(
        UserManager<OwnerEntity> userManager,
        ITokenService tokenService,
        AppDbContext context,
        ILogger<AuthsController> logger,
        IAlmacenadorArchivosLocal almacenadorArchivosLocal,
        IAlmacenadorArchivosAzure almacenadorArchivosAzure,
        IGenericOptionsService<FileConfiguration> dbOptionsService)
    {
        _userManager = userManager;
        _tokenService = tokenService;
        _context = context;
        _logger = logger;
        _almacenadorArchivosLocal = almacenadorArchivosLocal;
        _almacenadorArchivosAzure = almacenadorArchivosAzure;
        _isBlob = Convert.ToBoolean(dbOptionsService.GetSnapshotOptions().Blob);
    }

    [HttpPost("register")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Register(RegisterDTO dto)
    {
        _logger.LogInformation("Intentando registrar usuario {Email}", dto.Email);

        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<string>.Fail("Datos inválidos"));

        string? photoUrl = null;

        if (dto.Photo is not null)
        {
            photoUrl = _isBlob
                ? await _almacenadorArchivosAzure.Almacenar(_contenedor, dto.Photo)
                : await _almacenadorArchivosLocal.Almacenar(_contenedor, dto.Photo);
        }

        var user = new OwnerEntity
        {
            UserName = dto.Email,
            Email = dto.Email,
            Name = dto.Name,
            LastName = dto.LastName,
            Address = dto.Address,
            Birthday = dto.Birthday,
            Photo = photoUrl,
            Status = "A",
            CreatedAt = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(user, dto.Password);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return BadRequest(ApiResponse<string>.Fail(errors));
        }

        return Ok(ApiResponse<string>.Ok("Usuario registrado correctamente"));
    }

    [Authorize]
    [HttpPut("update")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UpdateOwner([FromForm] UpdateDTO dto)
    {
        var userId = _userManager.GetUserId(User);

        if (string.IsNullOrEmpty(userId))
            return Unauthorized(ApiResponse<string>.Fail("Usuario no autenticado"));

        var user = await _userManager.FindByIdAsync(userId);

        if (user == null)
            return NotFound(ApiResponse<string>.Fail("Usuario no encontrado"));

        if (dto.Photo is not null)
        {
            user.Photo = _isBlob
                ? await _almacenadorArchivosAzure.Almacenar(_contenedor, dto.Photo)
                : await _almacenadorArchivosLocal.Almacenar(_contenedor, dto.Photo);
        }

        user.Name = dto.Name;
        user.LastName = dto.LastName;
        user.Address = dto.Address;
        user.Birthday = dto.Birthday;
        user.ModifiedAt = DateTime.UtcNow;
        user.ModifiedBy = user.Email;

        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return BadRequest(ApiResponse<string>.Fail(errors));
        }

        return Ok(ApiResponse<string>.Ok("Perfil actualizado correctamente"));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDTO dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<string>.Fail("Datos inválidos"));

        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null)
            return Unauthorized(ApiResponse<string>.Fail("Credenciales inválidas"));

        bool passwordValid = await _userManager.CheckPasswordAsync(user, dto.Password);
        if (!passwordValid)
            return Unauthorized(ApiResponse<string>.Fail("Credenciales inválidas"));

        var (accessToken, refreshToken) = await _tokenService.GenerateTokens(user);

        _context.RefreshTokens.Add(refreshToken);
        await _context.SaveChangesAsync();

        return Ok(ApiResponse<LoginResponseDTO>.Ok(
            new LoginResponseDTO
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken.Token
            },
            "Login exitoso"
        ));
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> RefreshToken(RefreshRequestDTO dto)
    {
        var storedToken = await _context.RefreshTokens
            .FirstOrDefaultAsync(x => x.Token == dto.RefreshToken);

        if (storedToken == null)
            return Unauthorized(ApiResponse<string>.Fail("Refresh token inválido"));

        if (storedToken.IsRevoked)
            return Unauthorized(ApiResponse<string>.Fail("Refresh token revocado"));

        if (storedToken.ExpiresAt < DateTime.UtcNow)
            return Unauthorized(ApiResponse<string>.Fail("Refresh token expirado"));

        var user = await _userManager.FindByIdAsync(storedToken.UserId);

        if (user == null)
            return Unauthorized(ApiResponse<string>.Fail("Usuario no encontrado"));

        storedToken.IsRevoked = true;

        var (newAccess, newRefresh) = await _tokenService.GenerateTokens(user);

        await _context.RefreshTokens.AddAsync(newRefresh);
        await _context.SaveChangesAsync();

        return Ok(ApiResponse<TokenRefreshResponseDTO>.Ok(
            new TokenRefreshResponseDTO
            {
                AccessToken = newAccess,
                RefreshToken = newRefresh.Token
            },
            "Token renovado correctamente"
        ));
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout(RefreshRequestDTO dto)
    {
        var storedToken = await _context.RefreshTokens
            .FirstOrDefaultAsync(x => x.Token == dto.RefreshToken);

        if (storedToken == null)
            return NotFound(ApiResponse<string>.Fail("Refresh token no encontrado"));

        storedToken.IsRevoked = true;
        await _context.SaveChangesAsync();

        return Ok(ApiResponse<string>.Ok("Sesión cerrada correctamente"));
    }
}