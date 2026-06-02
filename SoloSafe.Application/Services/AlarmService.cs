using SoloSafe.Application.DTOs.Alarms;
using SoloSafe.Application.DTOs.Common;
using SoloSafe.Application.Extensions;
using SoloSafe.Application.Interfaces;
using SoloSafe.Domain.Entities;
using SoloSafe.Domain.Enums;
using SoloSafe.Domain.Interfaces;

namespace SoloSafe.Application.Services
{
    public class AlarmService(
        IAlarmRepository alarmRepository,
        IDeviceRepository deviceRepository) : IAlarmService
    {
        public async Task<AlarmDto> TriggerAlarmAsync(
            TriggerAlarmRequest req,
            Guid ownerId,
            Guid? authorizedDeviceId,
            CancellationToken ct = default)
        {
            var device = await deviceRepository.GetByIdentifierAsync(req.DeviceIdentifier, ct)
                ?? throw new KeyNotFoundException(
                    $"'{req.DeviceIdentifier}' kimliğiyle kayıtlı cihaz bulunamadı.");

            // Owner check: cihaz bu user'a ait mi?
            if (device.OwnerId != ownerId)
                throw new UnauthorizedAccessException(
                    "Bu cihaz için alarm tetikleme yetkiniz yok.");

            // Device token check: device token sadece kendi cihazi icin alarm gonderebilir
            if (authorizedDeviceId.HasValue && device.Id != authorizedDeviceId.Value)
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

            return alarm.ToDto(device.Name);
        }

        public async Task<PagedResult<AlarmDto>> GetAlarmsAsync(
            Guid? deviceId, int page, int pageSize, CancellationToken ct = default)
        {
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var (items, total) = await alarmRepository.GetPagedAsync(deviceId, page, pageSize, ct);
            var dtos = items.Select(a => a.ToDto(a.Device.Name)).ToList();
            return new PagedResult<AlarmDto>(dtos, total, page, pageSize);
        }

        public async Task<AlarmDto> UpdateStatusAsync(
            Guid alarmId, Guid callerId, UpdateAlarmStatusRequest req, CancellationToken ct = default)
        {
            var alarm = await alarmRepository.GetByIdAsync(alarmId, ct)
                ?? throw new KeyNotFoundException("Alarm kaydı bulunamadı.");

            if (alarm.Device.OwnerId != callerId)
                throw new UnauthorizedAccessException("Bu alarmı güncelleme yetkiniz yok.");

            alarm.Status = req.Status;
            alarm.Notes = req.Notes;
            alarm.ResolvedAt = req.Status != AlarmStatus.Active ? DateTime.UtcNow : null;

            await alarmRepository.UpdateAsync(alarm, ct);
            return alarm.ToDto(alarm.Device.Name);
        }
    }
}
