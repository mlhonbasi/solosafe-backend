using FluentValidation;

namespace SoloSafe.Application.Features.Auth.Commands.Login
{
    public class LoginCommandValidator : AbstractValidator<LoginCommand>
    {
        public LoginCommandValidator() 
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("E-posta gerekli.")
                .EmailAddress().WithMessage("Geçerli bir e-posta formatı giriniz.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Şifre boş bırakılamaz.");
            
        }
    }
}
