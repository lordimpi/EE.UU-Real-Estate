using RealState.WebAPI.Models;
using System.Net;

namespace RealState.WebAPI.Middlewares;

/// <summary>
/// Middleware global encargado de capturar cualquier excepción no manejada
/// que ocurra dentro del pipeline HTTP y generar una respuesta uniforme para el cliente.
/// </summary>
/// <remarks>
/// Este middleware:
/// <list type="bullet">
///     <item>Evita que excepciones no controladas derriben la aplicación.</item>
///     <item>Registra el error en el sistema de logs.</item>
///     <item>Retorna un <see cref="ApiResponse{T}"/> consistente para el cliente.</item>
///     <item>Incluye información detallada del error solo en entorno de desarrollo.</item>
/// </list>
/// </remarks>
public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger, IHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        _logger.LogError(ex, "Unhandled exception caught by global middleware.");

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

        string clientMessage =
            "Ha ocurrido un error inesperado procesando la solicitud. Por favor inténtalo nuevamente.";

        string? detail = _env.IsDevelopment() ? ex.Message : null;

        var response = new ApiResponse<string>
        {
            Success = false,
            Message = clientMessage,
            Data = detail
        };

        var json = System.Text.Json.JsonSerializer.Serialize(response);

        await context.Response.WriteAsync(json);
    }
}