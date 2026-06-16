using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SoloSafe.Application.Common.Settings;
using SoloSafe.Application.Interfaces;
using SoloSafe.Domain.Entities;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace SoloSafe.Infrastructure.Services
{
    public class JwtTokenService(IOptions<JwtSettings> jwtSettings) : ITokenService
    {
        private readonly JwtSettings _jwtSettings = jwtSettings.Value;
        public string GenerateToken(User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expiry = DateTime.UtcNow.AddHours(_jwtSettings.AccessTokenExpiresInHours);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim("role", user.Role.ToString()),
                new Claim("type", "user"),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: expiry,
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        public string GenerateDeviceToken(Device device)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expiry = DateTime.UtcNow.AddDays(_jwtSettings.DeviceExpiresInDays);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, device.Id.ToString()),
                new Claim("type", "device"),
                new Claim("ownerId", device.OwnerId.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: expiry,
                signingCredentials: creds
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public (string PlainToken, string TokenHash) GenerateRefreshToken()
        {
            var bytes = RandomNumberGenerator.GetBytes(32); // 256 bit
            var plain = Convert.ToBase64String(bytes);
            var hash = HashRefreshToken(plain);
            return (plain, hash);
        }

        public string HashRefreshToken(string plainToken)
        {
            return Convert.ToHexString(
                    SHA256.HashData(Encoding.UTF8.GetBytes(plainToken)))
                    .ToLowerInvariant();
        }
    }
}