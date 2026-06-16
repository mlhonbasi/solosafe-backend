using SoloSafe.Application.Common.Results;

namespace SoloSafe.Application.Common.Errors
{
    public static class DeviceErrors
    {
        public static Error NotFoundByIdentifier(string identifier) => new(
            "Device.NotFound",
            $"'{identifier}' kimliğiyle kayıtlı cihaz bulunamadı.",
            ErrorType.NotFound);

        public static readonly Error NotFound = new(
            "Device.NotFound",
            "Belirtilen cihaz bulunamadı.",
            ErrorType.NotFound);

        public static  Error DuplicateIdentifier(string identifier) => new(
            "Device.DuplicateIdentifier",
            $"'{identifier}'kimliğiyle kayıtlı cihaz zaten mevcut.",
            ErrorType.Conflict);

        public static readonly Error NotOwned = new(
            "Device.NotOwned",
            "Bu cihaza erişim yetkiniz yok.",
            ErrorType.Authorization);
    }
}
