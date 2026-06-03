using FluentValidation;

namespace SoloSafe.Application.Features.Alarms.Commands.UpdateStatus
{
    public class UpdateStatusCommandValidator : AbstractValidator<UpdateStatusCommand>
    {
        public UpdateStatusCommandValidator()
        {
            RuleFor(x => x.Status)
                .IsInEnum();
        }
    }
}
