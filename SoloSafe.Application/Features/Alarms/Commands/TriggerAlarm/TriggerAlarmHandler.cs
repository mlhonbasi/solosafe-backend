using MediatR;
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
        IAlarmNotifier alarmNotifier) : IRequestHandler<TriggerAlarmCommand, AlarmDto>
    {
        public async Task<AlarmDto> Handle(TriggerAlarmCommand req, CancellationToken ct = default)
        {
            var device = await deviceRepository.GetByIdentifierAsync(req.DeviceIdentifier, ct)
                ?? throw new KeyNotFoundException(
                    $"'{req.DeviceIdentifier}' kimliğiyle kayıtlı cihaz bulunamadı.");

            // Owner check: cihaz bu user'a ait mi?
            if (device.OwnerId != req.OwnerId)
                throw new UnauthorizedAccessException(
                    "Bu cihaz için alarm tetikleme yetkiniz yok.");

            // Device token check: device token sadece kendi cihazi icin alarm gonderebilir
            if (req.AuthorizedDeviceId.HasValue && device.Id != req.AuthorizedDeviceId.Value)
                throw new UnauthorizedAccessException(
                    "Cihaz token'i başka cihaz için alarm tetikleyemez.");

            var alarm = new Alarm
            {
                DeviceId = device.Id,
                ShakeIntensity = req.ShakeIntensity,
                Status = AlarmStatus.Active
            };

            await alarmRepository.CreateAsync(alarm, ct);

            device.IsAlarmActive = true;
            device.LastSeenAt = DateTime.UtcNow;
            await deviceRepository.UpdateAsync(device, ct);

            await alarmNotifier.NotifyAlarmTriggeredAsync(req.OwnerId.ToString(), alarm.ToDto(device.Name), ct);

            return alarm.ToDto(device.Name);
        }
    }
}
