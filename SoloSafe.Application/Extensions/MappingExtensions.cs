using SoloSafe.Application.DTOs.Alarms;
using SoloSafe.Application.DTOs.Device;
using SoloSafe.Application.DTOs.Users;
using SoloSafe.Domain.Entities;

namespace SoloSafe.Application.Extensions
{
    public static class MappingExtensions
    {
        public static UserDto ToDto(this User u) => new(
            u.Id, u.FullName, u.Email, u.PhoneNumber, u.Role, u.CreatedAt);

        public static DeviceDto ToDto(this Device d) => new(
            d.Id, d.DeviceIdentifier, d.Name, d.IsActive,
            d.BatteryLevel, d.IsPhoneConnected, d.IsAlarmActive,
            d.LastSeenAt, d.RegisteredAt , d.AddressText, d.Latitude, d.Longitude, d.AccessNotes);

        public static AlarmDto ToDto(this Alarm a, string deviceName) => new(
            a.Id, a.DeviceId, deviceName, a.ShakeIntensity,
            a.Status, a.TriggeredAt, a.ResolvedAt, a.Notes);
    }
}
