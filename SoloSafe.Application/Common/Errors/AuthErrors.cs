using SoloSafe.Application.Common.Results;

namespace SoloSafe.Application.Common.Errors
{
    public static class AuthErrors
    {
        public static readonly Error InvalidCredentials = new(
            "Auth.InvalidCredentials",
            "Geçersiz e-posta veya parola.",
            ErrorType.Authentication);

        public static readonly Error InvalidRefreshToken = new(
            "Auth.InvalidRefreshToken",
            "Geçersiz veya süresi dolmuş token.",
            ErrorType.Authentication);

        public static readonly Error EmailAlreadyExists = new(
            "Auth.EmailAlreadyExists",
            "Bu e-posta adresi zaten kayıtlı.",
            ErrorType.Conflict);
    }
}
