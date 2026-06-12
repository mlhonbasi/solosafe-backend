using SoloSafe.Application.DTOs.Auth;
using SoloSafe.Domain.Entities;

namespace SoloSafe.Application.Common.Auth
{
    public interface IAuthTokenIssuer
    {
        Task<AuthResponse> IssueAsync(User user, CancellationToken ct = default);
    }
}
