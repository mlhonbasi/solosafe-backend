using Microsoft.AspNetCore.SignalR;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace SoloSafe.API.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        public const string TypeClaim = "type";
        public const string OwnerIdClaim = "ownerId";

        public const string UserTokenType = "user";
        public const string DeviceTokenType = "device";

        /// <summary>Token sahibinin GUID'i (user token -> user.Id, device token -> device.Id)</summary>
        public static Guid GetSubjectId(this ClaimsPrincipal user)
        {
            var sub = user.FindFirstValue(ClaimTypes.NameIdentifier)
                      ?? user.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if (string.IsNullOrEmpty(sub))
                throw new UnauthorizedAccessException("Subject claim missing");
            return Guid.Parse(sub);
        }

        /// <summary>Token tipi. Eski (type claim'siz) token'lar 'user' kabul edilir.</summary>
        public static string GetTokenType(this ClaimsPrincipal user)
            => user.FindFirstValue(TypeClaim) ?? UserTokenType;

        public static bool IsUserToken(this ClaimsPrincipal user)
            => user.GetTokenType() == UserTokenType;

        public static bool IsDeviceToken(this ClaimsPrincipal user)
            => user.GetTokenType() == DeviceTokenType;

        /// <summary>Cihaz sahibinin GUID'i.
        /// User token için: subject (user kendisi sahip)
        /// Device token için: ownerId claim'i (cihazın owner'ı)</summary>
        public static Guid GetOwnerId(this ClaimsPrincipal user)
        {
            if (user.IsDeviceToken())
            {
                var ownerId = user.FindFirstValue(OwnerIdClaim);
                if (string.IsNullOrEmpty(ownerId))
                    throw new UnauthorizedAccessException("ownerId claim missing in device token");
                return Guid.Parse(ownerId);
            }
            return user.GetSubjectId();
        }

        public static string GetRole(this ClaimsPrincipal user)
        {
            var role = user.FindFirstValue(ClaimTypes.Role);

            if (string.IsNullOrEmpty(role))
                throw new UnauthorizedAccessException("Role claim missing");

            return role;
        }
    }
}
