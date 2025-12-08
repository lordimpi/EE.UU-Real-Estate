using Serilog.Core;
using Serilog.Events;

namespace RealState.WebAPI.Logging;

/// <summary>
/// Enriquecedor de eventos de log para adjuntar el identificador de correlación
/// (<c>X-Correlation-Id</c>) a cada evento generado por Serilog.
/// </summary>
/// <remarks>
/// Este componente permite que todos los logs —incluidos los generados por otras capas que
/// contengan el mismo identificador único, lo cual facilita la trazabilidad de una
/// solicitud de principio a fin.
/// Requiere que el middleware <c>CorrelationIdMiddleware</c> haya establecido previamente
/// el valor en <c>HttpContext.Items</c>.
/// </remarks>
public class CorrelationIdEnricher : ILogEventEnricher
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CorrelationIdEnricher(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    /// <summary>
    /// Agrega la propiedad <c>CorrelationId</c> al evento de log si aún no existe.
    /// </summary>
    /// <param name="logEvent">Evento de log en construcción.</param>
    /// <param name="propertyFactory">
    /// Fábrica de propiedades utilizada para crear entradas de log tipadas.
    /// </param>
    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        var correlationId = _httpContextAccessor.HttpContext?.Items["X-Correlation-Id"]?.ToString()
                         ?? "N/A";

        logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("CorrelationId", correlationId));
    }
}