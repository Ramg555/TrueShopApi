using Microsoft.EntityFrameworkCore;
using TrueShop.Api.Common;
using TrueShop.Api.Common.Auth;
using TrueShop.Api.Database;
using TrueShop.Api.Domain.Entities;

namespace TrueShop.Api.Features.Auth;

public sealed class Register : IEndpoint
{
    public record Request(string Email, string Password, string FullName);
    public record Response(string Token, int UserId, string Email, string FullName, string Role);

    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/auth/register", Handle)
           .WithTags("Auth")
           .WithSummary("Registra un nuevo cliente y devuelve un token JWT.")
           .AllowAnonymous();

    private static async Task<IResult> Handle(Request request, TrueShopDbContext db, TokenService tokens)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || !request.Email.Contains('@'))
            return Results.Problem(title: "Email inválido", detail: "Proporciona un correo válido.", statusCode: 400);

        if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 6)
            return Results.Problem(title: "Contraseña inválida", detail: "La contraseña debe tener al menos 6 caracteres.", statusCode: 400);

        if (string.IsNullOrWhiteSpace(request.FullName))
            return Results.Problem(title: "Nombre requerido", detail: "El nombre completo es obligatorio.", statusCode: 400);

        var email = request.Email.Trim().ToLowerInvariant();
        if (await db.Users.AnyAsync(u => u.Email == email))
            return Results.Problem(title: "Email en uso", detail: $"Ya existe una cuenta con el correo {email}.", statusCode: 409);

        var user = new User
        {
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            FullName = request.FullName.Trim(),
            Role = "Customer",
            CreatedAt = DateTime.UtcNow
        };

        db.Users.Add(user);
        await db.SaveChangesAsync();

        var token = tokens.CreateToken(user);
        return Results.Ok(new Response(token, user.Id, user.Email, user.FullName, user.Role));
    }
}
