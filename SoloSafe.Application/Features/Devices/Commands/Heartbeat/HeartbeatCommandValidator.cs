using FluentValidation;

namespace SoloSafe.Application.Features.Devices.Commands.Heartbeat
{
    public class HeartbeatCommandValidator : AbstractValidator<HeartbeatCommand>
    {
        public HeartbeatCommandValidator()
        {
            RuleFor(x => x.BatteryLevel)
                .InclusiveBetween(0, 100);
        }
    }
}
