using MediatR;
using SoloSafe.Application.Common.Errors;
using SoloSafe.Application.Common.Results;
using SoloSafe.Application.DTOs.Alarms;
using SoloSafe.Application.Extensions;
using SoloSafe.Application.Interfaces;
using SoloSafe.Domain.Entities;
using SoloSafe.Domain.Enums;
using SoloSafe.Domain.Interfaces;

namespace SoloSafe.Application.Features.Alarms.Commands.TriggerAlarm
{
    public class TriggerAlarmHandler(
        IDeviceRepository deviceRepository,
        IAlarmRepository alarmRepository,
        IAlarmNotifier alarmNotifier) : IRequestHandler<TriggerAlarmCommand, Result<AlarmDto>>
    {
        public async Task<Result<AlarmDto>> Handle(TriggerAlarmCommand command, CancellationToken ct)
        {
            var device = await deviceRepository.GetByIdentifierAsync(command.DeviceIdentifier, ct);

            if (device is null)
                return Result<AlarmDto>.Failure(DeviceErrors.NotFoundByIdentifier(command.DeviceIdentifier));

            // Owner check: cihaz bu user'a ait mi?
            if (device.OwnerId != command.OwnerId)
                return Result<AlarmDto>.Failure(DeviceErrors.NotOwned);

            // Device token check: device token sadece kendi cihazi icin alarm gonderebilir
            if (command.AuthorizedDeviceId.HasValue && device.Id != command.AuthorizedDeviceId.Value)
                return Result<AlarmDto>.Failure(AlarmErrors.DeviceMismatch);

            var alarm = new Alarm
            {
                DeviceId = device.Id,
                ShakeIntensity = command.ShakeIntensity,
                Status = AlarmStatus.Active
            };

            await alarmRepository.CreateAsync(alarm, ct);

            device.IsAlarmActive = true;
            device.LastSeenAt = DateTime.UtcNow;
            await deviceRepository.UpdateAsync(device, ct);

            await alarmNotifier.NotifyAlarmTriggeredAsync(command.OwnerId.ToString(), alarm.ToDto(device.Name), ct);

            var response = alarm.ToDto(device.Name);

            return Result<AlarmDto>.Success(response);
        }
    }
}
