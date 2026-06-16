using MediatR;
using SoloSafe.Application.Common.Results;
using SoloSafe.Application.DTOs.Device;

namespace SoloSafe.Application.Features.Devices.Queries.GetNearbyDevices
{
    public record GetNearbyDevicesQuery(
        double Latitude,
        double Longitude,
        double Radius) : IRequest<Result<IReadOnlyList<NearbyDeviceDto>>>;
}