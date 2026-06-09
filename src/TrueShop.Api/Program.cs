using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using TrueShop.Api.Common;
using TrueShop.Api.Common.Auth;
using TrueShop.Api.Database;

var builder = WebApplication.CreateBuilder(args);

// ── Base de datos (MySQL vía Pomelo) ──
// Ajusta la cadena en appsettings.json (ConnectionStrings:Default) y, si tu servidor MySQL
// es otra versión, cambia el MySqlServerVersion de abajo. Se usa una versión fija (en vez de
// ServerVersion.AutoDetect) para no requerir conexión al servidor al iniciar la app.
var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? "server=localhost;port=3306;database=trueshop;user=root;password=;";
var serverVersion = new MySqlServerVersion(new Version(8, 0, 36));
builder.Services.AddDbContext<TrueShopDbContext>(options => options.UseMySql(connectionString, serverVersion));

// ── Autenticación JWT ──
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));
var jwt = builder.Configuration.GetSection("Jwt").Get<JwtOptions>() ?? new JwtOptions();
builder.Services.AddSingleton<TokenService>();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwt.Issuer,
            ValidAudience = jwt.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key))
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
});

// ── CORS (abierto para el front-end en desarrollo) ──
builder.Services.AddCors(options =>
{
    options.AddPolicy("frontend", policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

// ── OpenAPI / Swagger ──
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    // Los slices definen records anidados con nombres repetidos (Request/Response).
    // Por defecto Swashbuckle usa solo el nombre corto y colisionan; anteponemos la
    // clase contenedora para producir ids únicos (p. ej. LoginRequest, RegisterRequest).
    options.CustomSchemaIds(type =>
        type.IsNested ? $"{type.DeclaringType!.Name}{type.Name}" : type.Name);

    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "TrueShop API",
        Version = "v1",
        Description = "API de tienda en línea de camisas para hombre (Vertical Slice Architecture)."
    });

    var jwtScheme = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Pega aquí tu token JWT (sin la palabra 'Bearer').",
        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
    };
    options.AddSecurityDefinition("Bearer", jwtScheme);
    options.AddSecurityRequirement(new OpenApiSecurityRequirement { { jwtScheme, Array.Empty<string>() } });
});

// ── Slices verticales (auto-registro por reflexión) ──
builder.Services.AddEndpoints();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(options => options.SwaggerEndpoint("/swagger/v1/swagger.json", "TrueShop API v1"));

app.UseCors("frontend");
app.UseAuthentication();
app.UseAuthorization();

var api = app.MapGroup("/api");
app.MapEndpoints(api);

app.MapGet("/", () => Results.Redirect("/swagger"))
   .ExcludeFromDescription();

app.Run();
