using Microsoft.Extensions.Options;
using RealState.Common.Configurations;
using RealState.Common.Helpers;
using System.Text;

namespace RealState.WebAPI.Middlewares;

/// <summary>
/// Middleware encargado de cifrar automáticamente las respuestas JSON
/// antes de ser enviadas al cliente en entornos que no sean de desarrollo.
/// </summary>
/// <remarks>
/// Este middleware:
/// <list type="bullet">
///     <item>Cifra todas las respuestas JSON utilizando AES-GCM.</item>
///     <item>Solo actúa en endpoints bajo <c>/api</c>.</item>
///     <item>Se deshabilita automáticamente en entorno de desarrollo.</item>
///     <item>Protege información sensible en tránsito y en herramientas como Postman o exploradores.</item>
/// </list>
/// </remarks>
public class ResponseEncryptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly CryptoConfiguration _crypto;
    private readonly IWebHostEnvironment _env;

    public ResponseEncryptionMiddleware(
        RequestDelegate next,
        IOptions<CryptoConfiguration> cryptoConfig,
        IWebHostEnvironment env)
    {
        _next = next;
        _crypto = cryptoConfig.Value;
        _env = env;
    }

    public async Task Invoke(HttpContext context)
    {
        if (_env.IsDevelopment())
        {
            await _next(context);
            return;
        }

        // Opcional: solo cifrar endpoints de API
        if (!context.Request.Path.StartsWithSegments("/api", StringComparison.OrdinalIgnoreCase))
        {
            await _next(context);
            return;
        }

        var originalBody = context.Response.Body;
        await using var memStream = new MemoryStream();
        context.Response.Body = memStream;

        await _next(context);

        memStream.Seek(0, SeekOrigin.Begin);
        var rawResponse = await new StreamReader(memStream).ReadToEndAsync();

        // Restaurar el body original
        context.Response.Body = originalBody;

        // Si no hay contenido, no hacemos nada
        if (string.IsNullOrWhiteSpace(rawResponse))
        {
            return;
        }

        // Solo cifrar si es JSON
        var contentType = context.Response.ContentType ?? "";
        if (!contentType.Contains("application/json", StringComparison.OrdinalIgnoreCase))
        {
            context.Response.ContentType = contentType;
            await context.Response.WriteAsync(rawResponse);
            return;
        }

        // Ciframos el JSON tal cual lo generó el controller
        var encryptedJson = AesHelper.EncryptRaw(rawResponse, _crypto.AesKey);

        context.Response.ContentType = "application/json";
        await context.Response.WriteAsync(encryptedJson, Encoding.UTF8);
    }
}