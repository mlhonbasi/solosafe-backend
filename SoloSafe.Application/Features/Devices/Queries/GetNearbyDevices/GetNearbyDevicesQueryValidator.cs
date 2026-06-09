using FluentValidation;

namespace SoloSafe.Application.Features.Devices.Queries.GetNearbyDevices
{
    public class GetNearbyDevicesQueryValidator : AbstractValidator<GetNearbyDevicesQuery>
    {
        public GetNearbyDevicesQueryValidator()
        {
            RuleFor(x => x.Latitude)
                .InclusiveBetween(-90, 90)
                .WithMessage("Enlem -90 ile 90 arasında olmalıdır.");

            RuleFor(x => x.Longitude)
                .InclusiveBetween(-180, 180)
                .WithMessage("Boylam -180 ile 180 arasında olmalıdır.");

            RuleFor(x => x.Radius)
                .InclusiveBetween(0.1, 10)
                .WithMessage("Yarıçap 0.1 km ile 10 km arasında olmalıdır.");
        }
    }
}
