using MediatR;
using SoloSafe.Application.DTOs.Device;

namespace SoloSafe.Application.Features.Devices.Commands.RegisterDevice
{
    public record RegisterDeviceCommand(
        Guid OwnerId,
        string DeviceIdentifier,
        string Name) : 
        IRequest<DeviceDto> { }
}
