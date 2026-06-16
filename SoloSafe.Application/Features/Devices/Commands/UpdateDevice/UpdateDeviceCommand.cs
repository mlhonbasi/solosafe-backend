using MediatR;
using SoloSafe.Application.Common.Results;
using SoloSafe.Application.DTOs.Device;

namespace SoloSafe.Application.Features.Devices.Commands.UpdateDevice
{
    public record UpdateDeviceCommand(
        Guid Id,
        Guid OwnerId,
        string? Name,
        string? AddressText,
        double? Latitude,
        double? Longitude,
        string? AccessNotes) : IRequest<Result<DeviceDto>>;
}
