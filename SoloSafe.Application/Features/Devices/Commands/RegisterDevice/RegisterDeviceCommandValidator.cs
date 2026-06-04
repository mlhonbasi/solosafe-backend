using FluentValidation;

namespace SoloSafe.Application.Features.Devices.Commands.RegisterDevice
{
    public class RegisterDeviceCommandValidator : AbstractValidator<RegisterDeviceCommand>
    {
        public RegisterDeviceCommandValidator()
        {
            RuleFor(x => x.DeviceIdentifier)
                .NotEmpty()
                .MaximumLength(64);

            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(128);

            RuleFor(x => x.AddressText)
                .MaximumLength(500);

            RuleFor(x => x.AccessNotes)
                .MaximumLength(500);

            RuleFor(x => x.Latitude)
                .InclusiveBetween(-90.0, 90.0)
                .When(x => x.Latitude.HasValue);

            RuleFor(x => x.Longitude)
                .InclusiveBetween(-180.0, 180.0)
                .When(x => x.Longitude.HasValue);
        }
    }
}
