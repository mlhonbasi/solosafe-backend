using MediatR;
using SoloSafe.Application.DTOs.Alarms;
using SoloSafe.Domain.Enums;

namespace SoloSafe.Application.Features.Alarms.Commands.UpdateStatus
{
    public record UpdateStatusCommand(
        Guid Id,
        Guid UserId,
        AlarmStatus Status,
        string? Notes) :
        IRequest<AlarmDto> { }
}
