using MediatR;
using SoloSafe.Application.Common.Geo;
using SoloSafe.Application.DTOs.Device;
using SoloSafe.Application.Extensions;
using SoloSafe.Domain.Interfaces;

namespace SoloSafe.Application.Features.Devices.Queries.GetNearbyDevices
{
    public class GetNearbyDevicesHandler(IDeviceRepository deviceRepository) : IRequestHandler<GetNearbyDevicesQuery, IReadOnlyList<NearbyDeviceDto>>
    {
        
        public async Task<IReadOnlyList<NearbyDeviceDto>> Handle(GetNearbyDevicesQuery query, CancellationToken ct)
        {
            var bounds = GeoCalculator.GetBoundingBox(query.Radius, query.Latitude, query.Longitude);

            var filteredDevices = await deviceRepository.GetDevicesWithinBoundsAsync(bounds, ct);

            var nearbyDevices = filteredDevices
                .Select(d => new { Device = d, 
                    Distance = GeoCalculator.DistanceKm(d.Latitude ?? 0, d.Longitude ?? 0, query.Latitude, query.Longitude) })
                .Where(x => x.Distance <= query.Radius)
                .OrderBy(x => x.Distance)
                .Select(x => x.Device.ToNearbyDto(x.Distance))
                .ToList();

            return nearbyDevices.AsReadOnly();
        }
    }
}
