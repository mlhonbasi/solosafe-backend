using FluentValidation;

namespace SoloSafe.Application.Features.Devices.Commands.UpdateDevice
{
    public class UpdateDeviceCommandValidator : AbstractValidator<UpdateDeviceCommand>
    {
        public UpdateDeviceCommandValidator()
        {
            RuleFor(x => x.Name)
                .MaximumLength(128)
                .When(x => x.Name is not null);

            RuleFor(x => x.AddressText)
                .MaximumLength(500)
                .When(x => x.AddressText is not null);

            RuleFor(x => x.AccessNotes)
                .MaximumLength(500)
                .When(x => x.AccessNotes is not null);

            RuleFor(x => x.Latitude)
                .InclusiveBetween(-90.0, 90.0)
                .When(x => x.Latitude.HasValue);

            RuleFor(x => x.Longitude)
                .InclusiveBetween(-180.0, 180.0)
                .When(x => x.Longitude.HasValue);
        }
    }
}
