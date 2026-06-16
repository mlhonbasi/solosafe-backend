using MediatR;
using SoloSafe.Application.Common.Errors;
using SoloSafe.Application.Common.Results;
using SoloSafe.Application.DTOs.Device;
using SoloSafe.Application.Extensions;
using SoloSafe.Domain.Entities;
using SoloSafe.Domain.Interfaces;

namespace SoloSafe.Application.Features.Devices.Commands.RegisterDevice
{
    public class RegisterDeviceHandler(IDeviceRepository deviceRepository) : IRequestHandler<RegisterDeviceCommand, Result<DeviceDto>>
    {
        public async Task<Result<DeviceDto>> Handle(RegisterDeviceCommand command, CancellationToken ct)
        {
            var existing = await deviceRepository.GetByIdentifierAsync(command.DeviceIdentifier, ct);

            if (existing is not null)
                return Result<DeviceDto>.Failure(DeviceErrors.DuplicateIdentifier(command.DeviceIdentifier));

            var device = new Device
            {
                DeviceIdentifier = command.DeviceIdentifier,
                Name = command.Name,
                OwnerId = command.OwnerId,
                AddressText = command.AddressText,
                Latitude = command.Latitude,
                Longitude = command.Longitude,
                AccessNotes = command.AccessNotes,
            };

            await deviceRepository.CreateAsync(device, ct);

            var response = device.ToDto();

            return Result<DeviceDto>.Success(response);
        }
    }
}
