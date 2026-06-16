using MediatR;
using SoloSafe.Application.Common.Results;
using SoloSafe.Application.DTOs.Device;

namespace SoloSafe.Application.Features.Devices.Commands.Heartbeat
{
    public record HeartbeatCommand(
        Guid Id,
        Guid OwnerId,
        int BatteryLevel,
        bool IsPhoneConnected,
        bool IsAlarmActive) : IRequest<Result<DeviceDto>>;
}
