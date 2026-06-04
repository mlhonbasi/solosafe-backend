using MediatR;
using SoloSafe.Application.DTOs.Device;
using SoloSafe.Application.Extensions;
using SoloSafe.Domain.Entities;
using SoloSafe.Domain.Interfaces;

namespace SoloSafe.Application.Features.Devices.Commands.RegisterDevice
{
    public class RegisterDeviceHandler(IDeviceRepository deviceRepository) : IRequestHandler<RegisterDeviceCommand, DeviceDto>
    {
        public async Task<DeviceDto> Handle(RegisterDeviceCommand req, CancellationToken ct)
        {
            var existing = await deviceRepository.GetByIdentifierAsync(req.DeviceIdentifier, ct);
            if (existing is not null)
                throw new InvalidOperationException(
                    $"'{req.DeviceIdentifier}' kimliğiyle kayıtlı cihaz zaten mevcut.");

            var device = new Device
            {
                DeviceIdentifier = req.DeviceIdentifier,
                Name = req.Name,
                OwnerId = req.OwnerId,
                AddressText = req.AddressText,
                Latitude = req.Latitude,
                Longitude = req.Longitude,
                AccessNotes = req.AccessNotes,
            };

            await deviceRepository.CreateAsync(device, ct);
            return device.ToDto();
        }
    }
}
