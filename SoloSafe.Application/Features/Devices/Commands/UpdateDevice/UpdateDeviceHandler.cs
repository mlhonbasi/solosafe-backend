using MediatR;
using SoloSafe.Application.Common.Errors;
using SoloSafe.Application.Common.Results;
using SoloSafe.Application.DTOs.Device;
using SoloSafe.Application.Extensions;
using SoloSafe.Domain.Interfaces;

namespace SoloSafe.Application.Features.Devices.Commands.UpdateDevice
{
    public class UpdateDeviceHandler(IDeviceRepository deviceRepository) : IRequestHandler<UpdateDeviceCommand, Result<DeviceDto>>
    {
        public async Task<Result<DeviceDto>> Handle(UpdateDeviceCommand command, CancellationToken ct)
        {
            var device = await deviceRepository.GetByIdAsync(command.Id, ct);

            if (device is null)
                return Result<DeviceDto>.Failure(DeviceErrors.NotFound);

            if (device.OwnerId != command.OwnerId)
                return Result<DeviceDto>.Failure(DeviceErrors.NotOwned);

            if (command.Name is not null) device.Name = command.Name;
            if (command.AddressText is not null) device.AddressText = command.AddressText;
            if (command.Latitude.HasValue) device.Latitude = command.Latitude;
            if (command.Longitude.HasValue) device.Longitude = command.Longitude;
            if (command.AccessNotes is not null) device.AccessNotes = command.AccessNotes;

            await deviceRepository.UpdateAsync(device , ct);
            
            var response = device.ToDto();

            return Result<DeviceDto>.Success(response);

        }
    }
}
