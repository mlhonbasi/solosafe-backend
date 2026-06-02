using SoloSafe.Application.DTOs.Device;

namespace SoloSafe.Application.Interfaces
{
    public interface IDeviceService
    {
        Task<DeviceDto> RegisterDeviceAsync(Guid ownerId, RegisterDeviceRequest req, CancellationToken ct = default);
        Task<IReadOnlyList<DeviceDto>> GetMyDevicesAsync(Guid ownerId, CancellationToken ct = default);
        Task<DeviceDto> UpdateHeartbeatAsync(Guid deviceId, Guid callerId, DeviceHeartbeatRequest req, CancellationToken ct = default);
        Task<DeviceProvisionResponse> GenerateProvisionTokenAsync(Guid deviceId, Guid ownerId, CancellationToken ct = default);
    }
}
