using MediatR;
using SoloSafe.Application.Common.Results;
using SoloSafe.Application.DTOs.Device;
using SoloSafe.Application.Extensions;
using SoloSafe.Domain.Interfaces;

namespace SoloSafe.Application.Features.Devices.Queries.GetMyDevices
{
    public class GetMyDevicesHandler(IDeviceRepository deviceRepository) : IRequestHandler<GetMyDevicesQuery, Result<IReadOnlyList<DeviceDto>>>
    {
        public async Task<Result<IReadOnlyList<DeviceDto>>> Handle(GetMyDevicesQuery query, CancellationToken ct)
        {
            var devices = await deviceRepository.GetByOwnerAsync(query.CurrentUserId, ct);
            
            var response = devices.Select(d => d.ToDto()).ToList();

            return Result<IReadOnlyList<DeviceDto>>.Success(response);
        }
    }
}
