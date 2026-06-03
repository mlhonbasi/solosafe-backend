using MediatR;
using Microsoft.Extensions.Configuration;
using SoloSafe.Application.DTOs.Device;
using SoloSafe.Application.Interfaces;
using SoloSafe.Domain.Entities;
using SoloSafe.Domain.Interfaces;

namespace SoloSafe.Application.Features.Devices.Commands.Provision
{
    public class GenerateProvisionTokenHandler(
        IDeviceRepository deviceRepository,
        ITokenService tokenService,
        IConfiguration config) : IRequestHandler<GenerateProvisionTokenCommand, DeviceProvisionResponse>
    {
        public async Task<DeviceProvisionResponse> Handle (GenerateProvisionTokenCommand req, CancellationToken ct = default)
        {
            var device = await deviceRepository.GetByIdAsync(req.DeviceId, ct)
               ?? throw new KeyNotFoundException("Cihaz bulunamadı.");

            if (device.OwnerId != req.OwnerId)
                throw new UnauthorizedAccessException("Bu cihaz size ait değil.");

            var token = tokenService.GenerateDeviceToken(device);
            var expiresAt = DateTime.UtcNow.AddDays(
                double.Parse(config["Jwt:DeviceExpiresInDays"] ?? "365"));

            return new DeviceProvisionResponse(token, expiresAt);
        }
    }
}
