using Microsoft.EntityFrameworkCore;
using TrueShop.Api.Common;
using TrueShop.Api.Common.Auth;
using TrueShop.Api.Database;

namespace TrueShop.Api.Features.Auth;

public sealed class Login : IEndpoint
{
    public record Request(string Email, string Password);
    public record Response(string Token, int UserId, string Email, string FullName, string Role);

    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/auth/login", Handle)
           .WithTags("Auth")
           .WithSummary("Inicia sesión y devuelve un token JWT.")
           .AllowAnonymous();

    private static async Task<IResult> Handle(Request request, TrueShopDbContext db, TokenService tokens)
    {
        var email = request.Email?.Trim().ToLowerInvariant() ?? string.Empty;
        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == email);

        if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            return Results.Problem(title: "Credenciales inválidas", detail: "Email o contraseña incorrectos.", statusCode: 401);

        var token = tokens.CreateToken(user);
        return Results.Ok(new Response(token, user.Id, user.Email, user.FullName, user.Role));
    }
}
