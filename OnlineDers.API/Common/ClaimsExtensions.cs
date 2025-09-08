using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace OnlineDers.API.Common
{
    public static class ClaimsExtensions
    {
        public static bool TryGetUserId(this ClaimsPrincipal user, out Guid userId)
        {
            userId = Guid.Empty;
            var raw = user.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return Guid.TryParse(raw, out userId);
        }
    }
}


