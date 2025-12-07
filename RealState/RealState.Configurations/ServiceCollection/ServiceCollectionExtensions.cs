using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using RealState.Bussiness.Services.Auth;
using RealState.Bussiness.Services.Contracts;
using RealState.Bussiness.Services.Implementations;
using RealState.Common.IOptionPattern;
using RealState.Common.Mappers;
using RealState.Common.Utilities.Files.Azure;
using RealState.Common.Utilities.Files.Local;
using RealState.DataAccess.Repositories.Contracts;
using RealState.DataAccess.Repositories.Implementations;
using RealState.DataAccess.UnitOfWork;
using RealState.DataAccess.Utilities.ADO;

namespace RealState.Configurations.ServiceCollection;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registra el servicio genérico de opciones para cualquier T.
    /// </summary>
    public static IServiceCollection AddRealStateSDOptionsCore(this IServiceCollection services)
    {
        // Habilita soporte para IOptions
        services.AddOptions();

        // Registra mapeos de Mapster
        MapsterConfig.RegisterMappings();

        //services.AddHttpClient<IHttpService, HttpService>();

        services.AddScoped<IPropertyImageRepository, PropertyImageRepository>();
        services.AddScoped<IPropertyRepository, PropertyRepository>();
        services.AddScoped<IPropertyTraceRepository, PropertyTraceRepository>();

        services.AddScoped<IPropertyImageService, PropertyImageService>();
        services.AddScoped<IPropertyService, PropertyService>();
        services.AddScoped<IPropertyTraceService, PropertyTraceService>();
        services.AddScoped<IAlmacenadorArchivosLocal, AlmacenadorArchivosLocal>();
        services.AddScoped<IAlmacenadorArchivosAzure, AlmacenadorArchivosAzure>();

        services.AddScoped(typeof(IGenericOptionsService<>), typeof(GenericOptionsService<>));
        services.AddScoped<ITokenService, TokenService>();

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ISqlConnectionFactory, SqlConnectionFactory>();
        services.AddScoped<ISqlExecutor, SqlExecutor>();

        return services;
    }

    /// <summary>
    /// Vincula una clase de configuración TOptions a una sección del IConfiguration.
    /// Incluye validaciones opcionales con DataAnnotations y chequeo en inicio.
    /// </summary>
    public static OptionsBuilder<TOptions> BindOptions<TOptions>(
        this IServiceCollection services,
        IConfiguration configuration,
        string sectionName,
        bool validateDataAnnotations = true,
        bool validateOnStart = true)
        where TOptions : class, new()
    {
        var builder = services
            .AddOptions<TOptions>()
            .Bind(configuration.GetSection(sectionName));

        if (validateDataAnnotations)
            builder.ValidateDataAnnotations();

        if (validateOnStart)
            builder.ValidateOnStart();

        return builder;
    }
}
