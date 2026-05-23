using SoloSafe.Domain.Enums;

namespace SoloSafe.Domain.Entities
{
    public class Alarm : BaseEntity
    {
        public Guid DeviceId { get; set; }
        public Device Device { get; set; } = null!;

        /// <summary>MPU-6050 ham ivme değeri (mg).</summary>
        public float ShakeIntensity { get; set; }
        public AlarmStatus Status { get; set; } = AlarmStatus.Active;
        public DateTime TriggeredAt { get; set; } = DateTime.UtcNow;
        public DateTime? ResolvedAt { get; set; }
        public string? Notes { get; set; }
    }
}
