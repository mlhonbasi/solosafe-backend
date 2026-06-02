using Microsoft.Extensions.Configuration;
using SoloSafe.Application.DTOs.Device;
using SoloSafe.Application.Extensions;
using SoloSafe.Application.Interfaces;
using SoloSafe.Domain.Entities;
using SoloSafe.Domain.Interfaces;

namespace SoloSafe.Application.Services
{
    public class DeviceService(
        IDeviceRepository deviceRepository,
        ITokenService tokenService,
        IConfiguration config) : IDeviceService
    {
        public async Task<DeviceDto> RegisterDeviceAsync(
            Guid ownerId, RegisterDeviceRequest req, CancellationToken ct = default)
        {
            var existing = await deviceRepository.GetByIdentifierAsync(req.DeviceIdentifier, ct);
            if (existing is not null)
                throw new InvalidOperationException(
                    $"'{req.DeviceIdentifier}' kimliğiyle kayıtlı cihaz zaten mevcut.");

            var device = new Device
            {
                DeviceIdentifier = req.DeviceIdentifier,
                Name = req.Name,
                OwnerId = ownerId
            };

            await deviceRepository.CreateAsync(device, ct);
            return device.ToDto();
        }

        public async Task<IReadOnlyList<DeviceDto>> GetMyDevicesAsync(
            Guid ownerId, CancellationToken ct = default)
        {
            var devices = await deviceRepository.GetByOwnerAsync(ownerId, ct);
            return devices.Select(d => d.ToDto()).ToList();
        }

        public async Task<DeviceDto> UpdateHeartbeatAsync(
            Guid deviceId, Guid callerId, DeviceHeartbeatRequest req, CancellationToken ct = default)
        {
            var device = await deviceRepository.GetByIdAsync(deviceId, ct)
                ?? throw new KeyNotFoundException("Cihaz bulunamadı.");

            if (device.OwnerId != callerId)
                throw new UnauthorizedAccessException("Bu cihazı güncelleme yetkiniz yok.");

            device.BatteryLevel = Math.Clamp(req.BatteryLevel, 0, 100);
            device.IsPhoneConnected = req.IsPhoneConnected;
            device.IsAlarmActive = req.IsAlarmActive;
            device.LastSeenAt = DateTime.UtcNow;

            await deviceRepository.UpdateAsync(device, ct);
            return device.ToDto();
        }

        public async Task<DeviceProvisionResponse> GenerateProvisionTokenAsync(
            Guid deviceId, Guid ownerId, CancellationToken ct = default)
        {
            var device = await deviceRepository.GetByIdAsync(deviceId, ct)
                ?? throw new KeyNotFoundException("Cihaz bulunamadı.");

            if (device.OwnerId != ownerId)
                throw new UnauthorizedAccessException("Bu cihaz size ait değil.");

            var token = tokenService.GenerateDeviceToken(device);
            var expiresAt = DateTime.UtcNow.AddDays(
                double.Parse(config["Jwt:DeviceExpiresInDays"] ?? "365"));

            return new DeviceProvisionResponse(token, expiresAt);
        }
    }
}
