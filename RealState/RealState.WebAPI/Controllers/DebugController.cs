using Microsoft.AspNetCore.Mvc;
using RealState.Common.Configurations;
using RealState.Common.Helpers;
using RealState.Common.IOptionPattern;

namespace RealState.WebAPI.Controllers;

[Route("debug")]
[ApiController]
public class DebugController : ControllerBase
{
    private readonly CryptoConfiguration _crypto;
    private readonly IWebHostEnvironment _env;

    public DebugController(IGenericOptionsService<CryptoConfiguration> cryptoConfig, IWebHostEnvironment env)
    {
        _crypto = cryptoConfig.GetSnapshotOptions();
        _env = env;
    }

    /// <summary>
    /// Desencripta un JSON cifrado con AES-GCM (solo en Development).
    /// </summary>
    [HttpPost("decrypt")]
    public IActionResult Decrypt([FromBody] AesEncryptedPayload payload)
    {
        if (!_env.IsDevelopment())
            return Unauthorized("Este endpoint solo está disponible en Development.");

        try
        {
            string decrypted = AesHelper.DecryptToString(
                System.Text.Json.JsonSerializer.Serialize(payload),
                _crypto.AesKey
            );

            return Ok(new { decrypted });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}