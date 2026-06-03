using MediatR;
using SoloSafe.Application.DTOs.Device;
using SoloSafe.Application.Extensions;
using SoloSafe.Domain.Interfaces;

namespace SoloSafe.Application.Features.Devices.Queries.GetMyDevices
{
    public class GetMyDevicesHandler(IDeviceRepository deviceRepository) : IRequestHandler<GetMyDevicesQuery, IReadOnlyList<DeviceDto>>
    {
        public async Task<IReadOnlyList<DeviceDto>> Handle(GetMyDevicesQuery query, CancellationToken ct = default)
        {
            var devices = await deviceRepository.GetByOwnerAsync(query.CurrentUserId, ct);
            return devices.Select(d => d.ToDto()).ToList();
        }
    }
}
