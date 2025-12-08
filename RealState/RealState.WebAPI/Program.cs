using Jose;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using RealState.Common.Configurations;
using RealState.Common.Entities;
using RealState.Common.Helpers;
using RealState.Common.IOptionPattern;
using RealState.Configurations.ServiceCollection;
using RealState.DataAccess.Data;
using RealState.WebAPI.Logging;
using RealState.WebAPI.Middlewares;
using Scalar.AspNetCore;
using Serilog;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .Enrich.FromLogContext()
    .Enrich.WithMachineName()
    .Enrich.WithProcessId()
    .Enrich.WithThreadId()
    .Enrich.With(new CorrelationIdEnricher(new HttpContextAccessor()))
    .WriteTo.Console()
    .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day)
    //.WriteTo.Seq("http://localhost:5341")
    .MinimumLevel.Debug()
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, ct) =>
    {
        document.Info = new OpenApiInfo
        {
            Title = "Real State WEB API",
            Version = "v1",
            Description = "Documentación oficial de la API"
        };

        return Task.CompletedTask;
    });

    options.AddDocumentTransformer((document, context, ct) =>
    {
        foreach (var path in document.Paths)
        {
            foreach (var op in path.Value.Operations!)
            {
                var requestBody = op.Value.RequestBody;
                if (requestBody == null)
                    continue;

                // Si existe "application/json" en el request
                if (requestBody.Content!.ContainsKey("application/json"))
                {
                    var jsonSchema = requestBody.Content["application/json"].Schema;

                    // Detectar si el schema tiene archivos (formato "binary")
                    var hasFile = jsonSchema!.Properties?
                        .Any(p => p.Value.Format == "binary") ?? false;

                    if (!hasFile)
                        continue;

                    // Eliminar JSON como request
                    requestBody.Content.Remove("application/json");

                    // Agregar multipart
                    requestBody.Content["multipart/form-data"] = new()
                    {
                        Schema = jsonSchema
                    };
                }
            }
        }

        return Task.CompletedTask;
    });
});

builder.Services.AddRealStateSDOptionsCore();

builder.Services.BindOptions<DbOptions>(builder.Configuration, "ConnectionStrings");
builder.Services.Configure<JwtConfiguration>(builder.Configuration.GetSection("JwtSettings"));
builder.Services.Configure<FileConfiguration>(builder.Configuration.GetSection("Files"));
builder.Services.Configure<CryptoConfiguration>(builder.Configuration.GetSection("Crypto"));

builder.Services.AddOutputCache(opciones =>
{
    opciones.AddPolicy("corto", p => p.Expire(TimeSpan.FromSeconds(60)));
    opciones.AddPolicy("mediano", p => p.Expire(TimeSpan.FromMinutes(5)));
    opciones.AddPolicy("largo", p => p.Expire(TimeSpan.FromHours(1)));
});

builder.Services.AddDbContext<AppDbContext>((sp, options) =>
{
    var connOptions = sp.GetRequiredService<IGenericOptionsService<DbOptions>>()
                        .GetSnapshotOptions();

    options.UseSqlServer(connOptions.DefaultConnection);
});

builder.Services.AddIdentity<OwnerEntity, IdentityRole>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;

    options.SignIn.RequireConfirmedEmail = false;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtConfiguration>();
    var crytoConfig = builder.Configuration.GetSection("Crypto").Get<CryptoConfiguration>();

    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var authHeader = context.Request.Headers["Authorization"].ToString();

            if (string.IsNullOrWhiteSpace(authHeader) || !authHeader.StartsWith("Bearer "))
                return Task.CompletedTask;

            var encryptedToken = authHeader.Substring("Bearer ".Length);

            try
            {
                using var rsa = RsaKeyProvider.GetPrivateKey(crytoConfig!.PrivateKey);

                var jwt = JWT.Decode(
                    encryptedToken,
                    rsa,
                    JweAlgorithm.RSA_OAEP,
                    JweEncryption.A256GCM
                );

                context.Token = jwt;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error decodificando JWE: " + ex);
                context.Fail("Token JWE inválido");
            }

            return Task.CompletedTask;
        }
    };

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = jwtSettings!.Issuer,
        ValidAudience = jwtSettings.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtSettings.Key)
        ),

        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

//Crear BD y aplicar migraciones si es necesario
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

// Llamar al seeder
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var context = services.GetRequiredService<AppDbContext>();
    var userManager = services.GetRequiredService<UserManager<OwnerEntity>>();

    await DbInitializer.SeedAsync(context, userManager);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.MapScalarApiReference("/scalar/v1", options =>
    {
        options.Title = "PruebaDS WEB API";
        options.Theme = ScalarTheme.Laserwave;
        options.Layout = ScalarLayout.Modern;
        options.WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
    });
}

app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<RequestResponseLoggingMiddleware>();
app.UseMiddleware<ExceptionMiddleware>();
app.UseMiddleware<ResponseEncryptionMiddleware>();

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.UseCors("AllowAll");

app.UseOutputCache();

app.MapControllers();

app.MapGet("/", () => Results.Redirect("/scalar/v1"))
   .ExcludeFromDescription();

app.Run();
