using SoloSafe.Domain.Entities;

namespace SoloSafe.Application.Interfaces
{
    /// <summary>
    /// JWT üretimi için soyutlama.
    /// Application token üretmesini ister ama nasıl üretileceğini bilmez.
    /// </summary>
    public interface ITokenService
    {
        string GenerateToken(User user);
        string GenerateDeviceToken(Device device);
        (string PlainToken, string TokenHash) GenerateRefreshToken();
        string HashRefreshToken(string plainToken);
    }
}
