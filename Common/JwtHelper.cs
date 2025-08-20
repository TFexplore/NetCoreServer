using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;

namespace Server.Common
{
    public static class JwtHelper
    {
        public static long? GetUserIdFromToken(string token)
        {
            if (string.IsNullOrEmpty(token)) return null;
            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);
            var userIdClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier || c.Type == "UserId");
            if (userIdClaim != null && long.TryParse(userIdClaim.Value, out var userId))
                return userId;
            return null;
        }
    }
}
