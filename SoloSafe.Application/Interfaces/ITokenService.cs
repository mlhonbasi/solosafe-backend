namespace SoloSafe.Application.Interfaces
{
    /// <summary>
    /// JWT üretimi için soyutlama.
    /// Application token üretmesini ister ama nasıl üretileceğini bilmez.
    /// </summary>
    public interface ITokenService
    {
        string GenerateToken(Domain.Entities.User user);
    }
}
