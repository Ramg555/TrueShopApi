using System.Security.Claims;

namespace TrueShop.Api.Common;

public static class CurrentUserExtensions
{
    /// <summary>Lee el Id del usuario autenticado desde el claim del JWT. Devuelve 0 si no hay.</summary>
    public static int GetUserId(this ClaimsPrincipal user)
    {
        var id = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(id, out var userId) ? userId : 0;
    }
}
