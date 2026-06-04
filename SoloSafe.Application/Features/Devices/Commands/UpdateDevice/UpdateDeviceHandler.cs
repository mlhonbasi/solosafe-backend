using MediatR;
using SoloSafe.Application.DTOs.Device;
using SoloSafe.Application.Extensions;
using SoloSafe.Domain.Interfaces;

namespace SoloSafe.Application.Features.Devices.Commands.UpdateDevice
{
    public class UpdateDeviceHandler(IDeviceRepository deviceRepository) : IRequestHandler<UpdateDeviceCommand, DeviceDto>
    {
        public async Task<DeviceDto> Handle(UpdateDeviceCommand req, CancellationToken ct)
        {
            var device = await deviceRepository.GetByIdAsync(req.Id, ct)
            ?? throw new KeyNotFoundException("Cihaz bulunamadı.");

            if (device.OwnerId != req.OwnerId)
                throw new UnauthorizedAccessException("Bu cihaz size ait değil.");

            if (req.Name is not null) device.Name = req.Name;
            if (req.AddressText is not null) device.AddressText = req.AddressText;
            if (req.Latitude.HasValue) device.Latitude = req.Latitude;
            if (req.Longitude.HasValue) device.Longitude = req.Longitude;
            if (req.AccessNotes is not null) device.AccessNotes = req.AccessNotes;

            await deviceRepository.UpdateAsync(device , ct);
            return device.ToDto();

        }
    }
}
