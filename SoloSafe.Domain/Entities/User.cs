using SoloSafe.Domain.Enums;

namespace SoloSafe.Domain.Entities
{
    public class User : BaseEntity
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public UserRole Role { get; set; } = UserRole.DeviceOwner;
        public ICollection<Device> Devices { get; set; } = new List<Device>();
    }
}
