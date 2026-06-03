using MediatR;
using SoloSafe.Application.DTOs.Device;

namespace SoloSafe.Application.Features.Devices.Commands.Provision
{
    public record GenerateProvisionTokenCommand(
        Guid DeviceId, 
        Guid OwnerId) : 
        IRequest<DeviceProvisionResponse> { }
}
