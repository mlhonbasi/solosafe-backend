using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using SoloSafe.Application.Common.Errors;
using SoloSafe.Application.Common.Results;
using SoloSafe.Application.Common.Settings;
using SoloSafe.Application.DTOs.Device;
using SoloSafe.Application.Interfaces;
using SoloSafe.Domain.Interfaces;

namespace SoloSafe.Application.Features.Devices.Commands.Provision
{
    public class GenerateProvisionTokenHandler(
        IDeviceRepository deviceRepository,
        ITokenService tokenService,
        IOptions<JwtSettings> jwtSettings) : IRequestHandler<GenerateProvisionTokenCommand, Result<DeviceProvisionResponse>>
    {
        private readonly JwtSettings _jwtSettings = jwtSettings.Value;
        public async Task<Result<DeviceProvisionResponse>> Handle (GenerateProvisionTokenCommand command, CancellationToken ct)
        {
            var device = await deviceRepository.GetByIdAsync(command.DeviceId, ct);

            if (device is null)
                return Result<DeviceProvisionResponse>.Failure(DeviceErrors.NotFound);

            if (device.OwnerId != command.OwnerId)
                return Result<DeviceProvisionResponse>.Failure(DeviceErrors.NotOwned);

            var token = tokenService.GenerateDeviceToken(device);
            var expiresAt = DateTime.UtcNow.AddDays(_jwtSettings.DeviceExpiresInDays);

            var response = new DeviceProvisionResponse(token, expiresAt);

            return Result<DeviceProvisionResponse>.Success(response);
        }
    }
}
