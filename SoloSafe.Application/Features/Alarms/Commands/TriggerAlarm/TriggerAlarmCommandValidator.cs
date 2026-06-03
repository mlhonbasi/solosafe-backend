using FluentValidation;

namespace SoloSafe.Application.Features.Alarms.Commands.TriggerAlarm
{
    public class TriggerAlarmCommandValidator : AbstractValidator<TriggerAlarmCommand>
    {
        public TriggerAlarmCommandValidator()
        {
            RuleFor(x => x.DeviceIdentifier)
                .NotEmpty();

            RuleFor(x => x.ShakeIntensity)
                .GreaterThan(0);
        }
    }
}
