using MediatR;
using SoloSafe.Application.Common.Geo;
using SoloSafe.Application.Common.Results;
using SoloSafe.Application.DTOs.Device;
using SoloSafe.Application.Extensions;
using SoloSafe.Domain.Interfaces;
using System.Collections.Generic;

namespace SoloSafe.Application.Features.Devices.Queries.GetNearbyDevices
{
    public class GetNearbyDevicesHandler(IDeviceRepository deviceRepository) : IRequestHandler<GetNearbyDevicesQuery, Result<IReadOnlyList<NearbyDeviceDto>>>
    {
        
        public async Task<Result<IReadOnlyList<NearbyDeviceDto>>> Handle(GetNearbyDevicesQuery query, CancellationToken ct)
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

            var response = nearbyDevices.AsReadOnly();

            return Result<IReadOnlyList<NearbyDeviceDto>>.Success(response);
        }
    }
}
