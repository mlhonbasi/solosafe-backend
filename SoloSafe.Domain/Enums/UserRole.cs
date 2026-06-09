using System.Text.Json.Serialization;

namespace SoloSafe.Domain.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum UserRole
    {
        DeviceOwner = 0,
        TechnicalTeam = 1,
        SearchAndRescue = 2
    }
}
