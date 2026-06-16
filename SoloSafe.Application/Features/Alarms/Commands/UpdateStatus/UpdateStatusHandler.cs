using MediatR;
using SoloSafe.Application.Common.Errors;
using SoloSafe.Application.Common.Results;
using SoloSafe.Application.DTOs.Alarms;
using SoloSafe.Application.Extensions;
using SoloSafe.Domain.Enums;
using SoloSafe.Domain.Interfaces;

namespace SoloSafe.Application.Features.Alarms.Commands.UpdateStatus
{
    public class UpdateStatusHandler(IAlarmRepository alarmRepository) : IRequestHandler<UpdateStatusCommand, Result<AlarmDto>>
    {
        public async Task<Result<AlarmDto>> Handle(UpdateStatusCommand command, CancellationToken ct)
        {
            var alarm = await alarmRepository.GetByIdAsync(command.Id, ct);


            if (alarm is null)
                return Result<AlarmDto>.Failure(AlarmErrors.NotFound);

            if (alarm.Device.OwnerId != command.OwnerId)
                return Result<AlarmDto>.Failure(AlarmErrors.NotOwned);

            alarm.Status = command.Status;
            alarm.Notes = command.Notes;
            alarm.ResolvedAt = command.Status != AlarmStatus.Active ? DateTime.UtcNow : null;

            await alarmRepository.UpdateAsync(alarm, ct);
            var response = alarm.ToDto(alarm.Device.Name);

            return Result<AlarmDto>.Success(response);
        }
    }
}
