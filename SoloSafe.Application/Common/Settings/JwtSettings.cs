namespace SoloSafe.Application.Common.Settings
{
    public class JwtSettings
    {
        public string Key { get; set; } = string.Empty;
        public string Issuer { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;
        public int AccessTokenExpiresInHours { get; set; } = 60;
        public int RefreshTokenExpiresInDays { get; set; } = 30;
        public int DeviceExpiresInDays { get; set; } = 365;
    }
}
