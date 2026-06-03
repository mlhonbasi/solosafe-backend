using MediatR;
using SoloSafe.Application.DTOs.Alarms;
using SoloSafe.Application.Extensions;
using SoloSafe.Domain.Enums;
using SoloSafe.Domain.Interfaces;

namespace SoloSafe.Application.Features.Alarms.Commands.UpdateStatus
{
    public class UpdateStatusHandler(IAlarmRepository alarmRepository) : IRequestHandler<UpdateStatusCommand, AlarmDto>
    {
        public async Task<AlarmDto> Handle(UpdateStatusCommand req, CancellationToken ct = default)
        {
            var alarm = await alarmRepository.GetByIdAsync(req.Id, ct)
                ?? throw new KeyNotFoundException("Alarm kaydı bulunamadı.");

            if (alarm.Device.OwnerId != req.UserId)
                throw new UnauthorizedAccessException("Bu alarmı güncelleme yetkiniz yok.");

            alarm.Status = req.Status;
            alarm.Notes = req.Notes;
            alarm.ResolvedAt = req.Status != AlarmStatus.Active ? DateTime.UtcNow : null;

            await alarmRepository.UpdateAsync(alarm, ct);
            return alarm.ToDto(alarm.Device.Name);
        }
    }
}
