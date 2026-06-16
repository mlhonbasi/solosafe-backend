using MediatR;
using SoloSafe.Application.Common.Results;
using SoloSafe.Application.DTOs.Alarms;

namespace SoloSafe.Application.Features.Alarms.Commands.TriggerAlarm
{
    public record TriggerAlarmCommand(
        string DeviceIdentifier,
        float ShakeIntensity,
        Guid OwnerId,
        Guid? AuthorizedDeviceId) : IRequest<Result<AlarmDto>>;
}
