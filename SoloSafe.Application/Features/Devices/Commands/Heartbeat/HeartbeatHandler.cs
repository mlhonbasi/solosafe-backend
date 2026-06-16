using MediatR;
using SoloSafe.Application.Common.Errors;
using SoloSafe.Application.Common.Results;
using SoloSafe.Application.DTOs.Device;
using SoloSafe.Application.Extensions;
using SoloSafe.Application.Interfaces;
using SoloSafe.Domain.Interfaces;

namespace SoloSafe.Application.Features.Devices.Commands.Heartbeat
{
    public class HeartbeatHandler(IDeviceRepository deviceRepository, IAlarmNotifier alarmNotifier) : IRequestHandler<HeartbeatCommand, Result<DeviceDto>>
    {
        public async Task<Result<DeviceDto>> Handle(HeartbeatCommand command, CancellationToken ct)
        {
            var device = await deviceRepository.GetByIdAsync(command.Id, ct);

            if (device is null)
                return Result<DeviceDto>.Failure(DeviceErrors.NotFound);

            if (device.OwnerId != command.OwnerId)
                return Result<DeviceDto>.Failure(DeviceErrors.NotOwned);

            device.BatteryLevel = command.BatteryLevel;
            device.IsPhoneConnected = command.IsPhoneConnected;
            device.IsAlarmActive = command.IsAlarmActive;
            device.LastSeenAt = DateTime.UtcNow;

            await deviceRepository.UpdateAsync(device, ct);
            await alarmNotifier.NotifyDeviceStatusAsync(nameof(command.OwnerId), device.ToDto(), ct);
            
            var response = device.ToDto();

            return Result<DeviceDto>.Success(response);
        }
    }
}
