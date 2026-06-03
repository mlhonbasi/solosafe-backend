using MediatR;
using SoloSafe.Application.DTOs.Device;

namespace SoloSafe.Application.Features.Devices.Queries.GetMyDevices
{
    public record GetMyDevicesQuery(
        Guid CurrentUserId) : 
        IRequest<IReadOnlyList<DeviceDto>> { }
}
