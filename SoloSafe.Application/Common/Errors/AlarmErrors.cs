using SoloSafe.Application.Common.Results;

namespace SoloSafe.Application.Common.Errors
{
    public static class AlarmErrors
    {
        public static readonly Error NotFound = new(
            "Alarm.NotFound",
            "Alarm kaydı bulunamadı.",
            ErrorType.NotFound);

        public static readonly Error NotOwned = new(
            "Alarm.NotOwned",
            "Bu alarma erişim yetkiniz yok.",
            ErrorType.Authorization);

        public static readonly Error DeviceMismatch = new(
            "Alarm.DeviceMismatch",
            "Cihaz tokeni başka cihaz için alarm tetikleyemez.",
            ErrorType.Authorization);
    }
}
