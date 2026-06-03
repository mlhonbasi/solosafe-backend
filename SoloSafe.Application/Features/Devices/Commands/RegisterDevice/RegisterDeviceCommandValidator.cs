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
        }
    }
}
