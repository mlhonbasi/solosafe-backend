namespace SoloSafe.Domain.Entities
{
    public class Device : BaseEntity
    {
        /// <summary>
        /// HM-11 MAC adresi ya da BLE paketindeki 4-byte ID string formu.
        /// </summary>
        public string DeviceIdentifier { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;
        public Guid OwnerId { get; set; }
        public User Owner { get; set; } = null!;
        public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;

        // Son bilinen donanım durumu
        public int BatteryLevel { get; set; }
        public bool IsPhoneConnected { get; set; }
        public bool IsAlarmActive { get; set; }
        public DateTime? LastSeenAt { get; set; }

        public ICollection<Alarm> Alarms { get; set; } = new List<Alarm>();
    }
}
