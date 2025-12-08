using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;

namespace RealState.WebAPI.Controllers;

[Route("api/v1/[controller]")]
[ApiController]
public class RsaKeysController : ControllerBase
{
    [HttpGet("generate")]
    public IActionResult GenerateKeys()
    {
        using var rsa = RSA.Create(2048);

        var publicKey = rsa.ExportRSAPublicKey();
        var privateKey = rsa.ExportRSAPrivateKey();

        var publicKeyBase64 = Convert.ToBase64String(publicKey);
        var privateKeyBase64 = Convert.ToBase64String(privateKey);

        return Ok(new
        {
            message = "Copia estas claves en tu appsettings.json",
            publicKey = publicKeyBase64,
            privateKey = privateKeyBase64
        });
    }

    [HttpGet("test-header")]
    public IActionResult TestHeader()
    {
        var auth = Request.Headers["Authorization"].ToString();
        return Ok(new { header = auth });
    }
}