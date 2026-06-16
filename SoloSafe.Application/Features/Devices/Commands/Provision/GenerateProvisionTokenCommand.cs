using MediatR;
using SoloSafe.Application.Common.Results;
using SoloSafe.Application.DTOs.Device;

namespace SoloSafe.Application.Features.Devices.Commands.Provision
{
    public record GenerateProvisionTokenCommand(
        Guid DeviceId, 
        Guid OwnerId) : IRequest<Result<DeviceProvisionResponse>>;
}
