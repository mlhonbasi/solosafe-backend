using FluentValidation;

namespace SoloSafe.Application.Features.Auth.Commands.Refresh
{
    public class RefreshTokenCommandValidator : AbstractValidator<RefreshTokenCommand>
    {
        public RefreshTokenCommandValidator()
        {
            RuleFor(x => x.Token)
                .NotEmpty()
                .Length(44);
        }
    }
}
