namespace RealState.WebAPI.Middlewares;

/// <summary>
/// Middleware encargado de gestionar un identificador único de correlación
/// (<c>X-Correlation-Id</c>) para cada solicitud HTTP.
/// </summary>
/// <remarks>
/// Este middleware:
/// <list type="bullet">
///     <item>Lee un identificador enviado por el cliente si existe.</item>
///     <item>Genera un nuevo identificador si el cliente no lo envía.</item>
///     <item>Lo agrega a la respuesta HTTP.</item>
///     <item>Lo almacena en <c>HttpContext.Items</c> para que otros componentes (como Serilog) puedan asociarlo a los logs.</item>
/// </list>
/// Facilita la trazabilidad completa de una operación desde el cliente hasta todos los
/// servicios involucrados.
/// </remarks>
public class CorrelationIdMiddleware
{
    private const string HeaderName = "X-Correlation-Id";
    private readonly RequestDelegate _next;

    public CorrelationIdMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Leer el ID si viene del cliente, sino generarlo
        if (!context.Request.Headers.TryGetValue(HeaderName, out var correlationId))
        {
            correlationId = Guid.NewGuid().ToString();
            context.Request.Headers.Append(HeaderName, correlationId);
        }

        // También se agrega a la respuesta
        context.Response.Headers.Append(HeaderName, correlationId);

        // Guardar el ID en Items, para que Serilog lo capture
        context.Items[HeaderName] = correlationId;

        await _next(context);
    }
}
