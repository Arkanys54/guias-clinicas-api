using GuiasClinicasAPI.Context;
using GuiasClinicasAPI.Options;
using GuiasClinicasAPI.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using System.Threading.RateLimiting;

// Npgsql: mapear DateTime a 'timestamp without time zone' y aceptar DateTime
// con Kind=Local/Unspecified (el codigo mezcla DateTime.Now y DateTime.UtcNow).
// Debe establecerse antes de la primera operacion con Npgsql.
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<IAlgoritmoJsonService, AlgoritmoJsonService>();
builder.Services.AddScoped<IValidadorDefinicionAlgoritmoService, ValidadorDefinicionAlgoritmoService>();


// ? Configurar URL para que escuche desde cualquier IP.
// Render (y otros hosts) inyectan el puerto en la variable PORT; en local usa 7032.
var port = Environment.GetEnvironmentVariable("PORT") ?? "7032";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

// ? Connection String
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// ? DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// ? Push notifications
builder.Services.Configure<PushNotificationsOptions>(
    builder.Configuration.GetSection("PushNotifications"));
builder.Services.AddHttpClient();
builder.Services.AddHostedService<PushReceiptCheckerService>();

// ? Servicios
builder.Services.AddScoped<IBuscadorService, BuscadorService>();

// ? Autenticaci�n JWT
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("JWT Key no configurada en appsettings.");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        ClockSkew = TimeSpan.Zero   // Sin margen de tolerancia en la expiraci�n
    };
});

builder.Services.AddAuthorization();

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("AuthLoginLimiter", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(1),
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 0,
                AutoReplenishment = true
            }));
});

// ? Controllers
builder.Services.AddControllers();

// ? Swagger con soporte para JWT
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "GuiasClinicas API", Version = "v1" });

    // Bot�n "Authorize" en Swagger para pegar el token JWT
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Ingresa el token JWT. Ejemplo: Bearer eyJhbGci..."
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id   = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// ? CORS (igual que antes, abierto para Expo)
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirApp", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Aplica las migraciones pendientes al arrancar (crea/actualiza el esquema en la BD).
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

// ? Activar CORS
app.UseCors("PermitirApp");

// Swagger disponible también en producción (útil para revisar la API desplegada).
app.UseSwagger();
app.UseSwaggerUI();

//app.UseHttpsRedirection();

app.UseRateLimiter();
app.UseAuthentication();  // ? Debe ir ANTES de UseAuthorization
app.UseAuthorization();

app.MapControllers();

app.Run();