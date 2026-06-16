using FluentValidation;

namespace SoloSafe.Application.Features.Auth.Commands.Refresh
{
    public class RefreshTokenCommandValidator : AbstractValidator<RefreshTokenCommand>
    {
        public RefreshTokenCommandValidator()
        {
            RuleFor(x => x.Token)
                .NotEmpty()
                .Length(44); // Base64-encoded 256-bit secret = 44 chars
        }
    }
}
