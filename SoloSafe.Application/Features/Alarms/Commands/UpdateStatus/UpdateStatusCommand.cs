using MediatR;
using SoloSafe.Application.Common.Results;
using SoloSafe.Application.DTOs.Alarms;
using SoloSafe.Domain.Enums;

namespace SoloSafe.Application.Features.Alarms.Commands.UpdateStatus
{
    public record UpdateStatusCommand(
        Guid Id,
        Guid OwnerId,
        AlarmStatus Status,
        string? Notes) : IRequest<Result<AlarmDto>>;
}
