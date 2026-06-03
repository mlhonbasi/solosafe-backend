using MediatR;
using SoloSafe.Application.DTOs.Device;
using SoloSafe.Application.Extensions;
using SoloSafe.Application.Interfaces;
using SoloSafe.Domain.Interfaces;

namespace SoloSafe.Application.Features.Devices.Commands.Heartbeat
{
    public class HeartbeatHandler(IDeviceRepository deviceRepository, IAlarmNotifier alarmNotifier) : IRequestHandler<HeartbeatCommand, DeviceDto>
    {
        public async Task<DeviceDto> Handle(HeartbeatCommand req, CancellationToken ct = default)
        {
            var device = await deviceRepository.GetByIdAsync(req.Id, ct)
                ?? throw new KeyNotFoundException("Cihaz bulunamadı.");

            if (device.OwnerId != req.OwnerId)
                throw new UnauthorizedAccessException("Bu cihazı güncelleme yetkiniz yok.");

            device.BatteryLevel = Math.Clamp(req.BatteryLevel, 0, 100);
            device.IsPhoneConnected = req.IsPhoneConnected;
            device.IsAlarmActive = req.IsAlarmActive;
            device.LastSeenAt = DateTime.UtcNow;

            await deviceRepository.UpdateAsync(device, ct);
            await alarmNotifier.NotifyDeviceStatusAsync(req.OwnerId.ToString(), device.ToDto(), ct);
            return device.ToDto();
        }
    }
}
